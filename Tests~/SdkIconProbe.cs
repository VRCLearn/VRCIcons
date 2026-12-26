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
            "nadena.dev.modular_avatar.core.ModularAvatarMeshSettings",
            "nadena.dev.modular_avatar.core.ModularAvatarObjectToggle",
            "nadena.dev.modular_avatar.core.ModularAvatarBoneProxy",
            "nadena.dev.modular_avatar.core.ModularAvatarMergeArmature",
            "nadena.dev.modular_avatar.core.ModularAvatarBlendshapeSync",
            "nadena.dev.modular_avatar.core.ModularAvatarShapeChanger"
        };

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
                        if (type.Name == "ModularAvatarBoneProxy" || type.Name == "ModularAvatarMergeArmature" ||
                            type.Name == "ModularAvatarBlendshapeSync" || type.Name == "ModularAvatarShapeChanger")
                        {
                            var source = MonoScript.FromMonoBehaviour((MonoBehaviour)component);
                            if (expected == EditorGUIUtility.GetIconForObject(source) ||
                                expected.name != "MA_" + type.Name.Substring("ModularAvatar".Length))
                                throw new InvalidOperationException("Missing function badge for " + name);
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
