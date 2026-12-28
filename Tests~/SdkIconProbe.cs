// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
// Run only in a disposable SDK project with a real graphics device.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace HierarchyDecoratorCI
{
    public static class SdkIconProbe
    {
        private const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Public |
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.FlattenHierarchy;
        private const string Namespace = "VRCLearn.HierarchyDecorator.Editor";
        private static Type EditorType(string name) => Type.GetType(Namespace + "." + name + ", " + Namespace, true);

        private static readonly string[] Samples =
        {
            "VRC.SDK3.Avatars.Components.VRCAvatarDescriptor",
            "VRC.Core.PipelineManager",
            "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBone",
            "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBoneCollider",
            "VRC.SDK3.Dynamics.Contact.Components.VRCContactReceiver",
            "VRC.SDK3.Dynamics.Contact.Components.VRCContactSender",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCAimConstraint",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCLookAtConstraint",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCParentConstraint",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCPositionConstraint",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCRotationConstraint",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCScaleConstraint",
            "nadena.dev.modular_avatar.core.ModularAvatarMenuInstaller",
            "nadena.dev.modular_avatar.core.ModularAvatarMenuItem",
            "nadena.dev.modular_avatar.core.ModularAvatarMenuGroup",
            "nadena.dev.modular_avatar.core.ModularAvatarParameters",
            "nadena.dev.modular_avatar.core.ModularAvatarMergeAnimator",
            "nadena.dev.modular_avatar.core.ModularAvatarMergeBlendTree",
            "nadena.dev.modular_avatar.core.ModularAvatarMaterialSetter",
            "nadena.dev.modular_avatar.core.ModularAvatarMaterialSwap",
            "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByAxisComponent",
            "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByBoneComponent",
            "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByMaskComponent",
            "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByShapeComponent",
            "nadena.dev.modular_avatar.core.vertex_filters.VertexFilterByUVTileComponent",
            "nadena.dev.modular_avatar.core.ModularAvatarMeshCutter",
            "nadena.dev.modular_avatar.core.ModularAvatarScaleAdjuster",
            "nadena.dev.modular_avatar.core.ModularAvatarMoveTo",
            "nadena.dev.modular_avatar.core.ModularAvatarVRChatSettings",
            "nadena.dev.modular_avatar.core.ModularAvatarOutfitRoot",
            "nadena.dev.modular_avatar.core.ModularAvatarPBBlocker",
            "nadena.dev.modular_avatar.core.ModularAvatarRemoveVertexColor",
            "nadena.dev.modular_avatar.core.ModularAvatarFloorAdjuster",
            "nadena.dev.modular_avatar.core.ModularAvatarWorldFixedObject",
            "nadena.dev.modular_avatar.core.ModularAvatarWorldScaleObject",
            "nadena.dev.modular_avatar.core.ModularAvatarNativeFT",
            "nadena.dev.modular_avatar.core.ModularAvatarMeshSettings",
            "nadena.dev.modular_avatar.core.ModularAvatarObjectToggle",
            "nadena.dev.modular_avatar.core.ModularAvatarBoneProxy",
            "nadena.dev.modular_avatar.core.ModularAvatarMergeArmature",
            "nadena.dev.modular_avatar.core.ModularAvatarBlendshapeSync",
            "nadena.dev.modular_avatar.core.ModularAvatarShapeChanger",
            "nadena.dev.modular_avatar.core.ModularAvatarMenuInstallTarget",
            "nadena.dev.modular_avatar.core.ModularAvatarSyncParameterSequence",
            "nadena.dev.modular_avatar.core.ModularAvatarConvertConstraints",
            "nadena.dev.modular_avatar.core.ModularAvatarGlobalCollider",
            "nadena.dev.modular_avatar.core.ModularAvatarRenameVRChatCollisionTags"
        };

        private static void VerifyPreviewThemes()
        {
            var icons = typeof(VRCLearn.VRCIcons.Icons);
            var assembly = icons.Assembly;
            var id = assembly.GetType("VRCLearn.VRCIcons.IconId", true);
            var preview = icons.GetMethod("Preview", Flags);
            var read = assembly.GetType("VRCLearn.VRCIcons.IconPixels", true).GetMethod("ReadPixels", Flags);
            var getBadge = assembly.GetType("VRCLearn.VRCIcons.ModularAvatarArtwork", true).GetMethod("GetBadge", Flags);
            var native = typeof(EditorGUIUtility).GetMethod("LoadIconForSkin", Flags);
            Color accent = new Color32(43, 170, 193, 255);
            Color32 pin = QualitySettings.activeColorSpace == ColorSpace.Linear ? accent.linear : accent;
            foreach (bool light in new[] { false, true })
            {
                int skin = light ? 0 : 1;
                foreach (string badge in new[] { "AnimatorController", "Material", "Mesh", "GameObject" })
                {
                    string name = badge + " Icon";
                    var expected = native.Invoke(null, new object[] { name, skin }) as Texture2D;
                    var actual = getBadge.Invoke(null, new object[] { badge, light }) as Texture2D;
                    if (actual == null || actual != expected)
                        throw new InvalidOperationException("Incorrect MA badge for skin " + skin + ": " + badge);
                }
                foreach (string name in new[] { "MergeAnimator", "MaterialSetter", "MaterialSwap", "MeshCutter", "MeshSettings",
                    "ObjectToggle", "RenameVRChatCollisionTags", "ScaleAdjuster", "MoveTo", "VRChatSettings",
                    "OutfitRoot", "PBBlocker", "RemoveVertexColor",
                    "FloorAdjuster", "WorldFixedObject", "WorldScaleObject", "NativeFT" })
                {
                    var key = Enum.Parse(id, "ModularAvatar" + name);
                    var icon = preview.Invoke(null, new object[] { key, light }) as Texture2D;
                    if (icon == null || !icon.name.StartsWith("MA_", StringComparison.Ordinal))
                        throw new InvalidOperationException("Missing MA preview for " + key);
                }
                foreach (string name in new[] { "Aim", "LookAt", "Parent", "Position", "Rotation", "Scale" })
                {
                    var key = Enum.Parse(id, "VRC" + name + "Constraint");
                    var source = native.Invoke(null, new object[] { name + "Constraint Icon", skin });
                    var icon = preview.Invoke(null, new object[] { key, light });
                    var original = (Color32[])read.Invoke(null, new[] { source });
                    var actual = (Color32[])read.Invoke(null, new[] { icon });
                    int pins = 0;
                    for (int i = 0; i < original.Length; i++)
                    {
                        var c = original[i];
                        if (actual[i].a != c.a) throw new InvalidOperationException("Incorrect alpha for " + key);
                        if (c.a == 0) continue;
                        if (c.r > c.g && c.b > c.g)
                        {
                            c = new Color32(pin.r, pin.g, pin.b, c.a);
                            pins++;
                        }
                        if (!actual[i].Equals(c))
                            throw new InvalidOperationException("Incorrect constraint pixel for skin " + skin + ": " + key);
                    }
                    if (pins == 0) throw new InvalidOperationException("No pin found for " + key);
                }
            }
        }

        public static void Run()
        {
            if (!Application.isBatchMode || !File.Exists("ProjectSettings/SdkIconProbe.enabled"))
                throw new InvalidOperationException("Use an explicitly marked, disposable batch project.");
            var log = new List<string>();
            int exit = 1;
            try
            {
                if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                    throw new InvalidOperationException("SDK icon composition needs a graphics device.");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Type preferences = EditorType("HierarchyPreferences");
                object prefs = preferences.GetProperty("instance", Flags).GetValue(null);
                var options = preferences.GetField("options", Flags).GetValue(prefs);
                options.GetType().GetField("hideTransform",Flags).SetValue(options,true);
                var strip = EditorType("ComponentStrip");
                bool world = File.Exists("ProjectSettings/WorldIconProbe.enabled");
                IEnumerable<string> types = Samples;
                if (world)
                {
                    Type mirror = TypeCache.GetTypesDerivedFrom<MonoBehaviour>().Single(t =>
                        !t.IsAbstract && t.BaseType?.FullName == "VRC.SDKBase.VRC_MirrorReflection");
                    types = new[] { "VRC.SDK3.Components.VRCSceneDescriptor", mirror.FullName, "VRC.Core.PipelineManager" };
                    foreach (var name in new[] { "VRC.Udon.UdonBehaviour, VRC.Udon", "UdonSharp.UdonSharpBehaviour, UdonSharp.Runtime" })
                    {
                        var type = Type.GetType(name, true);
                        var icon = VRCLearn.VRCIcons.Icons.Get(type);
                        var resolved = EditorType("ComponentIconProviders").GetMethod("Get", Flags)
                            .Invoke(null, new object[] { type });
                        if (icon == null || !ReferenceEquals(icon, resolved))
                            throw new InvalidOperationException("Udon lookup mismatch: " + name);
                        log.Add("PASS " + name);
                    }
                }
                if (!world && Type.GetType("Anatawa12.AvatarOptimizer.TraceAndOptimize, com.anatawa12.avatar-optimizer.runtime") != null)
                {
                    var properties = typeof(VRCLearn.VRCIcons.Icons.AvatarOptimizer).GetProperties(Flags);
                    if (properties.Length != 17) throw new InvalidOperationException("Unexpected AAO catalog size.");
                    foreach (var property in properties)
                    {
                        var type = Type.GetType("Anatawa12.AvatarOptimizer." + property.Name +
                            ", com.anatawa12.avatar-optimizer.runtime", true);
                        var icon = property.GetValue(null) as Texture2D;
                        var provider = EditorType("ComponentIconProviders").GetMethod("Get", Flags)
                            .Invoke(null, new object[] { type });
                        if (icon == null || !ReferenceEquals(icon, provider) ||
                            !ReferenceEquals(icon, VRCLearn.VRCIcons.Icons.Get(type)))
                            throw new InvalidOperationException("Lookup mismatch for " + property.Name);
                        log.Add("PASS AAO " + property.Name);
                    }
                }
                if (!world)
                {
                    if (Type.GetType("VF.Model.VRCFury, VRCFury") != null)
                    {
                        var icon = VRCLearn.VRCIcons.Icons.Tools.VRCFury;
                        if (icon == null) throw new InvalidOperationException("Missing VRCFury icon");
                        foreach (var type in TypeCache.GetTypesDerivedFrom<MonoBehaviour>())
                        {
                            if (type.IsAbstract || type.ContainsGenericParameters) continue;
                            var assembly = type.Assembly.GetName().Name;
                            if (assembly != "VRCFury" && !assembly.StartsWith("com.vrcfury.", StringComparison.Ordinal))
                                continue;
                            if (!ReferenceEquals(icon, VRCLearn.VRCIcons.Icons.Get(type)))
                                throw new InvalidOperationException("VRCFury lookup mismatch: " + type);
                            log.Add("PASS VRCFury " + type);
                        }
                    }
                    VerifyPreviewThemes();
                    log.Add("PASS MA and VRC constraint preview themes");
                }
                foreach (string name in types)
                {
                    Type type = AppDomain.CurrentDomain.GetAssemblies()
                        .Select(a => a.GetType(name, false)).FirstOrDefault(t => t != null);
                    if (type == null || type.IsAbstract)
                        throw new InvalidOperationException("Required SDK component missing " + name);
                    var host = new GameObject(type.Name);
                    host.SetActive(false);
                    try
                    {
                        var component = host.AddComponent(type);
                        var image = strip.GetMethod("Icon", Flags).Invoke(null, new object[] { component }) as Texture;
                        var count = (int)strip.GetMethod("Collect", Flags).Invoke(null, new[] { host, options });
                        var expected = VRCLearn.VRCIcons.Icons.Get(type);
                        var api = name.StartsWith("nadena.", StringComparison.Ordinal)
                            ? typeof(VRCLearn.VRCIcons.Icons.ModularAvatar) : typeof(VRCLearn.VRCIcons.Icons.VRChat);
                        var property = api.GetProperty(type.Name, Flags);
                        bool found = VRCLearn.VRCIcons.Icons.TryGet(component, out var matched);
                        var browser = EditorType("ComponentIconProviders").GetMethod("Get", Flags)
                            .Invoke(null, new object[] { type });
                        if (property == null || !ReferenceEquals(property.GetValue(null), expected) ||
                            found != (expected != null) || !ReferenceEquals(matched, expected) ||
                            !ReferenceEquals(expected, browser) || count < 1 || image == null ||
                            image.width == 0 || image.height == 0)
                            throw new InvalidOperationException("Lookup mismatch for " + name);
                        if (!found || !ReferenceEquals(image, expected))
                            throw new InvalidOperationException("Missing or incorrect HD icon for " + name);
                        if (api == typeof(VRCLearn.VRCIcons.Icons.ModularAvatar))
                        {
                            var source = MonoScript.FromMonoBehaviour((MonoBehaviour)component);
                            if (expected == EditorGUIUtility.GetIconForObject(source) ||
                                !expected.name.StartsWith("MA_", StringComparison.Ordinal))
                                throw new InvalidOperationException("Missing function badge for " + name);
                            string badge = type.Name switch
                            {
                                "ModularAvatarMenuInstallTarget" => "VRCExpressionsMenu",
                                "ModularAvatarSyncParameterSequence" => "VRCExpressionParameters",
                                "ModularAvatarMergeBlendTree" => "BlendTree",
                                "VertexFilterByAxisComponent" => "VertexFilter",
                                "VertexFilterByBoneComponent" => "VertexFilter",
                                "VertexFilterByMaskComponent" => "VertexFilter",
                                "VertexFilterByShapeComponent" => "VertexFilter",
                                "VertexFilterByUVTileComponent" => "VertexFilter",
                                "ModularAvatarScaleAdjuster" => "ScaleTool",
                                "ModularAvatarMoveTo" => "MoveTool",
                                "ModularAvatarVRChatSettings" => "Settings",
                                "ModularAvatarOutfitRoot" => "Cloth",
                                "ModularAvatarPBBlocker" => "PBBlocker",
                                "ModularAvatarRemoveVertexColor" => "RemoveVertexColor",
                                "ModularAvatarFloorAdjuster" => "FloorAdjuster",
                                "ModularAvatarWorldFixedObject" => "VRCSceneDescriptor",
                                "ModularAvatarWorldScaleObject" => "VRCSceneDescriptor",
                                "ModularAvatarNativeFT" => "NativeFT",
                                "ModularAvatarMeshCutter" => "MeshCutter",
                                "ModularAvatarBoneProxy" => "BoneProxy",
                                "ModularAvatarMergeArmature" => "MergeArmature",
                                "ModularAvatarBlendshapeSync" or "ModularAvatarShapeChanger" => "BlendShape",
                                "ModularAvatarConvertConstraints" => "ConstraintPin",
                                "ModularAvatarGlobalCollider" => "GlobalCollider",
                                "ModularAvatarRenameVRChatCollisionTags" => "Pencil",
                                _ => null
                            };
                            if (badge != null && expected.name != "MA_" + badge)
                                throw new InvalidOperationException("Unexpected badge for " + name);
                        }
                        log.Add("PASS " + type.Name + " " + image.name);
                    }
                    finally
                    {
                        Object.DestroyImmediate(host);
                    }
                }
                if (scene.rootCount != 0)
                    throw new InvalidOperationException("Unexpected objects in SDK fixture.");
                exit = 0;
            }
            catch (Exception error)
            {
                log.Add(error.ToString());
                Debug.LogException(error);
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/sdk-icons.txt", log);
            EditorApplication.Exit(exit);
        }
    }
}
