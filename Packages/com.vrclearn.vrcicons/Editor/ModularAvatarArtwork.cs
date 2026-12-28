// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEngine;
using static VRCLearn.VRCIcons.IconPixels;

namespace VRCLearn.VRCIcons
{
    internal static class ModularAvatarArtwork
    {
        internal static Texture2D Get(IconId id, Texture2D original, bool light)
        {
            string assetType;
            switch (id)
            {
                case IconId.ModularAvatarMenuInstallTarget:
                case IconId.ModularAvatarMenuInstaller:
                case IconId.ModularAvatarMenuItem:
                case IconId.ModularAvatarMenuGroup:
                    assetType = "VRCExpressionsMenu";
                    break;
                case IconId.ModularAvatarSyncParameterSequence:
                case IconId.ModularAvatarParameters:
                    assetType = "VRCExpressionParameters";
                    break;
                case IconId.ModularAvatarMergeAnimator:
                    assetType = "AnimatorController";
                    break;
                case IconId.ModularAvatarMergeBlendTree:
                    assetType = "BlendTree";
                    break;
                case IconId.ModularAvatarMaterialSetter:
                case IconId.ModularAvatarMaterialSwap:
                    assetType = "Material";
                    break;
                case IconId.VertexFilterByAxisComponent:
                case IconId.VertexFilterByBoneComponent:
                case IconId.VertexFilterByMaskComponent:
                case IconId.VertexFilterByShapeComponent:
                case IconId.VertexFilterByUVTileComponent:
                    assetType = "VertexFilter";
                    break;
                case IconId.ModularAvatarMeshCutter:
                    assetType = "MeshCutter";
                    break;
                case IconId.ModularAvatarScaleAdjuster:
                    assetType = "ScaleTool";
                    break;
                case IconId.ModularAvatarMoveTo:
                    assetType = "MoveTool";
                    break;
                case IconId.ModularAvatarVRChatSettings:
                    assetType = "Settings";
                    break;
                case IconId.ModularAvatarOutfitRoot:
                    assetType = "Cloth";
                    break;
                case IconId.ModularAvatarPBBlocker:
                    assetType = "PBBlocker";
                    break;
                case IconId.ModularAvatarRemoveVertexColor:
                    assetType = "RemoveVertexColor";
                    break;
                case IconId.ModularAvatarFloorAdjuster:
                    assetType = "FloorAdjuster";
                    break;
                case IconId.ModularAvatarWorldFixedObject:
                case IconId.ModularAvatarWorldScaleObject:
                    assetType = "VRCSceneDescriptor";
                    break;
                case IconId.ModularAvatarNativeFT:
                    assetType = "NativeFT";
                    break;
                case IconId.ModularAvatarMeshSettings:
                    assetType = "Mesh";
                    break;
                case IconId.ModularAvatarObjectToggle:
                    assetType = "GameObject";
                    break;
                case IconId.ModularAvatarBoneProxy:
                    assetType = "BoneProxy";
                    break;
                case IconId.ModularAvatarMergeArmature:
                    assetType = "MergeArmature";
                    break;
                case IconId.ModularAvatarBlendshapeSync:
                case IconId.ModularAvatarShapeChanger:
                    assetType = "BlendShape";
                    break;
                case IconId.ModularAvatarGlobalCollider:
                    assetType = "GlobalCollider";
                    break;
                case IconId.ModularAvatarConvertConstraints:
                    assetType = "ConstraintPin";
                    break;
                case IconId.ModularAvatarRenameVRChatCollisionTags:
                    assetType = "Pencil";
                    break;
                default:
                    return original;
            }
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return original;
            var badge = GetBadge(id == IconId.ModularAvatarMeshCutter ? "Mesh" : assetType, light);
            var badgePixels = badge != null ? ReadPixels(badge) : SymbolPixels(assetType, light);
            if (badgePixels == null) return original;
            if (id == IconId.ModularAvatarConvertConstraints) KeepConstraintPin(badgePixels);
            if (id == IconId.ModularAvatarMeshCutter) CutMesh(badgePixels, light);
            if (id == IconId.ModularAvatarPBBlocker)
            {
                // Fit the bone before adding the slash so its transparent margins don't shrink it.
                var rect = BadgeRect(badgePixels, Size);
                var bone = new Color32[badgePixels.Length];
                for (int i = 0; i < bone.Length; i++)
                    bone[i] = Sample(badgePixels, rect, i % Size, i / Size);
                badgePixels = bone;
                StrikeThrough(badgePixels, light, 3);
            }
            if (id == IconId.ModularAvatarRemoveVertexColor) StrikeThrough(badgePixels, light, 5);
            if (id == IconId.ModularAvatarBoneProxy) MirrorBone(badgePixels, light);
            var icon = Compose("MA_" + assetType, ReadPixels(original), new Rect(0, Size - 48, 48, 48), badgePixels);
            return icon != null ? icon : original;
        }

        private static Texture2D BadgeAsset(string guid)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D GetBadge(string name, bool light)
        {
            string prefix = light ? "" : "d_";
            switch (name)
            {
                case "VRCSceneDescriptor": return Icons.Preview(IconId.VRCSceneDescriptor, light);
                case "ScaleTool":
                case "MoveTool":
                case "Settings":
                    return EditorGUIUtility.Load($"Icons/{prefix}{name}@2x.png") as Texture2D;
                case "RemoveVertexColor":
                    return EditorGUIUtility.Load($"Icons/{prefix}ColorPicker.CycleColor.png") as Texture2D;
                case "PBBlocker":
                case "BoneProxy": return Icons.Preview(IconId.VRCPhysBone, light);
                case "GlobalCollider": return Icons.Preview(IconId.VRCPhysBoneCollider, light);
                // These are the icons assigned to the SDK's Expressions Menu and Parameters types.
                case "VRCExpressionsMenu":
                    return BadgeAsset("576142c89b11bc84e974b3740e480a63");
                case "VRCExpressionParameters":
                    return BadgeAsset("b54460437079b5a4fb73ecebc0aef4dc");
                case "AnimatorController":
                case "BlendTree":
                    return EditorGUIUtility.Load($"Icons/Processed/UnityEditor/Animations/{prefix}{name} Icon.asset") as Texture2D;
                case "ConstraintPin":
                    return EditorGUIUtility.Load($"Icons/Processed/UnityEngine/Animations/{prefix}ParentConstraint Icon.asset") as Texture2D;
                case "Cloth":
                case "Material":
                case "Mesh":
                case "GameObject":
                    return EditorGUIUtility.Load($"Icons/Processed/UnityEngine/{prefix}{name} Icon.asset") as Texture2D;
                default: return null;
            }
        }

        private static Color32[] SymbolPixels(string name, bool light)
        {
            if (name == "Pencil") return LoadArtwork(PencilGuid, Gray(light));
            if (name == "FloorAdjuster") return LoadArtwork(FloorAdjusterGuid, Gray(light));
            if (name == "NativeFT") return LoadArtwork(NativeFTGuid, Gray(light));
            if (name == "VertexFilter") return LoadArtwork(VertexFilterGuid, Gray(light));
            if (name == "BlendShape") return LoadArtwork(BlendShapeGuid, Gray(light));
            if (name != "MergeArmature") return null;
            var pixels = new Color32[Size * Size];
            Stroke(pixels, 10, 52, 32, 28);
            Stroke(pixels, 54, 52, 32, 28);
            Stroke(pixels, 32, 28, 32, 10);
            Circle(pixels, 10, 52, 6, true);
            Circle(pixels, 54, 52, 6, true);
            Circle(pixels, 32, 28, 6, true);
            Circle(pixels, 32, 10, 6, true);
            Tint(pixels, light);
            return pixels;
        }

        private static void StrikeThrough(Color32[] pixels, bool light, int gap)
        {
            var slash = Gray(light);
            for (int i = 0; i < pixels.Length; i++)
            {
                int distance = Mathf.Abs(i % Size + i / Size + 1 - Size);
                if (distance > 5 + gap) continue;
                if (distance > 5) pixels[i] = default;
                else
                {
                    pixels[i] = slash;
                    if (distance == 5) pixels[i].a = 128;
                }
            }
        }

        private static void CutMesh(Color32[] pixels, bool light)
        {
            var blade = Gray(light);
            for (int i = 0; i < pixels.Length; i++)
            {
                // Keep the upper-left mesh and leave a gap before the parallel blade.
                int diagonal = i % Size - i / Size;
                if (diagonal < -7) continue;
                if (diagonal == -7)
                    pixels[i].a = (byte)((pixels[i].a * 10 + 8) / 16);
                else if (diagonal >= 7 && diagonal <= 13)
                {
                    pixels[i] = blade;
                    if (diagonal == 7) pixels[i].a = 159;
                    if (diagonal == 13) pixels[i].a = 96;
                }
                else pixels[i] = default;
            }
        }

        private static void KeepConstraintPin(Color32[] pixels)
        {
            // The bottom quarter contains the gray needle. Above it only the pink head belongs to the pin.
            for (int i = Size * Size / 4; i < pixels.Length; i++)
            {
                var c = pixels[i];
                if (c.r <= c.g || c.b <= c.g) pixels[i] = default;
            }
        }
    }
}
