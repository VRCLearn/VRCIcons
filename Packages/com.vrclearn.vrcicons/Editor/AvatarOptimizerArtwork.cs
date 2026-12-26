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

        private static readonly Color32[] Mark = BuildMark();

        private static Color32[] BuildMark()
        {
            // ALCOM green. Reserve the lower half of the canvas for the function badge.
            Color color = new Color32(3, 189, 124, 255);
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) color = color.linear;
            var mark = new Color32[Size * Size];
            const float scale = 33.6f / 57f;
            const int samples = 4;
            for (int y = 0; y < Size / 2; y++)
                for (int x = 0; x < Size; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < samples; sy++)
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float u = (x + (sx + 0.5f) / samples - 28.5f) * scale - 0.63f;
                            float v = (y + (sy + 0.5f) / samples - 16f) * scale;
                            if (InsideMark(u, v)) hits++;
                        }
                    color.a = hits / (float)(samples * samples);
                    mark[(Size - 1 - y) * Size + x] = color;
                }
            return mark;
        }

        private static bool InsideMark(float x, float y)
        {
            if (Mathf.Abs(y) > 6.6f) return false;

            // The leading slash and the left stem of A have identical weight and slope.
            const float weight = 2.95f;
            float height = y + 6.6f;
            float stem = x + 0.34f * y + 3.7f;
            float span = 1.52f + height * 0.37f;
            float slash = -stem - span - 1.6f;
            if (slash >= 0f && slash < weight) return true;
            if (Mathf.Abs(stem) < span)
                return Mathf.Abs(stem) > span - weight || (height >= 8.45f && height < 10.8f);

            // A slightly squarer O needs less shear to look parallel to the A.
            const float exponent = 2.45f;
            float dx = (x - 7.9f + 0.255f * y) * 1.115f;
            float radius = Mathf.Pow(Mathf.Pow(Mathf.Abs(dx), exponent) +
                Mathf.Pow(Mathf.Abs(y), exponent), 1f / exponent);
            return radius > 3.54f && radius < 6.6f;
        }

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

            Color32[] badge = Symbol(id, light);
            if (id == IconId.FreezeBlendShape || id == IconId.RenameBlendShape)
                return ComposePair(name, Mark, new Rect(0, 0, Size, Size), BlendShape(light), badge);
            if (id == IconId.ClearEndpointPosition || id == IconId.ReplaceEndBoneWithEndpointPosition)
            {
                if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;
                var sourceBone = Icons.Preview(IconId.VRCPhysBone, light);
                if (sourceBone == null) return null;
                var physBone = ReadPixels(sourceBone);
                if (id == IconId.ReplaceEndBoneWithEndpointPosition)
                    Tint(badge, physBone[(Size / 2) * Size + Size / 2]);
                var bone = (Color32[])physBone.Clone();
                MirrorBone(bone, light);
                // The conversion result crosses in front of the original bone.
                var front = id == IconId.ClearEndpointPosition ? bone : physBone;
                var back = id == IconId.ClearEndpointPosition ? physBone : bone;
                for (int i = 0; i < front.Length; i++)
                    if (front[i].a == 0) front[i] = back[i];
                return ComposePair(name, Mark, new Rect(0, 0, Size, Size), front, badge, badgeSize: 32);
            }
            if (badge != null) return Compose(name, Mark, badge, markSize: Size, badgeSize: 32);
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
                    return MeshRemoval(name, ComponentIcon(typeof(Mesh)), BlendShape(light));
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
            badge = ReadPixels(source);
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

        private static Color32[] Symbol(IconId id, bool light)
        {
            var p = new Color32[Size * Size];
            switch (id)
            {
                case IconId.RenameBlendShape:
                    // Leave a gap between the nib and the text baseline at 16 px.
                    for (int i = 0; i < p.Length; i++)
                    {
                        float x = i % Size + 0.5f;
                        float y = i / Size + 0.5f;
                        float along = x + y;
                        float across = Mathf.Abs(x - y);
                        float edge = Mathf.Min(12 - across, (along - 5) * 0.72f - across);
                        float cap = Mathf.Max(85 - along, Mathf.Min(along - 96, 111 - along));
                        p[i].a = (byte)Mathf.RoundToInt(255 * Mathf.Clamp01(0.5f + Mathf.Min(edge, cap) * 0.7071f));
                    }
                    Stroke(p, 31, 7, 58, 7, 9);
                    break;
                case IconId.FreezeBlendShape:
                    for (int i = 0; i < 6; i++)
                    {
                        float angle = i * Mathf.PI / 3;
                        var axis = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                        var end = new Vector2(32, 32) + axis * 27;
                        var fork = end - axis * 13;
                        var side = new Vector2(axis.y, -axis.x) * 8;
                        var a = end - axis * 4 + side;
                        var b = end - axis * 4 - side;
                        Stroke(p, 32, 32, end.x, end.y, 7);
                        Stroke(p, a.x, a.y, fork.x, fork.y, 6);
                        Stroke(p, b.x, b.y, fork.x, fork.y, 6);
                    }
                    break;
                case IconId.MakeChildren:
                    Circle(p, 32, 52, 9, true);
                    Stroke(p, 32, 52, 32, 32, 7);
                    Stroke(p, 11, 32, 53, 32, 7);
                    for (int x = 11; x <= 53; x += 42)
                    {
                        Stroke(p, x, 32, x, 12, 7);
                        Circle(p, x, 12, 9, true);
                    }
                    break;
                case IconId.ClearEndpointPosition:
                case IconId.ReplaceEndBoneWithEndpointPosition:
                    // Solid joint for a real end bone, hollow target for a virtual endpoint.
                    bool bone = id == IconId.ClearEndpointPosition;
                    Circle(p, 10, 10, 8, true);
                    Stroke(p, 10, 10, bone ? 40 : 29, bone ? 40 : 29, 8);
                    Circle(p, 48, 48, 12, bone);
                    break;
                default: return null;
            }
            if (id != IconId.ReplaceEndBoneWithEndpointPosition) Tint(p, light);
            return p;
        }
    }
}
