#!/usr/bin/env bash
# Makes app.png, app.ico and app.icns from app.svg. Only needed after changing the drawing.
# Runs on a Mac and needs: brew install librsvg imagemagick
set -euo pipefail
cd "$(dirname "$0")/src/FFTSaveEdit/Assets"

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

# macOS expects empty space around an icon, Windows and Linux do not.
sed 's/viewBox="0 0 1024 1024"/viewBox="92 92 840 840"/' app.svg > "$work/full.svg"

rsvg-convert -w 256 "$work/full.svg" -o app.png
for size in 16 24 32 48 64 128 256; do
  rsvg-convert -w $size "$work/full.svg" -o "$work/$(printf %03d $size).png"
done
magick "$work"/[0-9]*.png app.ico

mkdir "$work/app.iconset"
for size in 16 32 128 256 512; do
  rsvg-convert -w $size app.svg -o "$work/app.iconset/icon_${size}x${size}.png"
  rsvg-convert -w $((size * 2)) app.svg -o "$work/app.iconset/icon_${size}x${size}@2x.png"
done
iconutil -c icns "$work/app.iconset" -o app.icns
