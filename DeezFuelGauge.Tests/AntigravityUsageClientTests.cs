using System.Text.Json;
using DeezFuelGauge.Services;
using Xunit;

namespace DeezFuelGauge.Tests;

public sealed class AntigravityUsageClientTests
{
    internal const string SampleQuotaSummaryJson = """
        {
          "quota_groups": [
            {
              "display_name": "Gemini Models",
              "buckets": [
                {
                  "window": "weekly",
                  "remaining_fraction": 0.98,
                  "reset_time": "2026-06-23T02:43:38Z"
                },
                {
                  "window": "5h",
                  "remaining_fraction": 0.95,
                  "reset_time": "2026-06-16T07:43:38Z"
                }
              ]
            },
            {
              "display_name": "Claude and GPT models",
              "buckets": [
                {
                  "window": "weekly",
                  "remaining_fraction": 1.0,
                  "reset_time": "2026-06-23T02:43:38Z"
                },
                {
                  "window": "5h",
                  "remaining_fraction": 0.70,
                  "reset_time": "2026-06-16T07:26:50Z"
                }
              ]
            }
          ]
        }
        """;

    [Fact]
    public void ParseQuotaSummary_maps_gemini_and_third_party_groups()
    {
        using var document = JsonDocument.Parse(SampleQuotaSummaryJson);
        var snapshot = AntigravityUsageClient.ParseQuotaSummary(document.RootElement, "Pro");

        Assert.True(snapshot.IsAvailable);
        Assert.Equal("Pro", snapshot.PlanLabel);
        Assert.True(snapshot.Gemini.IsAvailable);
        Assert.Equal(95, snapshot.Gemini.SessionPercentRemaining);
        Assert.Equal(98, snapshot.Gemini.WeeklyPercentRemaining);
        Assert.True(snapshot.ThirdParty.IsAvailable);
        Assert.Equal(70, snapshot.ThirdParty.SessionPercentRemaining);
        Assert.Equal(100, snapshot.ThirdParty.WeeklyPercentRemaining);
    }

    [Fact]
    public void ParseRemainingFraction_treats_reset_only_bucket_as_exhausted()
    {
        using var document = JsonDocument.Parse("""{"reset_time":"2026-06-23T02:43:38Z"}""");
        Assert.Equal(0, AntigravityUsageClient.ParseRemainingFraction(document.RootElement));
    }

    [Fact]
    public void ParseRemainingFraction_supports_camelCase_property()
    {
        using var document = JsonDocument.Parse("""{"remainingFraction":0.5}""");
        Assert.Equal(50, AntigravityUsageClient.ParseRemainingFraction(document.RootElement));
    }

    [Fact]
    public void IsGeminiGroup_matches_display_name()
    {
        Assert.True(AntigravityUsageClient.IsGeminiGroup("Gemini Models"));
        Assert.False(AntigravityUsageClient.IsGeminiGroup("Claude and GPT models"));
    }

    [Fact]
    public void IsThirdPartyGroup_matches_display_name()
    {
        Assert.True(AntigravityUsageClient.IsThirdPartyGroup("Claude and GPT models"));
        Assert.False(AntigravityUsageClient.IsThirdPartyGroup("Gemini Models"));
    }

    [Fact]
    public void ParseOAuthEnvelope_returns_empty_for_invalid_value()
    {
        var tokens = AntigravityTokenReader.ParseOAuthEnvelope("not-valid-base64!!!");
        Assert.Null(tokens.AccessToken);
        Assert.Null(tokens.RefreshToken);
    }

    [Fact]
    public void ParseOAuthEnvelope_reads_legacy_single_entry()
    {
        var envelope = BuildEnvelope(TokenEntry("fake-access", "fake-refresh", 1_900_000_000));

        var tokens = AntigravityTokenReader.ParseOAuthEnvelope(envelope);

        Assert.Equal("fake-access", tokens.AccessToken);
        Assert.Equal("fake-refresh", tokens.RefreshToken);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_900_000_000), tokens.ExpiresAt);
    }

    [Fact]
    public void ParseOAuthEnvelope_skips_auth_state_entry_written_first_by_current_antigravity()
    {
        // Antigravity IDE (late 2026) stores a JSON "authStateWithContextSentinelKey" entry
        // before the token entry in the same repeated field.
        var authState = MapEntry("authStateWithContextSentinelKey", System.Text.Encoding.UTF8.GetBytes("{\"state\":\"x\"}"));
        var envelope = BuildEnvelope(authState, TokenEntry("fake-access", "fake-refresh", 1_900_000_000));

        var tokens = AntigravityTokenReader.ParseOAuthEnvelope(envelope);

        Assert.Equal("fake-access", tokens.AccessToken);
        Assert.Equal("fake-refresh", tokens.RefreshToken);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_900_000_000), tokens.ExpiresAt);
    }

    private static byte[] TokenEntry(string access, string refresh, long expirySeconds)
    {
        var timestamp = Concat([0x08], Varint((ulong)expirySeconds));
        var tokenInfo = Concat(
            LengthDelimited(1, System.Text.Encoding.UTF8.GetBytes(access)),
            LengthDelimited(2, System.Text.Encoding.UTF8.GetBytes("Bearer")),
            LengthDelimited(3, System.Text.Encoding.UTF8.GetBytes(refresh)),
            LengthDelimited(4, timestamp));
        return MapEntry(
            "oauthTokenInfoSentinelKey",
            System.Text.Encoding.UTF8.GetBytes(Convert.ToBase64String(tokenInfo)));
    }

    private static byte[] MapEntry(string key, byte[] innerPayload) =>
        Concat(
            LengthDelimited(1, System.Text.Encoding.UTF8.GetBytes(key)),
            LengthDelimited(2, LengthDelimited(1, innerPayload)));

    private static string BuildEnvelope(params byte[][] entries) =>
        Convert.ToBase64String(Concat(entries.Select(e => LengthDelimited(1, e)).ToArray()));

    private static byte[] LengthDelimited(int field, byte[] value) =>
        Concat(Varint((ulong)((field << 3) | 2)), Varint((ulong)value.Length), value);

    private static byte[] Varint(ulong value)
    {
        var bytes = new List<byte>();
        do
        {
            var b = (byte)(value & 0x7F);
            value >>= 7;
            if (value != 0)
                b |= 0x80;
            bytes.Add(b);
        } while (value != 0);

        return bytes.ToArray();
    }

    private static byte[] Concat(params byte[][] parts) => parts.SelectMany(p => p).ToArray();

    [Fact]
    public void ParseUserQuota_maps_per_model_buckets_to_gemini_group()
    {
        var sessionResetAt = DateTimeOffset.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ");
        var weeklyResetAt = DateTimeOffset.UtcNow.AddDays(5).ToString("yyyy-MM-ddTHH:mm:ssZ");
        var json = $$"""
            {
              "buckets": [
                {
                  "modelId": "gemini-2.5-pro",
                  "remainingFraction": 0.965,
                  "resetTime": "{{sessionResetAt}}"
                },
                {
                  "modelId": "gemini-2.5-flash",
                  "remainingFraction": 0.50,
                  "resetTime": "{{weeklyResetAt}}"
                }
              ]
            }
            """;

        using var document = JsonDocument.Parse(json);
        var snapshot = AntigravityUsageClient.ParseUserQuota(document.RootElement, "Pro");

        Assert.True(snapshot.IsAvailable);
        Assert.Equal("Pro", snapshot.PlanLabel);
        Assert.True(snapshot.Gemini.IsAvailable);
        Assert.Equal(96.5, snapshot.Gemini.SessionPercentRemaining);
        Assert.Equal(50, snapshot.Gemini.WeeklyPercentRemaining);
        Assert.False(snapshot.ThirdParty.IsAvailable);
    }

    [Fact]
    public void IsGeminiModelId_matches_gemini_models()
    {
        Assert.True(AntigravityUsageClient.IsGeminiModelId("gemini-2.5-pro"));
        Assert.False(AntigravityUsageClient.IsGeminiModelId("gpt-4o"));
    }

    [Fact]
    public void IsAccessTokenValid_returns_false_when_expired()
    {
        var tokens = new AntigravityOAuthTokens
        {
            AccessToken = "ya29.test",
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-5)
        };

        Assert.False(tokens.IsAccessTokenValid());
    }
}
