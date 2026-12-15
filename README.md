# VRCIcons

Editor-only access to icons for 26 VRChat and Modular Avatar component types. Available icons depend on the installed components and their source textures.

## Installation

Install one copy using any of these methods.

- **VPM** — Add the [VRCIcons repository](https://vrclearn.github.io/VRCIcons/) to VCC or ALCOMD3 and install VRCIcons. The index URL is `https://vrclearn.github.io/VRCIcons/index.json`.
- **Unity Package Manager** — Choose **Add package from git URL** and enter `https://github.com/VRCLearn/VRCIcons.git#1.0.0`.
- **UnityPackage** — Import the `.unitypackage` from [Releases](https://github.com/VRCLearn/VRCIcons/releases) into your project.

### Local installation

Use Unity 2022.3 or newer. In Package Manager choose **Add package from disk** and select this package's `package.json`. Alternatively, install one copy in `Packages/com.vrclearn.vrcicons`. No VRChat, Modular Avatar or UnityDecorator assembly reference is required by the library.

## Browse

Open **Tools → VRCLearn → VRCIcons**. Search by the component menu label or C# class name. Filter by category and preview at 16, 32 or 64 pixels on a dark or light background. The bundled avatar descriptor and mirror plus the four custom Modular Avatar badges use #555555 on light backgrounds and #C4C4C4 on dark ones. The public API follows the editor theme. **Copy** copies a fully qualified property expression. Unavailable entries remain searchable and distinguish a missing component from a missing native icon.

## Editor API

Place scripts in an Editor folder. For a custom editor assembly, reference `VRCLearn.VRCIcons.Editor`. Each property uses the exact C# class name. See [all properties](https://github.com/VRCLearn/VRCIcons/blob/1.0.0/Documentation~/Catalog.md).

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

`Icons.Get` and `Icons.TryGet` accept a component or a `System.Type`. They walk base types. Unknown types, missing packages and unavailable textures return null or false. Keep text labels usable without icons. Use shared textures on the editor main thread and never modify or destroy them.

With a package installation, import **Icon button** from Samples for a working editor window.

## Optional lookup without an assembly reference

If your tool must also work without VRCIcons, omit the package and assembly references and skip the sample. For one icon, call this method in your editor class's `OnEnable` and retain the result for drawing.

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

## Sources and lifetime

- The avatar descriptor, mirror, PhysBone, collider and two contacts prefer the assigned script icon. When the installed component has none, VRCIcons loads one of six bundled PNGs. Missing component types still return null.
- Six constraints use Unity's corresponding icons with a tinted pin. Compositing requires a graphics device.
- Modular Avatar uses its installed script icons. Bone Proxy, Merge Armature, Blendshape Sync and Shape Changer use custom function badges. Other badges come from native textures when available.

Textures are requested on demand and cached in memory until a domain reload. No PNG files or disk cache are created. Uninstalling an SDK removes that integration after script reload. The library does not modify the Inspector, scripts, components or assets.

## Licensing

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md) for the code and examples.
[Original artwork](LICENSE.md) under `Icons/` and original graphics drawn by the
package are available under [CC0-1.0](Icons/LICENSE.txt). Textures returned by the API may
include [third-party resources](THIRD-PARTY-NOTICES.md) with separate terms.
