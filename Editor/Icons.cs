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
        private static readonly Dictionary<IconId, Texture2D> Cache = new Dictionary<IconId, Texture2D>();
        private static readonly Dictionary<Type, IconId> Matches = new Dictionary<Type, IconId>();
        private static readonly Dictionary<IconId, Type> Components = new Dictionary<IconId, Type>();
        private static Dictionary<Type, MonoScript> scripts;

        static Icons()
        {
            Register(IconId.VRCAvatarDescriptor, "VRC.SDK3.Avatars.Components.VRCAvatarDescriptor, VRCSDK3A");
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

        internal static Texture2D Get(IconId id)
        {
            if (!Components.TryGetValue(id, out var type)) return null;
            // Cache a missing source, but rebuild a Unity texture that was destroyed.
            if (Cache.TryGetValue(id, out var icon) && (ReferenceEquals(icon, null) || icon != null))
                return icon;
            return Cache[id] = Load(id, type);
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

        private static Texture2D Load(IconId id, Type type)
        {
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
            if (original == null) return BundledIcon(id);
            return ModularAvatarArtwork.Get(id, original);
        }
    }
}
