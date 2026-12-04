#!/usr/bin/env bash
set -euo pipefail

APP=Calypso
RIDS=(win-x64 linux-x64 osx-x64 osx-arm64)

VERSION="${1:-}"

if [[ -z "$VERSION" ]]; then
  echo "Usage: $0 <version>" >&2
  echo "Example: $0 1.0.0" >&2
  exit 1
fi

# Strip a leading "v" if the user passes "v1.0.0"
VERSION="${VERSION#v}"

# Basic semver-ish sanity check (allows 1.0.0, 1.0.0-beta.1, etc.)
if [[ ! "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+([.-][0-9A-Za-z.-]+)?$ ]]; then
  echo "Error: '$VERSION' doesn't look like a version (expected e.g. 1.0.0 or 1.0.0-beta.1)" >&2
  exit 1
fi

echo ">>> Building $APP v$VERSION"

rm -rf ./publish
mkdir -p ./publish

for rid in "${RIDS[@]}"; do
  echo ">>> Publishing $rid"
  dotnet publish -c Release -r "$rid" --self-contained false \
    -p:PublishSingleFile=true \
    -p:PublishReadyToRun=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:Version="$VERSION" \
    -o "./publish/$rid"

  echo ">>> Zipping $rid"
  ( cd "./publish/$rid" && zip -r "../$APP-v$VERSION-$rid.zip" . )
done

echo
echo "Done:"
ls -lh ./publish/*.zip
