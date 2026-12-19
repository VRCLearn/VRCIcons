# VRCIcons

[![Latest release](https://img.shields.io/github/v/release/VRCLearn/VRCIcons?color=a78bfa)](https://github.com/VRCLearn/VRCIcons/releases/latest)
![Unity 2022.3 or newer](https://img.shields.io/badge/Unity-2022.3%2B-555555)
[![Code licensing](https://img.shields.io/badge/code-MIT%20OR%20Apache--2.0-555555)](#license)
[![Original artwork](https://img.shields.io/badge/original%20artwork-CC0--1.0-555555)](https://github.com/VRCLearn/VRCIcons/blob/main/Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt)
[![Install via VPM](https://img.shields.io/badge/VPM-Install-a78bfa)](https://vrclearn.github.io/VRCIcons/)

A shared Unity Editor icon library for VRChat and Modular Avatar, with a searchable browser and C# API for component icon lookup.

## Features

- Search by component name or C# class and preview icons in light and dark themes.
- Copy a ready-to-use C# expression or look up an icon by component instance or type.
- Use the library directly or make icon support optional in your editor extension.

## Requirements

Unity **2022.3 or newer**. VRCIcons runs only in the Unity Editor. Install one copy per project.

The library works without UnityDecorator, the VRChat SDK or Modular Avatar. To display an icon, the corresponding component type must be installed. Some icons also require textures from the installed package.

## Installation

### VPM

Open the [VPM repository](https://vrclearn.github.io/VRCIcons/), add it to VCC or ALCOMD3, then install **VRCIcons**. To add the repository manually, use `https://vrclearn.github.io/VRCIcons/index.json`.

### Unity Package Manager

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/VRCIcons/releases) to pin a version.

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.vrcicons/package.json`. You can also embed the package in `Packages/com.vrclearn.vrcicons`.

### UnityPackage

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/VRCIcons/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/VRCIcons`.

## Getting Started

Open **Tools → VRCLearn → VRCIcons**. Search for a component and click **Copy** on its row to copy its fully qualified C# property expression.

## Usage

### Icon Browser

Search by component menu label or C# class name. Filter by category and preview icons at 16, 32 or 64 pixels on a dark or light background. Unavailable entries remain searchable. The browser tells you whether the component or its native icon is missing.

The public API follows the editor theme. The bundled avatar descriptor and mirror icons and four custom Modular Avatar badges use `#555555` on light backgrounds and `#C4C4C4` on dark ones.

### Editor API

Place scripts in an Editor folder. For a custom editor assembly, reference `VRCLearn.VRCIcons.Editor`. Each property uses the exact C# class name.

```csharp
using UnityEngine;
using VRCLearn.VRCIcons;

static class ComponentLabels
{
    public static GUIContent Aim() =>
        new GUIContent("Aim constraint", Icons.VRChat.VRCAimConstraint);

    public static GUIContent Merge() =>
        new GUIContent("Merge animator", Icons.ModularAvatar.ModularAvatarMergeAnimator);

    public static Texture2D Find(Component component) =>
        Icons.TryGet(component, out var icon) ? icon : null;
}
```

### Component Lookup

`Icons.Get` and `Icons.TryGet` accept a component or a `System.Type`. They walk base types. Unknown types, missing packages and unavailable textures return null or false. Keep text labels usable without icons. Use shared textures on the editor main thread and never modify or destroy them.

### Optional Integration

If your tool must also work without VRCIcons, omit the package and assembly references and skip the sample. For one icon, call this method in your editor class's `OnEnable` and retain the result for drawing.

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

### Samples

For a UPM or VPM installation, open VRCIcons in Package Manager and import **Icon button** from **Samples**. Open **Tools → VRCLearn → Samples → Icon button** to try the example window.

## Icon Catalog

The [component catalog](https://github.com/VRCLearn/VRCIcons/blob/main/Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md) lists each property and its icon source. Use the exact class name under `Icons.VRChat` or `Icons.ModularAvatar`.

## Sources and Lifetime

- The avatar descriptor, mirror, PhysBone, collider and two contacts prefer the assigned script icon. When the installed component has none, VRCIcons loads one of six bundled PNGs. Missing component types still return null.
- Six constraints use Unity's corresponding icons with a tinted pin. Compositing requires a graphics device.
- Modular Avatar uses its installed script icons. Bone Proxy, Merge Armature, Blendshape Sync and Shape Changer use custom function badges. Other badges come from native textures when available.

Textures are requested on demand and cached in memory until a domain reload. No PNG files or disk cache are created. Uninstalling an SDK removes that integration after script reload. The library does not modify the Inspector, scripts, components or assets.

## Integrations

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) and [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) discover VRCIcons as a component icon provider. Your own editor tools can use the same icons without installing either extension or UnityDecorator.

## License

Copyright (c) 2026 VRCLearn

### Code and documentation

For the source code, samples, tests, documentation and package metadata, choose
either the [MIT License](LICENSE-MIT.md) or the [Apache License, Version 2.0](LICENSE-APACHE.md).
This includes the code that draws and composites icons.

SPDX-License-Identifier: MIT OR Apache-2.0

### Original artwork

VRCLearn applies [CC0 1.0 Universal](https://github.com/VRCLearn/VRCIcons/blob/main/Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt) to its rights in

- all original graphic assets under `Icons/`, including its subdirectories
- original graphic designs drawn programmatically by VRCIcons, including standalone badges

You may reuse these graphics without attribution, including in commercial projects.
For composites, CC0 covers only the original graphic elements. The drawing and
compositing code is covered by the software licenses above.

Only add original artwork to `Icons/` if you have authority to release it under CC0.
Keep third-party artwork outside this directory.

SPDX-License-Identifier: CC0-1.0

### Installed resources

An API result may contain third-party artwork, even when a bundled PNG exists
for that component. The package license expression describes the distribution
as a whole. Each part has the terms above. See the
[third-party notices](THIRD-PARTY-NOTICES.md) before redistributing textures.
