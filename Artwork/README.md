# Icon artwork

Use Node.js 22 or newer. From this directory run `npm ci --ignore-scripts` once, then `npm run watch` while editing. Saving an SVG under `src/` regenerates the matching PNG under `../Packages/com.vrclearn.vrcicons/Icons/`. Stop the watcher with Ctrl+C.

- `npm run build` exports all icons once and writes only changed PNGs.
- `npm run check` verifies the PNGs without writing files. CI checks for missing, outdated and orphaned PNGs before packaging.
- Commit the SVG and PNG together. Preserve the Unity .meta file and GUID when updating an icon.

Use self-contained SVG paths and shapes with a 64 × 64 px canvas. Keep the AAO mark centered. The editor shifts it up 16 px and left 4 px when composing badges. Common symbols use alpha as a mask, with color supplied by the editor. Keep these PNGs and the AAO mark readable and uncompressed. The Unity package only needs the PNGs.

The LAC lettermark uses Noto Mono Regular converted to paths. The exporter does not require a font installation.

The SVG artwork is released under [CC0 1.0](../Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt). Unity-supplied constraint icons are tinted in the editor and are not part of this source set.
