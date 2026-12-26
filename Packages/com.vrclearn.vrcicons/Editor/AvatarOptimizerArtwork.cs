// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static VRCLearn.VRCIcons.IconPixels;

namespace VRCLearn.VRCIcons
{
    internal static class AvatarOptimizerArtwork
    {
        internal static readonly Dictionary<IconId, string> Labels = new Dictionary<IconId, string>
        {
            { IconId.TraceAndOptimize, "AAO Trace And Optimize" },
            { IconId.MergeSkinnedMesh, "AAO Merge Skinned Mesh" },
            { IconId.MergeBone, "AAO Merge Bone" },
            { IconId.MergePhysBone, "AAO Merge PhysBone" },
            { IconId.MergeMaterial, "AAO Merge Material" },
            { IconId.MergeToonLitMaterial, "AAO Merge Toon Lit Material" },
            { IconId.RemoveMeshByBlendShape, "AAO Remove Mesh By BlendShape" },
            { IconId.RemoveMeshByMask, "AAO Remove Mesh By Mask" },
            { IconId.RemoveMeshByUVTile, "AAO Remove Mesh By UV Tile" },
            { IconId.RemoveMeshInBox, "AAO Remove Mesh By Box" },
            { IconId.RemoveZeroSizedPolygon, "AAO Remove Zero Sized Polygon" },
            { IconId.FreezeBlendShape, "AAO Freeze BlendShapes" },
            { IconId.RenameBlendShape, "AAO Rename BlendShape" },
            { IconId.MakeChildren, "AAO Make Children" },
            { IconId.MaxTextureSize, "AAO Max Texture Size" },
            { IconId.ClearEndpointPosition, "AAO Clear Endpoint Position" },
            { IconId.ReplaceEndBoneWithEndpointPosition, "AAO Replace End Bone With Endpoint Position" },
        };

        private const string AvatarOptimizerGuid = "8fa0565c088d4853b5dab83ea71a7123";
        private const string BlendShapeGuid = "bbaa26bef460422486d3fa9dd3f65746";
        private const string PencilGuid = "0c364929f7ad4b3898418f587af7826f";
        private const string SnowflakeGuid = "15cb85f0689e4df2b12e6674d0350e47";
        private const string MakeChildrenGuid = "d03d5926e39241fba6d611ce92aadd12";
        private const string EndBoneGuid = "7f9523111fad42108d0b78bd2ca96c78";
        private const string EndpointPositionGuid = "8e32b8b3387544ecb724986c802752d8";

        private static Color32[] LoadArtwork(string guid, Color32? tint = null)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null || !texture.isReadable || texture.width != Size || texture.height != Size)
                throw new System.InvalidOperationException($"Expected readable {Size}x{Size} artwork: {guid} ({path})");

            var pixels = texture.GetPixels32();
            if (tint.HasValue)
                Tint(pixels, tint.Value);
            else if (QualitySettings.activeColorSpace == ColorSpace.Linear)
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = ((Color)pixels[i]).linear;
            return pixels;
        }

        private static Color32[] mark;
        private static Color32[] Mark => mark ??= LoadArtwork(AvatarOptimizerGuid);

        internal static Texture2D Get(IconId id, bool light)
        {
            string name = "AAO_" + id;
            if (id == IconId.TraceAndOptimize)
            {
                var centered = new Color[Size * Size];
                for (int y = 0; y < Size / 2; y++)
                    for (int x = 0; x < Size - 4; x++)
                        centered[(y + Size / 4) * Size + x + 4] = Mark[(y + Size / 2) * Size + x];
                return Create(name, centered);
            }

            var gray = Gray(light);
            if (id == IconId.MakeChildren)
                return Compose(name, Mark, LoadArtwork(MakeChildrenGuid, gray), markSize: Size, badgeSize: 32);
            if (id == IconId.FreezeBlendShape || id == IconId.RenameBlendShape)
            {
                string symbol = id == IconId.FreezeBlendShape ? SnowflakeGuid : PencilGuid;
                return ComposePair(name, Mark, new Rect(0, 0, Size, Size),
                    LoadArtwork(BlendShapeGuid, gray), LoadArtwork(symbol, gray));
            }
            if (id == IconId.ClearEndpointPosition || id == IconId.ReplaceEndBoneWithEndpointPosition)
            {
                if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;
                var sourceBone = Icons.Preview(IconId.VRCPhysBone, light);
                if (sourceBone == null) return null;
                var physBone = ReadPixels(sourceBone);
                bool solid = id == IconId.ClearEndpointPosition;
                var endpoint = solid ? LoadArtwork(EndBoneGuid, gray) :
                    LoadArtwork(EndpointPositionGuid, physBone[(Size / 2) * Size + Size / 2]);
                var bone = (Color32[])physBone.Clone();
                MirrorBone(bone, light);
                // The conversion result crosses in front of the original bone.
                var front = solid ? bone : physBone;
                var back = solid ? physBone : bone;
                for (int i = 0; i < front.Length; i++)
                    if (front[i].a == 0) front[i] = back[i];
                return ComposePair(name, Mark, new Rect(0, 0, Size, Size), front, endpoint, badgeSize: 32);
            }
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;

            // Select Unity's artwork for the preview skin, independent of the active editor theme.
            string prefix = light ? "" : "d_";
            Texture2D ComponentIcon(System.Type type) =>
                EditorGUIUtility.Load($"Icons/Processed/UnityEngine/{prefix}{type.Name} Icon.asset") as Texture2D;

            Texture2D source;
            switch (id)
            {
                case IconId.MergeSkinnedMesh: source = ComponentIcon(typeof(SkinnedMeshRenderer)); break;
                case IconId.MergeBone:
                case IconId.MergePhysBone: source = Icons.Preview(IconId.VRCPhysBone, light); break;
                case IconId.MergeMaterial: source = ComponentIcon(typeof(Material)); break;
                case IconId.MergeToonLitMaterial: source = ComponentIcon(typeof(Shader)); break;
                case IconId.RemoveZeroSizedPolygon: source = ComponentIcon(typeof(PolygonCollider2D)); break;
                case IconId.MaxTextureSize: source = ComponentIcon(typeof(Texture)); break;
                case IconId.RemoveMeshByBlendShape:
                    return MeshRemoval(name, ComponentIcon(typeof(Mesh)), LoadArtwork(BlendShapeGuid, gray));
                case IconId.RemoveMeshByUVTile:
                case IconId.RemoveMeshByMask:
                    bool uv = id == IconId.RemoveMeshByUVTile;
                    string icon = uv ? "PositionAsUV1" : "RectMask2D";
                    var detail = EditorGUIUtility.Load($"Icons/Processed/UnityEngine/UI/{prefix}{icon} Icon.asset") as Texture2D;
                    if (detail == null) return null;
                    var pixels = ReadPixels(detail);
                    if (uv) RemoveUvAxes(pixels);
                    return MeshRemoval(name, ComponentIcon(typeof(Mesh)), pixels);
                case IconId.RemoveMeshInBox:
                    var box = ComponentIcon(typeof(BoxCollider));
                    return box == null ? null : MeshRemoval(name, ComponentIcon(typeof(Mesh)), ReadPixels(box));
                default: throw new System.ArgumentOutOfRangeException(nameof(id));
            }
            if (source == null) return null;
            var badge = ReadPixels(source);
            if (id == IconId.MergeBone) MirrorBone(badge, light);
            return Compose(name, Mark, badge, markSize: Size, badgeSize: 32);
        }

        private static void MirrorBone(Color32[] pixels, bool light)
        {
            for (int y = 0; y < Size; y++)
                System.Array.Reverse(pixels, y * Size, Size);
            Tint(pixels, light);
        }

        private static void RemoveUvAxes(Color32[] pixels)
        {
            // PositionAsUV1 has a 20 x 20 checker starting at (8, 8) on Unity's 32 px canvas.
            const int start = Size / 4;
            const int end = Size * 7 / 8;
            const int corner = Size / 8;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    int i = y * Size + x;
                    if (x < start || y < start || x >= end || y >= end)
                        pixels[i] = default;
                    // Extend the two filled tiles into the gaps left by the arrowheads.
                    else if (x < start + corner && y >= Size * 5 / 8)
                        pixels[i] = pixels[y * Size + start + corner];
                    else if (y < start + corner && x >= Size * 5 / 8)
                        pixels[i] = pixels[(start + corner) * Size + x];
                }
        }

        private static Texture2D MeshRemoval(string name, Texture2D mesh, Color32[] qualifier)
        {
            return mesh == null ? null :
                ComposePair(name, Mark, new Rect(0, 0, Size, Size), ReadPixels(mesh), qualifier);
        }
    }
}
