# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.4.0] - 2026-12-29

### Added

- Add icons and C# lookup properties for 16 Modular Avatar components, bringing coverage to 35 components.
- Give the five Vertex Filters (Axis, Bone, Mask, Shape and UV Tile) a shared triangle badge. Add distinct badges for Mesh Cutter and Remove Vertex Color.
- Add badges for Scale Adjuster, Move To and Floor Adjuster. World Fixed Object and World Scale Object share the VRC Scene Descriptor globe.
- Add badges for VRChat Settings, Outfit Root, PhysBone Blocker and Native Facial Tracking.

## [1.3.0] - 2026-12-28

### Added

- Add Udon Behaviour and UdonSharp Behaviour icons under Worlds.
- Add a theme-aware LAC Texture Compressor icon under Tools and `Icons.Tools.LACTextureCompressor`.
- Add a shared icon for all VRCFury components in the Tools category and `Icons.Tools.VRCFury`.

### Changed

- VPM installs EditorIcons 1.0.0 or later. Git and UnityPackage installs remain independent.
- Move browsing to Tools → EditorIcons in the optional EditorIcons package. Keep the standalone VRCIcons C# API.
- Publish source-specific component rules for HierarchyDecorator and InspectorDecorator. The catalog returns artwork independently of script icon assignments. Update both consumers alongside this package.

## [1.2.0] - 2026-12-28

### Added

- Add a Gesture Manager icon for the original BlackStartX component. Search for GM under Tools or use `Icons.Tools.GestureManager`. The browser can preview the icon without Gesture Manager installed.

### Changed

- Center the standalone Avatar Optimizer mark and position it during badge composition to preserve existing component layouts.
- Separate installation and usage guides in five languages.

## [1.1.0] - 2026-12-26

### Added

- Add 17 theme-aware Avatar Optimizer icons, an AAO browser filter and `Icons.AvatarOptimizer` properties.
- Show Pipeline Manager in both Avatars and Worlds with an ID card icon and expose `Icons.VRChat.PipelineManager`.
- Add a theme-aware globe for VRC Scene Descriptor in the Worlds category and expose `Icons.VRChat.VRCSceneDescriptor`.
- Add Modular Avatar icons for Menu Install Target, Sync Parameter Sequence, Convert Constraints, Global Collider and Rename VRChat Collision Tags. The catalog now covers 50 components.

### Changed

- Use the native Blend Tree badge, mirrored bone and shared blend shape artwork for Modular Avatar.
- Maintain original icons as editable SVGs and export PNGs for Unity without adding package dependencies.

### Fixed

- Match Modular Avatar badges and VRChat constraint bodies to the selected preview theme while keeping constraint pins teal.

- Show bundled icon previews, including Mirror Reflection, when the corresponding component is unavailable.

## [1.0.1] - 2026-12-15

### Changed

- Add package keywords and descriptions in Simplified and Traditional Chinese, Japanese and Korean.

## [1.0.0] - 2026-12-15

### Added

- Browse and search icons for 26 VRChat and Modular Avatar component types in **Tools → VRCLearn → VRCIcons**. Preview at 16, 32 or 64 pixels and copy C# property references.
- Query icons from editor scripts by component, type or class name property. Missing components return `null` and do not require installing an SDK.
- Use installed artwork, original icons and theme-aware badges. HierarchyDecorator discovers the provider automatically when both packages are installed.
- Install via VPM, Unity Package Manager or UnityPackage on Unity 2022.3 or newer. The library has no required package dependencies.

Choose MIT or Apache-2.0 for the code. Original artwork is available under CC0-1.0. Third-party textures retain their own terms.

[Unreleased]: https://github.com/VRCLearn/VRCIcons/compare/1.2.0...HEAD
[1.2.0]: https://github.com/VRCLearn/VRCIcons/compare/1.1.0...1.2.0
[1.1.0]: https://github.com/VRCLearn/VRCIcons/compare/1.0.1...1.1.0
[1.0.1]: https://github.com/VRCLearn/VRCIcons/compare/1.0.0...1.0.1
[1.0.0]: https://github.com/VRCLearn/VRCIcons/releases/tag/1.0.0
