// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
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
                case IconId.ModularAvatarMenuInstaller:
                case IconId.ModularAvatarMenuItem:
                case IconId.ModularAvatarMenuGroup:
                    assetType = "VRCExpressionsMenu";
                    break;
                case IconId.ModularAvatarParameters:
                    assetType = "VRCExpressionParameters";
                    break;
                case IconId.ModularAvatarMergeAnimator:
                    assetType = "AnimatorController";
                    break;
                case IconId.ModularAvatarMergeBlendTree:
                    assetType = "AnimationClip";
                    break;
                case IconId.ModularAvatarMaterialSetter:
                case IconId.ModularAvatarMaterialSwap:
                    assetType = "Material";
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
                    assetType = "BlendshapeSync";
                    break;
                case IconId.ModularAvatarShapeChanger:
                    assetType = "ShapeChanger";
                    break;
                default:
                    return original;
            }
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return original;
            var badge = GetBadge(assetType);
            var badgePixels = badge != null ? ReadPixels(badge) : SymbolPixels(assetType, light);
            if (badgePixels == null) return original;
            var icon = Compose("MA_" + assetType, ReadPixels(original), badgePixels);
            return icon != null ? icon : original;
        }

        private static Texture2D BadgeAsset(string guid)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D GetBadge(string name)
        {
            Type type;
            switch (name)
            {
                // These are the icons assigned to the SDK's Expressions Menu and Parameters types.
                case "VRCExpressionsMenu":
                    return BadgeAsset("576142c89b11bc84e974b3740e480a63");
                case "VRCExpressionParameters":
                    return BadgeAsset("b54460437079b5a4fb73ecebc0aef4dc");
                case "AnimatorController": type = typeof(UnityEditor.Animations.AnimatorController); break;
                case "AnimationClip": type = typeof(AnimationClip); break;
                case "Material": type = typeof(Material); break;
                case "Mesh": type = typeof(Mesh); break;
                case "GameObject": type = typeof(GameObject); break;
                default: return null;
            }
            return EditorGUIUtility.ObjectContent(null, type).image as Texture2D;
        }

        private static Color32[] SymbolPixels(string name, bool light)
        {
            var pixels = new Color32[Size * Size];
            switch (name)
            {
                case "BoneProxy":
                    Circle(pixels, 18, 46, 12, false);
                    Circle(pixels, 46, 18, 12, false);
                    Stroke(pixels, 22, 42, 42, 22);
                    break;
                case "MergeArmature":
                    Stroke(pixels, 10, 52, 32, 28);
                    Stroke(pixels, 54, 52, 32, 28);
                    Stroke(pixels, 32, 28, 32, 10);
                    Circle(pixels, 10, 52, 6, true);
                    Circle(pixels, 54, 52, 6, true);
                    Circle(pixels, 32, 28, 6, true);
                    Circle(pixels, 32, 10, 6, true);
                    break;
                case "BlendshapeSync":
                    Stroke(pixels, 8, 44, 54, 44);
                    Stroke(pixels, 42, 56, 54, 44);
                    Stroke(pixels, 42, 32, 54, 44);
                    Stroke(pixels, 10, 20, 56, 20);
                    Stroke(pixels, 10, 20, 22, 32);
                    Stroke(pixels, 10, 20, 22, 8);
                    break;
                case "ShapeChanger":
                    for (int row = 0; row < 3; row++)
                    {
                        int y = 13 + row * 19;
                        int x = row == 1 ? 22 : 42;
                        Stroke(pixels, 7, y, 57, y);
                        Stroke(pixels, x, y - 7, x, y + 7, 8);
                    }
                    break;
                default: return null;
            }
            Tint(pixels, light);
            return pixels;
        }
    }
}
