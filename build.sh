#!/usr/bin/env bash
# Builds ready-to-run apps into artifacts/. They include .NET, so nothing has to be installed to use them.
#
#   ./build.sh                       every platform
#   ./build.sh osx-arm64 win-x64     only these
#
# Platforms: osx-arm64 (Apple Silicon), osx-x64 (Intel Mac), win-x64, linux-x64.
# The Mac apps can only be made on a Mac.
set -euo pipefail
cd "$(dirname "$0")"

name="FFT Save Editor"
project=src/FFTSaveEdit/FFTSaveEdit.vbproj
out=artifacts

if [ $# -gt 0 ]; then
  platforms=("$@")
elif [ "$(uname)" = Darwin ]; then
  platforms=(osx-arm64 osx-x64 win-x64 linux-x64)
else
  platforms=(win-x64 linux-x64)
fi

for platform in "${platforms[@]}"; do
  case $platform in
    osx-arm64 | osx-x64)
      [ "$(uname)" = Darwin ] || { echo "$platform can only be built on a Mac." >&2; exit 1; } ;;
    win-x64 | linux-x64) ;;
    *) echo "Unknown platform: $platform. Use osx-arm64, osx-x64, win-x64 or linux-x64." >&2; exit 1 ;;
  esac
done

version=$(dotnet msbuild "$project" -getProperty:Version)

publish() { # platform, folder, extra options
  local platform=$1 folder=$2
  shift 2
  dotnet publish "$project" -c Release -r "$platform" --self-contained -o "$folder" \
    -p:PublishSingleFile=true -p:DebugType=none --nologo -v quiet "$@"
}

for platform in "${platforms[@]}"; do
  echo "Building $platform..."
  work=$out/$platform
  package=FFTSaveEditor-$version-$platform
  rm -rf "$work" "$out/$package.zip" "$out/$package.tar.gz"
  mkdir -p "$work"

  case $platform in
    osx-*)
      app="$work/$name.app"
      mkdir -p "$app/Contents/Resources"
      publish "$platform" "$app/Contents/MacOS"
      cp src/FFTSaveEdit/Assets/app.icns LICENSE "$app/Contents/Resources/"
      cat > "$app/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>$name</string>
  <key>CFBundleDisplayName</key><string>$name</string>
  <key>CFBundleIdentifier</key><string>io.github.aldirafa.fftsaveeditnet</string>
  <key>CFBundleExecutable</key><string>FFTSaveEdit</string>
  <key>CFBundleIconFile</key><string>app</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>$version</string>
  <key>CFBundleVersion</key><string>$version</string>
  <key>LSMinimumSystemVersion</key><string>12.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST
      # Apple Silicon refuses unsigned apps. "-" signs without an Apple developer account.
      codesign --force --deep --sign - "$app"
      ditto -c -k --keepParent "$app" "$out/$package.zip"
      ;;
    win-x64)
      publish "$platform" "$work/$name" -p:IncludeNativeLibrariesForSelfExtract=true
      rm -f "$work/$name"/*.pdb # debug files of the graphics libraries, over 100 MB
      cp LICENSE "$work/$name/LICENSE.txt"
      (cd "$work" && zip -qr "../$package.zip" "$name")
      ;;
    linux-x64)
      publish "$platform" "$work/$name" -p:IncludeNativeLibrariesForSelfExtract=true
      cp LICENSE src/FFTSaveEdit/Assets/app.png "$work/$name/"
      COPYFILE_DISABLE=1 tar -czf "$out/$package.tar.gz" -C "$work" "$name"
      ;;
  esac
done

echo "Done:"
ls -1 "$out"/FFTSaveEditor-"$version"-*
