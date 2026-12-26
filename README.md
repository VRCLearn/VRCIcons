<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="website/favicon.png" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <strong>English</strong> &nbsp; · &nbsp; <a href="docs/README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="docs/README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="docs/README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="docs/assets/demos/en-US/overview.svg" width="100%" alt="VRCIcons · VRChat, Modular Avatar and Avatar Optimizer icons for the Unity Editor and C#."></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; Editor only &nbsp; · &nbsp; <a href="#installation">Installation</a> &nbsp; · &nbsp; <a href="#usage">User guide</a></p>

<p align="center"><a href="Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">Component catalog</a> · <a href="#usage">C# API</a> · <a href="#artwork">Artwork licenses</a></p>

## Features

### Find an icon and copy its C# property

Open **Tools → VRCLearn → VRCIcons**. Filter by category or type a menu label or C# class name. Click **Copy** to copy the full property expression.

<p align="center"><img src="docs/assets/demos/en-US/search.svg" alt="Search for PhysBone · Copy"></p>

### Preview sizes and backgrounds

Switch between 16, 32 and 64 px. Use **Light** to compare backgrounds. The API follows the editor theme.

<p align="center"><img src="docs/assets/demos/en-US/preview.svg" alt="Preview sizes and backgrounds"></p>

VRCIcons runs independently. The browser can preview bundled images without the component. The C# API requires the component type and, for some icons, the original package texture.

## Installation

Requires **Unity 2022.3 or newer**. Install once per project. The tools run only in the Editor.

### Install via Git

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/VRCIcons/releases) to pin a version.

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.vrcicons/package.json`.

### VPM & UnityPackage

**Using VCC or ALCOMD3?** [Add the VPM repository](https://vrclearn.github.io/VRCIcons/), then install **VRCIcons** in your project.

<details>
<summary><strong>Manual VPM repository URL</strong></summary>

Copy this URL into your package manager.

```text
https://vrclearn.github.io/VRCIcons/index.json
```

</details>

<details>
<summary><strong>UnityPackage · direct download</strong></summary>

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/VRCIcons/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/VRCIcons`.

</details>

## Usage

### C# API

Place scripts in an `Editor` folder. For a custom assembly, reference `VRCLearn.VRCIcons.Editor`. The [catalog](Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md) lists every property and its source.

```csharp
using UnityEngine;
using VRCLearn.VRCIcons;

static class ComponentLabels
{
    public static GUIContent Aim() =>
        new GUIContent("Aim constraint", Icons.VRChat.VRCAimConstraint);

    public static GUIContent Merge() =>
        new GUIContent("Merge animator", Icons.ModularAvatar.ModularAvatarMergeAnimator);

    public static GUIContent Optimize() =>
        new GUIContent("AAO Trace And Optimize", Icons.AvatarOptimizer.TraceAndOptimize);

    public static Texture2D Find(Component component) =>
        Icons.TryGet(component, out var icon) ? icon : null;
}
```

`Icons.Get` and `Icons.TryGet` accept a component or `System.Type` and search base types. When unavailable they return `null` or `false`. Keep text labels visible. Use shared textures on the editor main thread and never modify or destroy them.

### Optional integration

To support projects without VRCIcons, omit the package and assembly references and skip the sample. Call this method in `OnEnable` and keep the result for drawing.

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

<details>
<summary>Icon sources and caching</summary>

Seven VRChat components prefer the icon assigned to their script and use a bundled PNG if needed. Constraint icons combine Unity artwork with a pin and require a graphics device. Modular Avatar badges use native textures or custom designs. AAO pairs a shared mark with Unity icons or the VRCIcons PhysBone icon.

Textures load on demand and stay in memory until a domain reload. VRCIcons writes no disk cache and leaves the Inspector, scripts, components and assets unchanged.

</details>

### Sample and integrations

With UPM or VPM, import **Icon button** under **Package Manager → VRCIcons → Samples** and open **Tools → VRCLearn → Samples → Icon button**. These extensions also detect VRCIcons automatically.

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)

## License

Copyright (c) 2026 VRCLearn

### Code and documentation

For the source code, samples, tests, documentation and package metadata, choose
either the [MIT License](LICENSE-MIT.md) or the [Apache License, Version 2.0](LICENSE-APACHE.md).
This includes the code that draws and composites icons.

SPDX-License-Identifier: MIT OR Apache-2.0

<a id="artwork" name="artwork"></a>

### Original artwork

Edit the [SVG sources](Artwork/src) and [export the PNGs](Artwork/README.md) before packaging.
The Unity package uses the exported textures without any SVG tooling.

VRCLearn applies [CC0 1.0 Universal](https://github.com/VRCLearn/VRCIcons/blob/main/Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt) to its rights in

- all original graphic assets under `Artwork/src/` and `Icons/`, including its subdirectories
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
