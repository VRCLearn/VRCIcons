// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[assembly: System.Reflection.AssemblyMetadata("VRCLearn.EditorIconRules", "VRCLearn.VRCIcons.Icons")]

namespace VRCLearn.VRCIcons
{
    /// <summary>Editor-only, shared textures. Call on the main thread. Do not modify or destroy returned textures.</summary>
    public static partial class Icons
    {
        private static readonly Dictionary<(IconId, bool), Texture2D> Cache = new Dictionary<(IconId, bool), Texture2D>();
        private static readonly Dictionary<Type, IconId> Matches = new Dictionary<Type, IconId>();
        private static readonly Dictionary<IconId, Type> Components = new Dictionary<IconId, Type>();
        private const string ModularAvatarIcon = "a8edd5bd1a0a64a40aa99cc09fb5f198";
        private static readonly Dictionary<IconId, string> SourceIcons = new Dictionary<IconId, string>();

        static Icons()
        {
            EditorApplication.projectChanged += InvalidateArtwork;
            Register(IconId.VRCAvatarDescriptor, "VRC.SDK3.Avatars.Components.VRCAvatarDescriptor, VRCSDK3A");
            Register(IconId.VRCSceneDescriptor, "VRC.SDK3.Components.VRCSceneDescriptor, VRCSDK3");
            Register(IconId.PipelineManager, "VRC.Core.PipelineManager, VRCCore-Editor");
            Register(IconId.UdonBehaviour, "VRC.Udon.UdonBehaviour, VRC.Udon");
            Register(IconId.UdonSharpBehaviour, "UdonSharp.UdonSharpBehaviour, UdonSharp.Runtime");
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
            Register(IconId.ModularAvatarMenuInstaller, "nadena.dev.modular_avatar.core.ModularAvatarMenuInstaller, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMenuItem, "nadena.dev.modular_avatar.core.ModularAvatarMenuItem, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMenuGroup, "nadena.dev.modular_avatar.core.ModularAvatarMenuGroup, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarParameters, "nadena.dev.modular_avatar.core.ModularAvatarParameters, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMergeAnimator, "nadena.dev.modular_avatar.core.ModularAvatarMergeAnimator, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMergeBlendTree, "nadena.dev.modular_avatar.core.ModularAvatarMergeBlendTree, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMaterialSetter, "nadena.dev.modular_avatar.core.ModularAvatarMaterialSetter, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMaterialSwap, "nadena.dev.modular_avatar.core.ModularAvatarMaterialSwap, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.VertexFilterByAxisComponent, "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByAxisComponent, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.VertexFilterByBoneComponent, "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByBoneComponent, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.VertexFilterByMaskComponent, "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByMaskComponent, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.VertexFilterByShapeComponent, "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByShapeComponent, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.VertexFilterByUVTileComponent, "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByUVTileComponent, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMeshCutter, "nadena.dev.modular_avatar.core.ModularAvatarMeshCutter, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarScaleAdjuster, "nadena.dev.modular_avatar.core.ModularAvatarScaleAdjuster, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMoveTo, "nadena.dev.modular_avatar.core.ModularAvatarMoveTo, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarVRChatSettings, "nadena.dev.modular_avatar.core.ModularAvatarVRChatSettings, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarOutfitRoot, "nadena.dev.modular_avatar.core.ModularAvatarOutfitRoot, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarPBBlocker, "nadena.dev.modular_avatar.core.ModularAvatarPBBlocker, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarRemoveVertexColor, "nadena.dev.modular_avatar.core.ModularAvatarRemoveVertexColor, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarFloorAdjuster, "nadena.dev.modular_avatar.core.ModularAvatarFloorAdjuster, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarWorldFixedObject, "nadena.dev.modular_avatar.core.ModularAvatarWorldFixedObject, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarWorldScaleObject, "nadena.dev.modular_avatar.core.ModularAvatarWorldScaleObject, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarNativeFT, "nadena.dev.modular_avatar.core.ModularAvatarNativeFT, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMeshSettings, "nadena.dev.modular_avatar.core.ModularAvatarMeshSettings, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarObjectToggle, "nadena.dev.modular_avatar.core.ModularAvatarObjectToggle, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarBoneProxy, "nadena.dev.modular_avatar.core.ModularAvatarBoneProxy, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMergeArmature, "nadena.dev.modular_avatar.core.ModularAvatarMergeArmature, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarBlendshapeSync, "nadena.dev.modular_avatar.core.ModularAvatarBlendshapeSync, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarShapeChanger, "nadena.dev.modular_avatar.core.ModularAvatarShapeChanger, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarMenuInstallTarget, "nadena.dev.modular_avatar.core.ModularAvatarMenuInstallTarget, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarSyncParameterSequence, "nadena.dev.modular_avatar.core.ModularAvatarSyncParameterSequence, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarConvertConstraints, "nadena.dev.modular_avatar.core.ModularAvatarConvertConstraints, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarGlobalCollider, "nadena.dev.modular_avatar.core.ModularAvatarGlobalCollider, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.ModularAvatarRenameVRChatCollisionTags, "nadena.dev.modular_avatar.core.ModularAvatarRenameVRChatCollisionTags, nadena.dev.modular-avatar.core", ModularAvatarIcon);
            Register(IconId.GestureManager, "BlackStartX.GestureManager.GestureManager, vrchat.blackstartx.gesture-manager");
            Register(IconId.LACTextureCompressor, "dev.limitex.avatar.compressor.TextureCompressor, dev.limitex.avatar-compressor");
            Register(IconId.VRCFury, "VF.Model.VRCFury, VRCFury");
            if (Components.ContainsKey(IconId.VRCFury))
            {
                // Gizmos and SPS behaviours do not share the main component's base class.
                foreach (var assembly in new[] { "VRCFury", "com.vrcfury.udon", "com.vrcfury.udonbehaviours" })
                    foreach (var type in TypeCache.GetTypesDerivedFrom<MonoBehaviour>(assembly))
                        if (!type.IsAbstract && !type.ContainsGenericParameters)
                            Matches[type] = IconId.VRCFury;
            }
            foreach (var id in AvatarOptimizerArtwork.Labels.Keys)
                Register(id, $"Anatawa12.AvatarOptimizer.{id}, com.anatawa12.avatar-optimizer.runtime");
        }

        private static void Register(IconId id, string qualifiedName, string sourceGuid = null)
        {
            var type = Type.GetType(qualifiedName, false);
            if (type == null) return;
            Matches.Add(type, id);
            Components.Add(id, type);
            if (sourceGuid != null) SourceIcons.Add(id, sourceGuid);
        }

        /// <summary>Publish original script icon requirements separately from the artwork catalog.</summary>
        public static void RegisterComponentRules(Action<Type, string, long, string> add)
        {
            foreach (var entry in Matches)
            {
                var id = entry.Value;
                SourceIcons.TryGetValue(id, out var guid);
                add(entry.Key, guid, guid == null ? 0L : 2800000L, CatalogId(id));
            }
        }

        private static void InvalidateArtwork()
        {
            Cache.Clear();
            AvatarOptimizerArtwork.Clear();
            IconPixels.Clear();
        }

        public static class VRChat
        {
            public static Texture2D VRCAvatarDescriptor => Get(IconId.VRCAvatarDescriptor);
            public static Texture2D VRCSceneDescriptor => Get(IconId.VRCSceneDescriptor);
            public static Texture2D PipelineManager => Get(IconId.PipelineManager);
            public static Texture2D UdonBehaviour => Get(IconId.UdonBehaviour);
            public static Texture2D UdonSharpBehaviour => Get(IconId.UdonSharpBehaviour);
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
            public static Texture2D VertexFilterByAxisComponent => Get(IconId.VertexFilterByAxisComponent);
            public static Texture2D VertexFilterByBoneComponent => Get(IconId.VertexFilterByBoneComponent);
            public static Texture2D VertexFilterByMaskComponent => Get(IconId.VertexFilterByMaskComponent);
            public static Texture2D VertexFilterByShapeComponent => Get(IconId.VertexFilterByShapeComponent);
            public static Texture2D VertexFilterByUVTileComponent => Get(IconId.VertexFilterByUVTileComponent);
            public static Texture2D ModularAvatarMeshCutter => Get(IconId.ModularAvatarMeshCutter);
            public static Texture2D ModularAvatarScaleAdjuster => Get(IconId.ModularAvatarScaleAdjuster);
            public static Texture2D ModularAvatarMoveTo => Get(IconId.ModularAvatarMoveTo);
            public static Texture2D ModularAvatarVRChatSettings => Get(IconId.ModularAvatarVRChatSettings);
            public static Texture2D ModularAvatarOutfitRoot => Get(IconId.ModularAvatarOutfitRoot);
            public static Texture2D ModularAvatarPBBlocker => Get(IconId.ModularAvatarPBBlocker);
            public static Texture2D ModularAvatarRemoveVertexColor => Get(IconId.ModularAvatarRemoveVertexColor);
            public static Texture2D ModularAvatarFloorAdjuster => Get(IconId.ModularAvatarFloorAdjuster);
            public static Texture2D ModularAvatarWorldFixedObject => Get(IconId.ModularAvatarWorldFixedObject);
            public static Texture2D ModularAvatarWorldScaleObject => Get(IconId.ModularAvatarWorldScaleObject);
            public static Texture2D ModularAvatarNativeFT => Get(IconId.ModularAvatarNativeFT);
            public static Texture2D ModularAvatarMeshSettings => Get(IconId.ModularAvatarMeshSettings);
            public static Texture2D ModularAvatarObjectToggle => Get(IconId.ModularAvatarObjectToggle);
            public static Texture2D ModularAvatarBoneProxy => Get(IconId.ModularAvatarBoneProxy);
            public static Texture2D ModularAvatarMergeArmature => Get(IconId.ModularAvatarMergeArmature);
            public static Texture2D ModularAvatarBlendshapeSync => Get(IconId.ModularAvatarBlendshapeSync);
            public static Texture2D ModularAvatarShapeChanger => Get(IconId.ModularAvatarShapeChanger);
            public static Texture2D ModularAvatarMenuInstallTarget => Get(IconId.ModularAvatarMenuInstallTarget);
            public static Texture2D ModularAvatarSyncParameterSequence => Get(IconId.ModularAvatarSyncParameterSequence);
            public static Texture2D ModularAvatarConvertConstraints => Get(IconId.ModularAvatarConvertConstraints);
            public static Texture2D ModularAvatarGlobalCollider => Get(IconId.ModularAvatarGlobalCollider);
            public static Texture2D ModularAvatarRenameVRChatCollisionTags => Get(IconId.ModularAvatarRenameVRChatCollisionTags);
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

        public static class Tools
        {
            public static Texture2D GestureManager => Get(IconId.GestureManager);
            public static Texture2D VRCFury => Get(IconId.VRCFury);
            public static Texture2D LACTextureCompressor => Get(IconId.LACTextureCompressor);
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
            var key = (id, light && !UsesFixedArtwork(id));
            // Cache a missing source, but rebuild a Unity texture that was destroyed.
            if (Cache.TryGetValue(key, out var icon) && (ReferenceEquals(icon, null) || icon != null))
                return icon;
            return Cache[key] = Load(id, type, light);
        }

        private static bool UsesFixedArtwork(IconId id) =>
            id == IconId.PipelineManager || id == IconId.GestureManager || id == IconId.VRCFury;

        private static Texture2D BundledIcon(IconId id)
        {
            string path;
            switch (id)
            {
                case IconId.VRCAvatarDescriptor: path = AssetDatabase.GUIDToAssetPath("c192d5342fd24148a2cc53986cc7532e"); break;
                case IconId.VRCSceneDescriptor: path = AssetDatabase.GUIDToAssetPath("c50aaab8ea1c48e29061b85c8c7c85ac"); break;
                case IconId.VRCFury: path = AssetDatabase.GUIDToAssetPath("639f11b5f194499887a997c47de4135f"); break;
                case IconId.GestureManager: path = AssetDatabase.GUIDToAssetPath("2ac47d3c97ec4040a4431d4933e19ab1"); break;
                case IconId.PipelineManager: path = AssetDatabase.GUIDToAssetPath("4737e377a0a64b0ba44e4023d5d49444"); break;
                case IconId.UdonBehaviour: path = AssetDatabase.GUIDToAssetPath("b143b9f466914550a2e995d8252bc7a4"); break;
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
            if (id == IconId.UdonSharpBehaviour)
            {
                var guid = light ? "f1463e0782594068930924a9e76e4fd1" : "29bf2b883d704d90bbc03beb69bae127";
                return AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid));
            }
            if (id == IconId.LACTextureCompressor)
            {
                var guid = light ? "1e603a94367f4d7ba77af42dc4270a04" : "0852d63656be41b480c579850543d894";
                return AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid));
            }
            if (UsesFixedArtwork(id)) return BundledIcon(id);
            if (type == null) return BundledPreview(id, light);
            switch (id)
            {
                case IconId.VRCAimConstraint: return ConstraintArtwork.Get("AimConstraint", light);
                case IconId.VRCLookAtConstraint: return ConstraintArtwork.Get("LookAtConstraint", light);
                case IconId.VRCParentConstraint: return ConstraintArtwork.Get("ParentConstraint", light);
                case IconId.VRCPositionConstraint: return ConstraintArtwork.Get("PositionConstraint", light);
                case IconId.VRCRotationConstraint: return ConstraintArtwork.Get("RotationConstraint", light);
                case IconId.VRCScaleConstraint: return ConstraintArtwork.Get("ScaleConstraint", light);
            }

            if (SourceIcons.TryGetValue(id, out var sourceGuid))
            {
                var path = AssetDatabase.GUIDToAssetPath(sourceGuid);
                var original = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                return original == null ? null : ModularAvatarArtwork.Get(id, original, light);
            }
            return BundledPreview(id, light);
        }

        private static Texture2D BundledPreview(IconId id, bool light)
        {
            var bundled = BundledIcon(id);
            // Bundled masks already use the dark editor gray (#C4C4C4).
            if (light && bundled != null &&
                (id == IconId.VRCAvatarDescriptor || id == IconId.VRCSceneDescriptor || id == IconId.VRCMirrorReflection ||
                 id == IconId.UdonBehaviour) &&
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

        internal const string FloorAdjusterGuid = "395af4d02cd44a8992884f81233ef312";
        internal const string NativeFTGuid = "26db3847b341482588c63caaf18d456f";
        internal const string VertexFilterGuid = "8660e7084ae64e3d9375e65137fe63ff";
        internal const string BlendShapeGuid = "bbaa26bef460422486d3fa9dd3f65746";
        internal const string PencilGuid = "0c364929f7ad4b3898418f587af7826f";

        internal static Color32[] LoadArtwork(string guid, Color32? tint = null)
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

        internal static void MirrorBone(Color32[] pixels, bool light)
        {
            for (int y = 0; y < Size; y++)
                System.Array.Reverse(pixels, y * Size, Size);
            Tint(pixels, light);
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

        internal static Texture2D Compose(string name, Color32[] mainPixels, Rect markRect, Color32[] badgePixels,
            float badgeSize = Size * (40f / 66f))
        {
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

        internal static void Clear()
        {
            foreach (Texture2D icon in Generated)
                if (icon != null) UnityEngine.Object.DestroyImmediate(icon);
            Generated.Clear();
        }
    }
}
