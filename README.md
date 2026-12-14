# VRCIcons

A Unity Editor icon library for VRChat and Modular Avatar tools. Use any of the 26 icons by ID without installing an SDK, HierarchyDecorator or UnityDecorator.

## Local installation

Use Unity 2022.3 or newer. In Package Manager choose **Add package from disk** and select this package's `package.json`. For a project-local installation, place the package in `Packages/com.vrclearn.vrcicons`. Install only one copy.

When moving from a HierarchyDecorator build with embedded VRChat artwork, update HierarchyDecorator first. The six PNGs retain their asset GUIDs.

## Browse

Open **Tools → VRCLearn → VRCIcons**. Search by identifier or filter by category. Preview at 16, 32 or 64 pixels on a dark or light background. **Copy** copies a fully qualified C# expression. **Ping** selects a source PNG in the Project window. Generated textures live in memory.

## Editor API

Place scripts in an Editor folder. With a custom assembly definition, make it Editor-only and add a reference to `VRCLearn.VRCIcons.Editor`.

```csharp
using UnityEngine;
using VRCLearn.VRCIcons;

static class ComponentLabels
{
    public static GUIContent PhysBoneButton() =>
        new GUIContent(" PhysBone", Icons.Get(IconId.PhysBone));

    public static Texture2D Find(Component component) =>
        Icons.TryGet(component, out var icon) ? icon : null;
}
```

`Icons.Get` and `Icons.TryGet` accept an `IconId`, `System.Type` or `UnityEngine.Component`. Type lookup matches both assembly and class names and walks base types. Unknown types, missing components and unavailable textures return null or false. Use the main thread. Treat returned textures as shared, read-only editor resources. A graphics device is required to compose generated artwork.

Import **Icon button** from the Samples tab for a working editor window.

## Artwork

- Six PNGs live under `Icons/VRChat` for the avatar descriptor, mirror, PhysBone, collider, sender and receiver.
- Six constraint icons use Unity's built-in artwork with a tinted pin.
- Fourteen Modular Avatar icons combine a script icon with a function badge. Without the corresponding packages, the library draws a letter M and uses built-in or procedural symbols.

The library does not change scripts, components, assets or native Inspector icons. Editors that support the optional component icon provider can use type lookup automatically. See [the catalog](Documentation~/Catalog.md) for all identifiers.

## Distribution

Local development only. Licensing is pending. No SDK or Modular Avatar binaries are bundled.
