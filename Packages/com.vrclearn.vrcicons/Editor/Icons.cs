// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "VRCLearn.VRCIcons.Icons")]

namespace VRCLearn.VRCIcons
{
    /// <summary>Editor-only, shared textures. Call on the main thread. Do not modify or destroy returned textures.</summary>
    public static class Icons
    {
        private static readonly Dictionary<(IconId, bool), Texture2D> Cache = new Dictionary<(IconId, bool), Texture2D>();
        private static readonly Dictionary<Type, IconId> Matches = new Dictionary<Type, IconId>();
        private static readonly Dictionary<IconId, Type> Components = new Dictionary<IconId, Type>();
        private static Dictionary<Type, MonoScript> scripts;

        static Icons()
        {
            Register(IconId.VRCAvatarDescriptor, "VRC.SDK3.Avatars.Components.VRCAvatarDescriptor, VRCSDK3A");
            Register(IconId.VRCSceneDescriptor, "VRC.SDK3.Components.VRCSceneDescriptor, VRCSDK3");
            Register(IconId.PipelineManager, "VRC.Core.PipelineManager, VRCCore-Editor");
            Register(IconId.VRCMirrorReflection, "VRC.SDK3.Components.VRCMirrorReflection, VRCSDK3");
            Register(IconId.VRCPhysBone, "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBone, VRC.SDK3.Dynamics.PhysBone");
            Register(IconId.VRCPhysBoneCollider, "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBoneCollider, VRC.SDK3.Dynamics.PhysBone");
            Register(IconId.VRCContactReceiver, "VRC.SDK3.Dynamics.Contact.Components.VRCContactReceiver, VRC.SDK3.Dynamics.Contact");
            Register(IconId.VRCContactSender, "VRC.SDK3.Dynamics.Contact.Components.VRCContactSender, VRC.SDK3.Dynamics.Contact");
            Register(IconId.VRCAimConstraint, "VRC.SDK3.Dynamics.Constraint.Components.VRCAimConstraint, VRC.SDK3.Dynamics.Constraint");
            Register(IconId.VRCLookAtConstraint, "VRC.SDK3.Dynamics.Constraint.Components.VRCLookAtConstraint, VRC.SDK3.Dynamics.Constraint");
            Register(IconId.VRCParentConstraint, "VRC.SDK3.Dynamics.Constraint.Components.VRCParentConstraint, VRC.SDK3.Dynamics.Constraint");
            Register(IconId.VRCPositionConstraint, "VRC.SDK3.Dynamics.Constraint.Components.VRCPositionConstraint, VRC.SDK3.Dynamics.Constraint");
            Register(IconId.VRCRotationConstraint, "VRC.SDK3.Dynamics.Constraint.Components.VRCRotationConstraint, VRC.SDK3.Dynamics.Constraint");
            Register(IconId.VRCScaleConstraint, "VRC.SDK3.Dynamics.Constraint.Components.VRCScaleConstraint, VRC.SDK3.Dynamics.Constraint");
            Register(IconId.ModularAvatarMenuInstaller, "nadena.dev.modular_avatar.core.ModularAvatarMenuInstaller, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMenuItem, "nadena.dev.modular_avatar.core.ModularAvatarMenuItem, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMenuGroup, "nadena.dev.modular_avatar.core.ModularAvatarMenuGroup, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarParameters, "nadena.dev.modular_avatar.core.ModularAvatarParameters, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMergeAnimator, "nadena.dev.modular_avatar.core.ModularAvatarMergeAnimator, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMergeBlendTree, "nadena.dev.modular_avatar.core.ModularAvatarMergeBlendTree, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMaterialSetter, "nadena.dev.modular_avatar.core.ModularAvatarMaterialSetter, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMaterialSwap, "nadena.dev.modular_avatar.core.ModularAvatarMaterialSwap, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMeshSettings, "nadena.dev.modular_avatar.core.ModularAvatarMeshSettings, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarObjectToggle, "nadena.dev.modular_avatar.core.ModularAvatarObjectToggle, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarBoneProxy, "nadena.dev.modular_avatar.core.ModularAvatarBoneProxy, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarMergeArmature, "nadena.dev.modular_avatar.core.ModularAvatarMergeArmature, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarBlendshapeSync, "nadena.dev.modular_avatar.core.ModularAvatarBlendshapeSync, nadena.dev.modular-avatar.core");
            Register(IconId.ModularAvatarShapeChanger, "nadena.dev.modular_avatar.core.ModularAvatarShapeChanger, nadena.dev.modular-avatar.core");
            foreach (var id in AvatarOptimizerArtwork.Labels.Keys)
                Register(id, $"Anatawa12.AvatarOptimizer.{id}, com.anatawa12.avatar-optimizer.runtime");
        }

        private static void Register(IconId id, string qualifiedName)
        {
            var type = Type.GetType(qualifiedName, false);
            if (type == null) return;
            Matches.Add(type, id);
            Components.Add(id, type);
        }

        public static class VRChat
        {
            public static Texture2D VRCAvatarDescriptor => Get(IconId.VRCAvatarDescriptor);
            public static Texture2D VRCSceneDescriptor => Get(IconId.VRCSceneDescriptor);
            public static Texture2D PipelineManager => Get(IconId.PipelineManager);
            public static Texture2D VRCMirrorReflection => Get(IconId.VRCMirrorReflection);
            public static Texture2D VRCPhysBone => Get(IconId.VRCPhysBone);
            public static Texture2D VRCPhysBoneCollider => Get(IconId.VRCPhysBoneCollider);
            public static Texture2D VRCContactReceiver => Get(IconId.VRCContactReceiver);
            public static Texture2D VRCContactSender => Get(IconId.VRCContactSender);
            public static Texture2D VRCAimConstraint => Get(IconId.VRCAimConstraint);
            public static Texture2D VRCLookAtConstraint => Get(IconId.VRCLookAtConstraint);
            public static Texture2D VRCParentConstraint => Get(IconId.VRCParentConstraint);
            public static Texture2D VRCPositionConstraint => Get(IconId.VRCPositionConstraint);
            public static Texture2D VRCRotationConstraint => Get(IconId.VRCRotationConstraint);
            public static Texture2D VRCScaleConstraint => Get(IconId.VRCScaleConstraint);
        }

        public static class ModularAvatar
        {
            public static Texture2D ModularAvatarMenuInstaller => Get(IconId.ModularAvatarMenuInstaller);
            public static Texture2D ModularAvatarMenuItem => Get(IconId.ModularAvatarMenuItem);
            public static Texture2D ModularAvatarMenuGroup => Get(IconId.ModularAvatarMenuGroup);
            public static Texture2D ModularAvatarParameters => Get(IconId.ModularAvatarParameters);
            public static Texture2D ModularAvatarMergeAnimator => Get(IconId.ModularAvatarMergeAnimator);
            public static Texture2D ModularAvatarMergeBlendTree => Get(IconId.ModularAvatarMergeBlendTree);
            public static Texture2D ModularAvatarMaterialSetter => Get(IconId.ModularAvatarMaterialSetter);
            public static Texture2D ModularAvatarMaterialSwap => Get(IconId.ModularAvatarMaterialSwap);
            public static Texture2D ModularAvatarMeshSettings => Get(IconId.ModularAvatarMeshSettings);
            public static Texture2D ModularAvatarObjectToggle => Get(IconId.ModularAvatarObjectToggle);
            public static Texture2D ModularAvatarBoneProxy => Get(IconId.ModularAvatarBoneProxy);
            public static Texture2D ModularAvatarMergeArmature => Get(IconId.ModularAvatarMergeArmature);
            public static Texture2D ModularAvatarBlendshapeSync => Get(IconId.ModularAvatarBlendshapeSync);
            public static Texture2D ModularAvatarShapeChanger => Get(IconId.ModularAvatarShapeChanger);
        }

        public static class AvatarOptimizer
        {
            public static Texture2D TraceAndOptimize => Get(IconId.TraceAndOptimize);
            public static Texture2D MergeSkinnedMesh => Get(IconId.MergeSkinnedMesh);
            public static Texture2D MergeBone => Get(IconId.MergeBone);
            public static Texture2D MergePhysBone => Get(IconId.MergePhysBone);
            public static Texture2D MergeMaterial => Get(IconId.MergeMaterial);
            public static Texture2D MergeToonLitMaterial => Get(IconId.MergeToonLitMaterial);
            public static Texture2D RemoveMeshByBlendShape => Get(IconId.RemoveMeshByBlendShape);
            public static Texture2D RemoveMeshByMask => Get(IconId.RemoveMeshByMask);
            public static Texture2D RemoveMeshByUVTile => Get(IconId.RemoveMeshByUVTile);
            public static Texture2D RemoveMeshInBox => Get(IconId.RemoveMeshInBox);
            public static Texture2D RemoveZeroSizedPolygon => Get(IconId.RemoveZeroSizedPolygon);
            public static Texture2D FreezeBlendShape => Get(IconId.FreezeBlendShape);
            public static Texture2D RenameBlendShape => Get(IconId.RenameBlendShape);
            public static Texture2D MakeChildren => Get(IconId.MakeChildren);
            public static Texture2D MaxTextureSize => Get(IconId.MaxTextureSize);
            public static Texture2D ClearEndpointPosition => Get(IconId.ClearEndpointPosition);
            public static Texture2D ReplaceEndBoneWithEndpointPosition => Get(IconId.ReplaceEndBoneWithEndpointPosition);
        }

        public static Texture2D Get(Component component) => component != null ? Get(component.GetType()) : null;

        public static Texture2D Get(Type type)
        {
            for (var current = type; current != null; current = current.BaseType)
                if (Matches.TryGetValue(current, out var id)) return Get(id);
            return null;
        }

        public static bool TryGet(Component component, out Texture2D icon) => (icon = Get(component)) != null;
        public static bool TryGet(Type type, out Texture2D icon) => (icon = Get(type)) != null;

        internal static Type ComponentType(IconId id) => Components.TryGetValue(id, out var type) ? type : null;

        internal static Texture2D Get(IconId id) => Components.ContainsKey(id) ? Preview(id, !EditorGUIUtility.isProSkin) : null;

        internal static Texture2D Preview(IconId id, bool light)
        {
            var type = ComponentType(id);
            var key = (id, light && id != IconId.PipelineManager);
            // Cache a missing source, but rebuild a Unity texture that was destroyed.
            if (Cache.TryGetValue(key, out var icon) && (ReferenceEquals(icon, null) || icon != null))
                return icon;
            return Cache[key] = Load(id, type, light);
        }

        private static Texture2D ScriptIcon(Type type)
        {
            if (scripts == null)
            {
                scripts = new Dictionary<Type, MonoScript>();
                foreach (var script in MonoImporter.GetAllRuntimeMonoScripts())
                {
                    if (script == null || (!script.name.StartsWith("VRC", StringComparison.Ordinal) &&
                        !script.name.StartsWith("ModularAvatar", StringComparison.Ordinal))) continue;
                    var componentType = script.GetClass();
                    if (componentType != null && Matches.ContainsKey(componentType))
                        scripts[componentType] = script;
                }
            }

            // A DLL thumbnail identifies the assembly, not the component.
            if (!scripts.TryGetValue(type, out var source) || source == null) return null;
            return EditorGUIUtility.GetIconForObject(source) as Texture2D;
        }

        private static Texture2D BundledIcon(IconId id)
        {
            string path;
            switch (id)
            {
                case IconId.VRCAvatarDescriptor: path = AssetDatabase.GUIDToAssetPath("c192d5342fd24148a2cc53986cc7532e"); break;
                case IconId.VRCMirrorReflection: path = AssetDatabase.GUIDToAssetPath("4a2b4e16df2e4cfd93e5772865c6e610"); break;
                case IconId.VRCPhysBone: path = AssetDatabase.GUIDToAssetPath("50d1897da169479dbe6fb24f9b62518c"); break;
                case IconId.VRCPhysBoneCollider: path = AssetDatabase.GUIDToAssetPath("e7e07e06f34c4f2e96fa17cd3b47a9c8"); break;
                case IconId.VRCContactReceiver: path = AssetDatabase.GUIDToAssetPath("c197db74d15f42cdaaf5c9386ccdb867"); break;
                case IconId.VRCContactSender: path = AssetDatabase.GUIDToAssetPath("492c2d68f2e84548a2b12f135f896e31"); break;
                default: return null;
            }
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D Load(IconId id, Type type, bool light)
        {
            if (AvatarOptimizerArtwork.Labels.ContainsKey(id)) return AvatarOptimizerArtwork.Get(id, light);
            if (id == IconId.PipelineManager) return IconPixels.PipelineManager();
            if (type == null) return BundledPreview(id, light);
            switch (id)
            {
                case IconId.VRCAimConstraint: return ConstraintArtwork.Get("AimConstraint Icon");
                case IconId.VRCLookAtConstraint: return ConstraintArtwork.Get("LookAtConstraint Icon");
                case IconId.VRCParentConstraint: return ConstraintArtwork.Get("ParentConstraint Icon");
                case IconId.VRCPositionConstraint: return ConstraintArtwork.Get("PositionConstraint Icon");
                case IconId.VRCRotationConstraint: return ConstraintArtwork.Get("RotationConstraint Icon");
                case IconId.VRCScaleConstraint: return ConstraintArtwork.Get("ScaleConstraint Icon");
            }

            var original = ScriptIcon(type);
            if (original != null) return ModularAvatarArtwork.Get(id, original, light);
            return BundledPreview(id, light);
        }

        private static Texture2D BundledPreview(IconId id, bool light)
        {
            if (id == IconId.VRCSceneDescriptor) return IconPixels.SceneDescriptor(light);
            var bundled = BundledIcon(id);
            // Both bundled masks already use the dark editor gray (#C4C4C4).
            if (light && bundled != null && (id == IconId.VRCAvatarDescriptor || id == IconId.VRCMirrorReflection) &&
                SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                return IconPixels.LightMask(bundled);
            return bundled;
        }
    }

    internal static class IconPixels
    {
        internal const int Size = 64;
        private static readonly List<Texture2D> Generated = new List<Texture2D>();

        static IconPixels()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Clear;
            EditorApplication.quitting += Clear;
        }

        internal static Color32 Gray(bool light)
        {
            byte value = light ? (byte)85 : (byte)196;
            Color color = new Color32(value, value, value, 255);
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;
        }

        internal static Color32 VrcAccent
        {
            get
            {
                Color32 color = new Color32(43, 170, 193, 255);
                return QualitySettings.activeColorSpace == ColorSpace.Linear ? (Color32)((Color)color).linear : color;
            }
        }

        internal static Texture2D PipelineManager()
        {
            var pixels = new Color[Size * Size];
            Color ink = VrcAccent;
            // Cut ID out of a rounded card on the 16 px preview grid.
            for (int i = 0; i < pixels.Length; i++)
            {
                float x = i % Size + 0.5f;
                float y = Mathf.Abs(i / Size + 0.5f - Size / 2f);
                float dx = Mathf.Max(0f, Mathf.Abs(x - 32f) - 21f);
                float dy = Mathf.Max(0f, y - 13f);
                float card = 7f - Mathf.Sqrt(dx * dx + dy * dy);

                // Round the caps of the I and the two left corners of the D.
                float stem = Mathf.Abs(x - 22f);
                float cap = new Vector2(Mathf.Max(0f, stem - 4.5f), y - 10f).magnitude;
                float letterI = 2.25f - Mathf.Min(cap, new Vector2(stem, Mathf.Max(0f, y - 10f)).magnitude);

                float bowl = new Vector2(Mathf.Max(0f, x - 38f), y).magnitude;
                float corner = new Vector2(Mathf.Max(0f, 37f - x), Mathf.Max(0f, y - 7f)).magnitude;
                float outer = Mathf.Min(5.25f - corner, 12.25f - bowl);
                float inner = Mathf.Min(0.75f - corner, 7.75f - bowl);
                float letterD = Mathf.Min(outer, -inner);
                ink.a = Mathf.Clamp01(0.5f + Mathf.Min(card, -Mathf.Max(letterI, letterD)));
                pixels[i] = ink;
            }
            return Create(nameof(IconId.PipelineManager), pixels);
        }

        internal static Texture2D SceneDescriptor(bool light)
        {
            var pixels = new Color[Size * Size];
            Color ink = Gray(light);
            // A single equator and two circular meridian arcs stay distinct at 16 px.
            const float radius = 26f;
            const float offset = 24f;
            float arcRadius = Mathf.Sqrt(radius * radius + offset * offset);
            for (int i = 0; i < pixels.Length; i++)
            {
                float x = Mathf.Abs(i % Size + 0.5f - Size / 2f);
                float y = Mathf.Abs(i / Size + 0.5f - Size / 2f);
                float rim = Mathf.Sqrt(x * x + y * y) - radius;
                float arc = Mathf.Sqrt((x + offset) * (x + offset) + y * y) - arcRadius;
                float grid = Mathf.Min(y, Mathf.Abs(arc));
                float stroke = Mathf.Min(Mathf.Abs(rim) - 2.5f, grid - 2f);
                ink.a = Mathf.Clamp01(0.5f - Mathf.Max(rim - 2.5f, stroke));
                pixels[i] = ink;
            }
            return Create(nameof(IconId.VRCSceneDescriptor), pixels);
        }

        internal static Texture2D LightMask(Texture2D source)
        {
            var mask = ReadPixels(source);
            var pixels = new Color[mask.Length];
            Color gray = Gray(true);
            for (int index = 0; index < mask.Length; index++)
            {
                gray.a = mask[index].a / 255f;
                pixels[index] = gray;
            }
            return Create(source.name, pixels);
        }

        internal static Texture2D Create(string iconName, Color[] pixels)
        {
            var icon = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true)
            {
                name = iconName,
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            try
            {
                icon.SetPixels(pixels);
                icon.Apply(false, true);
                Generated.Add(icon);
                return icon;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(icon);
                throw;
            }
        }

        internal static void Tint(Color32[] pixels, bool light) => Tint(pixels, Gray(light));

        internal static void Tint(Color32[] pixels, Color32 color)
        {
            for (int index = 0; index < pixels.Length; index++)
            {
                color.a = pixels[index].a;
                pixels[index] = color;
            }
        }

        internal static void Stroke(Color32[] pixels, float x1, float y1, float x2, float y2, float width = 5)
        {
            var start = new Vector2(x1, y1);
            var direction = new Vector2(x2 - x1, y2 - y1);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    var point = new Vector2(x + 0.5f, y + 0.5f);
                    float t = Mathf.Clamp01(Vector2.Dot(point - start, direction) / direction.sqrMagnitude);
                    Paint(pixels, x, y, width * 0.5f + 0.5f - Vector2.Distance(point, start + direction * t));
                }
        }

        internal static void Circle(Color32[] pixels, float cx, float cy, float radius, bool filled)
        {
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    Paint(pixels, x, y, filled ? radius + 0.5f - distance : 3f - Mathf.Abs(distance - radius));
                }
        }

        private static void Paint(Color32[] pixels, int x, int y, float coverage)
        {
            byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(coverage) * 255);
            if (alpha <= pixels[y * Size + x].a) return;
            pixels[y * Size + x].a = alpha;
        }

        private static readonly Color32[] DarkShape = ShapeLayers(false);
        private static readonly Color32[] LightShape = ShapeLayers(true);

        internal static Color32[] BlendShape(bool light) => light ? LightShape : DarkShape;

        private static Color32[] ShapeLayers(bool light)
        {
            Color ink = Gray(light);
            var pixels = new Color32[Size * Size];
            // Work on a 16-unit grid. The key sits one unit above and right of center.
            const float scale = Size / 16f;
            for (int i = 0; i < pixels.Length; i++)
            {
                float x = (i % Size + 0.5f) / scale - 8f;
                float y = (i / Size + 0.5f) / scale - 8f;
                float outline = Mathf.Abs(ShapeDistance(x, y, 6.5f, 4.75f, 1f));
                // The half-unit coverage expansion below brings the key radius to 0.625.
                float key = ShapeDistance(x - 1f, y - 1f, 3.5f, 2f, 0.125f);
                // Full opacity on both shapes, with coverage only at the edges.
                ink.a = Mathf.Clamp01(0.5f + scale * (0.5f - Mathf.Min(outline, key)));
                pixels[i] = ink;
            }
            return pixels;
        }

        private static float ShapeDistance(float x, float y, float halfSize, float cut, float radius)
        {
            // Inset each edge by the same distance before rounding, including the 45-degree cuts.
            halfSize -= radius;
            cut -= (2f - Mathf.Sqrt(2f)) * radius;

            // Fold both clipped corners onto the same diagonal segment.
            float limit = 2f * halfSize - cut;
            float diagonal = Mathf.Abs(x - y) - limit;
            float box = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) - halfSize;
            if (box <= 0f && diagonal <= 0f) return Mathf.Max(box, diagonal * 0.70710678f) - radius;

            float dx = x - Mathf.Clamp(x, -halfSize, halfSize);
            float dy = y - Mathf.Clamp(y, -halfSize, halfSize);
            if (Mathf.Abs((x - dx) - (y - dy)) <= limit) return Mathf.Sqrt(dx * dx + dy * dy) - radius;

            float beyondEnd = Mathf.Max(0f, Mathf.Abs(x + y) - cut);
            return Mathf.Sqrt(0.5f * (diagonal * diagonal + beyondEnd * beyondEnd)) - radius;
        }

        // Keep both symbols at the same scale, in separate cells below the package mark.
        internal static Texture2D ComposePair(string name, Color32[] mark, Rect markRect,
            Color32[] left, Color32[] right, float badgeSize = 28)
        {
            var first = BadgeRect(left, badgeSize);
            var second = BadgeRect(right, badgeSize);
            if (first.width <= 0 || second.width <= 0) return null;
            float inset = (Size / 2 - badgeSize) / 2;
            first.position += new Vector2(-Size / 2 - inset, inset);
            second.position += new Vector2(-inset, inset);
            var pixels = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    if (y >= Size / 2)
                        pixels[y * Size + x] = Sample(mark, markRect, x, y);
                    else
                        pixels[y * Size + x] = x < Size / 2 ? Sample(left, first, x, y) : Sample(right, second, x, y);
                }
            return Create(name, pixels);
        }

        internal static Texture2D Compose(string name, Color32[] mainPixels, Color32[] badgePixels,
            float markSize = 48f, float badgeSize = Size * (40f / 66f))
        {
            var markRect = new Rect(0, Size - markSize, markSize, markSize);
            var badgeRect = BadgeRect(badgePixels, badgeSize);
            if (badgeRect.width <= 0f) return null;
            var pixels = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    // Retain the package mark above-left and place the function badge below-right.
                    Color main = Sample(mainPixels, markRect, x, y);
                    Color overlay = Sample(badgePixels, badgeRect, x, y);
                    float alpha = overlay.a + main.a * (1f - overlay.a);
                    if (alpha <= 0f) continue;
                    Color color = (overlay * overlay.a + main * (main.a * (1f - overlay.a))) / alpha;
                    color.a = alpha;
                    pixels[y * Size + x] = color;
                }
            return Create(name, pixels);
        }

        internal static Rect BadgeRect(Color32[] pixels, float side)
        {
            // Unity 2022.3 PrefabOverlayAdded: bottom-right 40 x 40 on a 66 x 66 canvas.
            int left = Size, bottom = Size, right = -1, top = -1;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    if (pixels[y * Size + x].a < 128) continue;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    bottom = Math.Min(bottom, y);
                    top = Math.Max(top, y);
                }
            if (right < left) return Rect.zero;

            // Fit the visible artwork, keeping its aspect ratio regardless of transparent margins.
            float scale = side / Math.Max(right - left + 1, top - bottom + 1);
            return new Rect(Size - side * 0.5f - (left + right + 1) * scale * 0.5f,
                side * 0.5f - (bottom + top + 1) * scale * 0.5f, Size * scale, Size * scale);
        }

        internal static Color Sample(Color32[] pixels, Rect rect, int x, int y)
        {
            if (!rect.Contains(new Vector2(x + 0.5f, y + 0.5f))) return Color.clear;
            float u = Mathf.Clamp((x + 0.5f - rect.x) * Size / rect.width - 0.5f, 0, Size - 1);
            float v = Mathf.Clamp((y + 0.5f - rect.y) * Size / rect.height - 0.5f, 0, Size - 1);
            int left = Mathf.FloorToInt(u), bottom = Mathf.FloorToInt(v);
            int right = Mathf.Min(left + 1, Size - 1), top = Mathf.Min(bottom + 1, Size - 1);
            Color a = Premultiply(pixels[bottom * Size + left]);
            Color b = Premultiply(pixels[bottom * Size + right]);
            Color c = Premultiply(pixels[top * Size + left]);
            Color d = Premultiply(pixels[top * Size + right]);
            Color sample = Color.Lerp(Color.Lerp(a, b, u - left), Color.Lerp(c, d, u - left), v - bottom);
            if (sample.a <= 0f) return Color.clear;
            float alpha = sample.a;
            sample /= alpha;
            sample.a = alpha;
            return sample;
        }

        private static Color Premultiply(Color color)
        {
            return new Color(color.r * color.a, color.g * color.a, color.b * color.a, color.a);
        }

        internal static Color32[] ReadPixels(Texture source)
        {
            var target = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            var previous = RenderTexture.active;
            var copy = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true);
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                copy.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                return copy.GetPixels32();
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.DestroyImmediate(copy);
            }
        }

        private static void Clear()
        {
            foreach (Texture2D icon in Generated)
                if (icon != null) UnityEngine.Object.DestroyImmediate(icon);
            Generated.Clear();
        }
    }
}
