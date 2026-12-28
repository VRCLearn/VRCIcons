# Component properties

All properties return a shared UnityEngine.Texture2D or null. `Icons.Get` and `Icons.TryGet` look up catalog artwork by type, including base types.

EditorIcons reads `Icons.RegisterPack`, `Icons.RegisterIcons` and `Icons.RegisterComponentRules` for all consumers. Open **Tools → EditorIcons** with both packages installed. The catalog ID is the property path without `Icons.`, for example `IconCatalog.Get("com.vrclearn.vrcicons", "VRChat.VRCPhysBone")`. Modular Avatar rules require the MA script texture (GUID `a8edd5bd1a0a64a40aa99cc09fb5f198`, local file ID `2800000`). Other rules require a script with no assigned icon. Changing a script icon does not change the catalog.

| Property | Source |
| --- | --- |
| `Icons.Tools.LACTextureCompressor` | Theme-aware LAC lettermark for Limitex Avatar Compressor |
| `Icons.Tools.VRCFury` | Bundled VRCF lettermark shared by VRCFury components, including haptics, gizmos and Udon behaviours |
| `Icons.Tools.GestureManager` | Bundled speech bubble with a gray play button |
| `Icons.VRChat.VRCAvatarDescriptor` | Bundled PNG |
| `Icons.VRChat.VRCSceneDescriptor` | Bundled theme-aware globe PNG |
| `Icons.VRChat.PipelineManager` | Bundled teal ID card PNG for avatars and worlds |
| `Icons.VRChat.UdonBehaviour` | Bundled two-row Udon mark |
| `Icons.VRChat.UdonSharpBehaviour` | Theme-aware U# mark for UdonSharp scripts. |
| `Icons.VRChat.VRCMirrorReflection` | Bundled PNG |
| `Icons.VRChat.VRCPhysBone` | Bundled PNG |
| `Icons.VRChat.VRCPhysBoneCollider` | Bundled PNG |
| `Icons.VRChat.VRCContactReceiver` | Bundled PNG |
| `Icons.VRChat.VRCContactSender` | Bundled PNG |
| `Icons.VRChat.VRCAimConstraint` | Tinted Unity constraint icon |
| `Icons.VRChat.VRCLookAtConstraint` | Tinted Unity constraint icon |
| `Icons.VRChat.VRCParentConstraint` | Tinted Unity constraint icon |
| `Icons.VRChat.VRCPositionConstraint` | Tinted Unity constraint icon |
| `Icons.VRChat.VRCRotationConstraint` | Tinted Unity constraint icon |
| `Icons.VRChat.VRCScaleConstraint` | Tinted Unity constraint icon |
| `Icons.ModularAvatar.ModularAvatarMenuInstaller` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarMenuItem` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarMenuGroup` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarParameters` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarMergeAnimator` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarMergeBlendTree` | MA script icon with theme-aware Unity BlendTree badge |
| `Icons.ModularAvatar.ModularAvatarMaterialSetter` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarMaterialSwap` | MA script icon with native badge when available |
| `Icons.ModularAvatar.VertexFilterByAxisComponent` | MA script icon with shared triangle vertex badge |
| `Icons.ModularAvatar.VertexFilterByBoneComponent` | MA script icon with shared triangle vertex badge |
| `Icons.ModularAvatar.VertexFilterByMaskComponent` | MA script icon with shared triangle vertex badge |
| `Icons.ModularAvatar.VertexFilterByShapeComponent` | MA script icon with shared triangle vertex badge |
| `Icons.ModularAvatar.VertexFilterByUVTileComponent` | MA script icon with shared triangle vertex badge |
| `Icons.ModularAvatar.ModularAvatarMeshCutter` | MA script icon with diagonally cut Unity mesh badge |
| `Icons.ModularAvatar.ModularAvatarScaleAdjuster` | MA script icon with Unity scale tool badge |
| `Icons.ModularAvatar.ModularAvatarMoveTo` | MA script icon with Unity move tool badge |
| `Icons.ModularAvatar.ModularAvatarVRChatSettings` | MA script icon with Unity settings gear badge |
| `Icons.ModularAvatar.ModularAvatarOutfitRoot` | MA script icon with Unity Cloth T-shirt badge |
| `Icons.ModularAvatar.ModularAvatarPBBlocker` | MA script icon with crossed-out VRC PhysBone badge |
| `Icons.ModularAvatar.ModularAvatarRemoveVertexColor` | MA script icon with crossed-out Unity color picker badge |
| `Icons.ModularAvatar.ModularAvatarFloorAdjuster` | MA script icon with ground line and vertical double arrow badge |
| `Icons.ModularAvatar.ModularAvatarWorldFixedObject` | MA script icon with shared VRC Scene Descriptor globe badge |
| `Icons.ModularAvatar.ModularAvatarWorldScaleObject` | MA script icon with shared VRC Scene Descriptor globe badge |
| `Icons.ModularAvatar.ModularAvatarNativeFT` | MA script icon with facial tracking frame badge |
| `Icons.ModularAvatar.ModularAvatarMeshSettings` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarObjectToggle` | MA script icon with native badge when available |
| `Icons.ModularAvatar.ModularAvatarBoneProxy` | MA script icon with mirrored gray PhysBone badge |
| `Icons.ModularAvatar.ModularAvatarMergeArmature` | MA script icon with custom function badge |
| `Icons.ModularAvatar.ModularAvatarBlendshapeSync` | MA script icon with shared BlendShape badge |
| `Icons.ModularAvatar.ModularAvatarShapeChanger` | MA script icon with shared BlendShape badge |
| `Icons.ModularAvatar.ModularAvatarMenuInstallTarget` | MA script icon with VRC Expressions Menu badge |
| `Icons.ModularAvatar.ModularAvatarSyncParameterSequence` | MA script icon with VRC Expression Parameters badge |
| `Icons.ModularAvatar.ModularAvatarConvertConstraints` | MA script icon with Unity ParentConstraint pin only |
| `Icons.ModularAvatar.ModularAvatarGlobalCollider` | MA script icon with VRC PhysBone Collider badge |
| `Icons.ModularAvatar.ModularAvatarRenameVRChatCollisionTags` | MA script icon with shared pencil badge |
| `Icons.AvatarOptimizer.TraceAndOptimize` | Centered AAO mark |
| `Icons.AvatarOptimizer.MergeSkinnedMesh` | AAO mark + Unity `SkinnedMeshRenderer` |
| `Icons.AvatarOptimizer.MergeBone` | AAO mark + horizontally mirrored, theme-gray `VRCPhysBone` |
| `Icons.AvatarOptimizer.MergePhysBone` | AAO mark + VRCIcons `VRCPhysBone` |
| `Icons.AvatarOptimizer.MergeMaterial` | AAO mark + Unity `Material` |
| `Icons.AvatarOptimizer.MergeToonLitMaterial` | AAO mark + Unity `Shader` |
| `Icons.AvatarOptimizer.RemoveMeshByBlendShape` | AAO mark + Unity mesh and shared blend shape symbol |
| `Icons.AvatarOptimizer.RemoveMeshByMask` | AAO mark + Unity mesh and `UI/RectMask2D` |
| `Icons.AvatarOptimizer.RemoveMeshByUVTile` | AAO mark + Unity mesh and `UI/PositionAsUV1` without axes |
| `Icons.AvatarOptimizer.RemoveMeshInBox` | AAO mark + Unity mesh and box collider |
| `Icons.AvatarOptimizer.RemoveZeroSizedPolygon` | AAO mark + Unity `PolygonCollider2D` |
| `Icons.AvatarOptimizer.FreezeBlendShape` | AAO mark + shared blend shape symbol and snowflake |
| `Icons.AvatarOptimizer.RenameBlendShape` | AAO mark + shared blend shape symbol and pencil |
| `Icons.AvatarOptimizer.MakeChildren` | AAO mark + parent and child nodes |
| `Icons.AvatarOptimizer.MaxTextureSize` | AAO mark + Unity `Texture` |
| `Icons.AvatarOptimizer.ClearEndpointPosition` | AAO mark + bone over PhysBone + solid end bone |
| `Icons.AvatarOptimizer.ReplaceEndBoneWithEndpointPosition` | AAO mark + PhysBone over bone + blue hollow endpoint |
