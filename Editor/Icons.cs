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

        public static Texture2D Get(Component component) => component != null ? Get(component.GetType()) : null;

        public static Texture2D Get(Type type)
        {
            if (type == null) return null;
            if (!Matches.TryGetValue(type, out var id))
                Matches[type] = id = Resolve(type);
            return id == default ? null : Get(id);
        }

        public static Texture2D Get(IconId id)
        {
            if (Cache.TryGetValue(id, out var icon) && icon != null) return icon;
            icon = Load(id);
            if (icon != null) Cache[id] = icon;
            return icon;
        }

        public static bool TryGet(Component component, out Texture2D icon) => (icon = Get(component)) != null;
        public static bool TryGet(Type type, out Texture2D icon) => (icon = Get(type)) != null;
        public static bool TryGet(IconId id, out Texture2D icon) => (icon = Get(id)) != null;

        private static IconId Resolve(Type type)
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                switch (current.FullName + ", " + current.Assembly.GetName().Name)
                {
                    case "VRC.SDKBase.VRC_AvatarDescriptor, VRCSDKBase":
                        return IconId.AvatarDescriptor;
                    case "VRC.SDKBase.VRC_MirrorReflection, VRCSDKBase":
                        return IconId.MirrorReflection;
                    case "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBone, VRC.SDK3.Dynamics.PhysBone":
                        return IconId.PhysBone;
                    case "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBoneCollider, VRC.SDK3.Dynamics.PhysBone":
                        return IconId.PhysBoneCollider;
                    case "VRC.SDK3.Dynamics.Contact.Components.VRCContactReceiver, VRC.SDK3.Dynamics.Contact":
                        return IconId.ContactReceiver;
                    case "VRC.SDK3.Dynamics.Contact.Components.VRCContactSender, VRC.SDK3.Dynamics.Contact":
                        return IconId.ContactSender;
                    case "VRC.SDK3.Dynamics.Constraint.Components.VRCAimConstraint, VRC.SDK3.Dynamics.Constraint":
                        return IconId.AimConstraint;
                    case "VRC.SDK3.Dynamics.Constraint.Components.VRCLookAtConstraint, VRC.SDK3.Dynamics.Constraint":
                        return IconId.LookAtConstraint;
                    case "VRC.SDK3.Dynamics.Constraint.Components.VRCParentConstraint, VRC.SDK3.Dynamics.Constraint":
                        return IconId.ParentConstraint;
                    case "VRC.SDK3.Dynamics.Constraint.Components.VRCPositionConstraint, VRC.SDK3.Dynamics.Constraint":
                        return IconId.PositionConstraint;
                    case "VRC.SDK3.Dynamics.Constraint.Components.VRCRotationConstraint, VRC.SDK3.Dynamics.Constraint":
                        return IconId.RotationConstraint;
                    case "VRC.SDK3.Dynamics.Constraint.Components.VRCScaleConstraint, VRC.SDK3.Dynamics.Constraint":
                        return IconId.ScaleConstraint;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMenuInstaller, nadena.dev.modular-avatar.core":
                        return IconId.MAMenuInstaller;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMenuItem, nadena.dev.modular-avatar.core":
                        return IconId.MAMenuItem;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMenuGroup, nadena.dev.modular-avatar.core":
                        return IconId.MAMenuGroup;
                    case "nadena.dev.modular_avatar.core.ModularAvatarParameters, nadena.dev.modular-avatar.core":
                        return IconId.MAParameters;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMergeAnimator, nadena.dev.modular-avatar.core":
                        return IconId.MAMergeAnimator;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMergeBlendTree, nadena.dev.modular-avatar.core":
                        return IconId.MAMergeBlendTree;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMaterialSetter, nadena.dev.modular-avatar.core":
                        return IconId.MAMaterialSetter;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMaterialSwap, nadena.dev.modular-avatar.core":
                        return IconId.MAMaterialSwap;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMeshSettings, nadena.dev.modular-avatar.core":
                        return IconId.MAMeshSettings;
                    case "nadena.dev.modular_avatar.core.ModularAvatarObjectToggle, nadena.dev.modular-avatar.core":
                        return IconId.MAObjectToggle;
                    case "nadena.dev.modular_avatar.core.ModularAvatarBoneProxy, nadena.dev.modular-avatar.core":
                        return IconId.MABoneProxy;
                    case "nadena.dev.modular_avatar.core.ModularAvatarMergeArmature, nadena.dev.modular-avatar.core":
                        return IconId.MAMergeArmature;
                    case "nadena.dev.modular_avatar.core.ModularAvatarBlendshapeSync, nadena.dev.modular-avatar.core":
                        return IconId.MABlendshapeSync;
                    case "nadena.dev.modular_avatar.core.ModularAvatarShapeChanger, nadena.dev.modular-avatar.core":
                        return IconId.MAShapeChanger;
                }
            }
            return default;
        }

        internal static string SourcePath(IconId id)
        {
            switch (id)
            {
                case IconId.AvatarDescriptor: return AssetDatabase.GUIDToAssetPath("c192d5342fd24148a2cc53986cc7532e");
                case IconId.MirrorReflection: return AssetDatabase.GUIDToAssetPath("4a2b4e16df2e4cfd93e5772865c6e610");
                case IconId.PhysBone: return AssetDatabase.GUIDToAssetPath("50d1897da169479dbe6fb24f9b62518c");
                case IconId.PhysBoneCollider: return AssetDatabase.GUIDToAssetPath("e7e07e06f34c4f2e96fa17cd3b47a9c8");
                case IconId.ContactReceiver: return AssetDatabase.GUIDToAssetPath("c197db74d15f42cdaaf5c9386ccdb867");
                case IconId.ContactSender: return AssetDatabase.GUIDToAssetPath("492c2d68f2e84548a2b12f135f896e31");
                default: return string.Empty;
            }
        }

        private static Texture2D Load(IconId id)
        {
            string path = SourcePath(id);
            if (!string.IsNullOrEmpty(path)) return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            switch (id)
            {
                case IconId.AimConstraint: return ConstraintArtwork.Get("AimConstraint Icon");
                case IconId.LookAtConstraint: return ConstraintArtwork.Get("LookAtConstraint Icon");
                case IconId.ParentConstraint: return ConstraintArtwork.Get("ParentConstraint Icon");
                case IconId.PositionConstraint: return ConstraintArtwork.Get("PositionConstraint Icon");
                case IconId.RotationConstraint: return ConstraintArtwork.Get("RotationConstraint Icon");
                case IconId.ScaleConstraint: return ConstraintArtwork.Get("ScaleConstraint Icon");
                default: return ModularAvatarArtwork.Get(id);
            }
        }
    }
}
