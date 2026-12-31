#!/bin/bash
# Sign Deez Fuel Gauge.app with a Developer ID identity (hardened runtime), notarize, staple and zip.
#
# Usage:
#   scripts/sign-notarize-macos.sh [--dry-run] [path/to/Deez Fuel Gauge.app]
#
# Default app path: the bundle inside Releases/deez-fuel-gauge-mac-Universal.zip
# (built by scripts/package-macos-release.sh), unpacked into .build-out/sign/.
#
# Env:
#   MAC_SIGN_IDENTITY  codesign identity (default: first "Developer ID Application" in the keychain)
#   NOTARY_PROFILE     notarytool keychain profile (from `xcrun notarytool store-credentials`)
#   or NOTARY_KEY_ID + NOTARY_ISSUER + NOTARY_KEY_PATH  (App Store Connect API key; path only, never printed)
#
# --dry-run: ad-hoc signs (-s -) with the same flags/entitlements, verifies, and skips notarization.
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
ENTITLEMENTS="$REPO_ROOT/packaging/macos/DeezFuelGauge.entitlements"
APP_BUNDLE_NAME="Deez Fuel Gauge.app"
RELEASE_ZIP="$REPO_ROOT/Releases/deez-fuel-gauge-mac-Universal.zip"
WORK_DIR="$REPO_ROOT/.build-out/sign"

DRY_RUN=0
APP_PATH=""
for arg in "$@"; do
    case "$arg" in
        --dry-run) DRY_RUN=1 ;;
        -h|--help) sed -n '2,16p' "$0"; exit 0 ;;
        *) APP_PATH="$arg" ;;
    esac
done

die() { echo "error: $*" >&2; exit 1; }

[[ -f "$ENTITLEMENTS" ]] || die "entitlements not found: $ENTITLEMENTS"
plutil -lint "$ENTITLEMENTS" >/dev/null || die "entitlements file is not a valid plist"

if [[ -z "$APP_PATH" ]]; then
    [[ -f "$RELEASE_ZIP" ]] || die "no app given and $RELEASE_ZIP missing; run scripts/package-macos-release.sh first"
    rm -rf "$WORK_DIR"
    mkdir -p "$WORK_DIR"
    ditto -x -k "$RELEASE_ZIP" "$WORK_DIR"
    APP_PATH="$WORK_DIR/$APP_BUNDLE_NAME"
fi
[[ -d "$APP_PATH/Contents/MacOS" ]] || die "not an app bundle: $APP_PATH"
APP_PATH="$(cd "$APP_PATH" && pwd)"

# ---- identity ---------------------------------------------------------------
if [[ "$DRY_RUN" == 1 ]]; then
    IDENTITY="-"
    echo "Dry run: ad-hoc signing (no notarization)."
else
    IDENTITY="${MAC_SIGN_IDENTITY:-}"
    if [[ -z "$IDENTITY" ]]; then
        IDENTITY="$(security find-identity -v -p codesigning \
            | sed -n 's/.*"\(Developer ID Application:[^"]*\)".*/\1/p' | head -n1)"
    fi
    [[ -n "$IDENTITY" ]] || die 'no "Developer ID Application" identity in the keychain.
  Create one (developer.apple.com > Certificates > Developer ID Application, Account Holder only),
  install it, or set MAC_SIGN_IDENTITY. Use --dry-run to validate layout with an ad-hoc signature.'
    [[ "$IDENTITY" == Developer\ ID\ Application* ]] \
        || echo "warning: '$IDENTITY' is not a Developer ID Application identity; notarization will reject it." >&2
    echo "Signing identity: $IDENTITY"

    if [[ -n "${NOTARY_PROFILE:-}" ]]; then
        NOTARY_ARGS=(--keychain-profile "$NOTARY_PROFILE")
    elif [[ -n "${NOTARY_KEY_ID:-}" && -n "${NOTARY_ISSUER:-}" && -n "${NOTARY_KEY_PATH:-}" ]]; then
        [[ -f "$NOTARY_KEY_PATH" ]] || die "NOTARY_KEY_PATH does not point to a file"
        NOTARY_ARGS=(--key "$NOTARY_KEY_PATH" --key-id "$NOTARY_KEY_ID" --issuer "$NOTARY_ISSUER")
    else
        die "set NOTARY_PROFILE, or NOTARY_KEY_ID + NOTARY_ISSUER + NOTARY_KEY_PATH"
    fi
fi

TIMESTAMP_ARGS=(--timestamp)
if [[ "$DRY_RUN" == 1 ]]; then
    TIMESTAMP_ARGS=(--timestamp=none)   # ad-hoc cannot be timestamped
    # Ad-hoc signatures have no Team ID, so hardened-runtime library validation would refuse
    # the bundled dylibs. Allow it in a temp copy for dry runs only; real builds don't need it.
    DRY_ENTITLEMENTS="$(mktemp -t dfg-entitlements).plist"
    cp "$ENTITLEMENTS" "$DRY_ENTITLEMENTS"
    /usr/libexec/PlistBuddy -c "Add :com.apple.security.cs.disable-library-validation bool true" "$DRY_ENTITLEMENTS"
    ENTITLEMENTS="$DRY_ENTITLEMENTS"
    trap 'rm -f "$DRY_ENTITLEMENTS"' EXIT
fi

xattr -cr "$APP_PATH"

# ---- sign inside-out: nested Mach-O files first, then the bundle -----------
while IFS= read -r -d '' f; do
    if file -b "$f" | grep -q 'Mach-O'; then
        echo "  sign $(basename "$f")"
        codesign --force --options runtime "${TIMESTAMP_ARGS[@]}" --sign "$IDENTITY" "$f"
    fi
done < <(find "$APP_PATH/Contents" -type f \( -name '*.dylib' -o -name '*.so' -o -perm -u+x \) \
            ! -path "*/Contents/MacOS/DeezFuelGauge" -print0)

echo "  sign bundle"
codesign --force --options runtime "${TIMESTAMP_ARGS[@]}" \
    --entitlements "$ENTITLEMENTS" --sign "$IDENTITY" "$APP_PATH"

codesign --verify --deep --strict --verbose=2 "$APP_PATH"
codesign -d --entitlements - --xml "$APP_PATH" >/dev/null 2>&1 || die "entitlements not embedded"
codesign -dv "$APP_PATH" 2>&1 | grep -E 'Identifier|Format|flags|TeamIdentifier|Timestamp' || true

OUT_DIR="$(dirname "$APP_PATH")"
ZIP_PATH="$OUT_DIR/deez-fuel-gauge-mac-Universal.zip"

if [[ "$DRY_RUN" == 1 ]]; then
    rm -f "$ZIP_PATH"
    ditto -c -k --keepParent "$APP_PATH" "$ZIP_PATH"
    echo "Dry run OK: $APP_PATH"
    echo "Test zip (ad-hoc, not for distribution): $ZIP_PATH"
    exit 0
fi

# ---- notarize, staple, re-zip -----------------------------------------------
SUBMIT_ZIP="$OUT_DIR/notarize-submit.zip"
rm -f "$SUBMIT_ZIP"
ditto -c -k --keepParent "$APP_PATH" "$SUBMIT_ZIP"

echo "Submitting to Apple notary service (waits for result)..."
xcrun notarytool submit "$SUBMIT_ZIP" "${NOTARY_ARGS[@]}" --wait --output-format json \
    | tee "$OUT_DIR/notarize-result.json"
grep -q '"status" *: *"Accepted"' "$OUT_DIR/notarize-result.json" \
    || die "notarization not accepted; run: xcrun notarytool log <id> ${NOTARY_PROFILE:+--keychain-profile $NOTARY_PROFILE}"
rm -f "$SUBMIT_ZIP"

xcrun stapler staple "$APP_PATH"
xcrun stapler validate "$APP_PATH"
spctl -a -vv -t exec "$APP_PATH"

rm -f "$RELEASE_ZIP"
ditto -c -k --keepParent "$APP_PATH" "$RELEASE_ZIP"
echo "Notarized release: $RELEASE_ZIP"
