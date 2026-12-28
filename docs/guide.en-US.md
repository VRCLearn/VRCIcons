# Getting started

[VRCIcons](../README.md)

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

Place scripts in an `Editor` folder. For a custom assembly, reference `VRCLearn.VRCIcons.Editor`. The [catalog](../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md) lists every property and its source.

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

    public static GUIContent Simulate() =>
        new GUIContent("Gesture Manager", Icons.Tools.GestureManager);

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

With UPM or VPM, import **Icon button** under **Package Manager → VRCIcons → Samples** and open **Tools → VRCLearn → Samples → Icon button**.

VPM installs [EditorIcons](https://github.com/VRCLearn/EditorIcons) 1.0.0 or later automatically. For Git or UnityPackage installs, add it separately to use the browser.

Open **Tools → EditorIcons** to browse icons. These extensions use EditorIcons to display them.

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)
