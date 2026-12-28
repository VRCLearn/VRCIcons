// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.VRCIcons
{
    public static partial class Icons
    {
        public static void RegisterPack(Action<string, string, string, string> add) =>
            add("com.vrclearn.vrcicons", "VRCIcons", "VRCLearn", "https://github.com/VRCLearn/VRCIcons");

        private static string CatalogId(IconId id)
        {
            string group = Category(id) switch
            {
                "Tools" => "Tools",
                "AAO" => "AvatarOptimizer",
                "Modular Avatar" => "ModularAvatar",
                _ => "VRChat"
            };
            return group + "." + id;
        }

        public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
        {
            foreach (IconId id in Enum.GetValues(typeof(IconId)))
            {
                string key = CatalogId(id);
                string category = Category(id);
                var categories = category == "Shared" ? new[] { "Shared", "Avatars", "Worlds" } : new[] { category };
                string alias = id == IconId.GestureManager ? "GM" : id == IconId.UdonSharpBehaviour ? "U#" : "";
                add(key, DisplayName(id), categories, "VRCLearn.VRCIcons.Icons." + key, alias,
                    ComponentType(id) == null, light => Preview(id, light));
            }
        }

        private static string Category(IconId id)
        {
            if (AvatarOptimizerArtwork.Labels.ContainsKey(id)) return "AAO";
            switch (id)
            {
                case IconId.VRCAvatarDescriptor: return "Avatars";
                case IconId.GestureManager:
                case IconId.VRCFury:
                case IconId.LACTextureCompressor: return "Tools";
                case IconId.PipelineManager: return "Shared";
                case IconId.UdonBehaviour:
                case IconId.UdonSharpBehaviour:
                case IconId.VRCSceneDescriptor:
                case IconId.VRCMirrorReflection: return "Worlds";
                case IconId.VRCPhysBone:
                case IconId.VRCPhysBoneCollider:
                case IconId.VRCContactReceiver:
                case IconId.VRCContactSender: return "Dynamics";
                case IconId.VertexFilterByAxisComponent:
                case IconId.VertexFilterByBoneComponent:
                case IconId.VertexFilterByMaskComponent:
                case IconId.VertexFilterByShapeComponent:
                case IconId.VertexFilterByUVTileComponent:
                    return "Modular Avatar";
                default: return id.ToString().StartsWith("ModularAvatar", StringComparison.Ordinal) ? "Modular Avatar" : "Constraints";
            }
        }

        private static string DisplayName(IconId id)
        {
            if (id == IconId.UdonSharpBehaviour) return "UdonSharp Behaviour";
            if (id == IconId.VRCFury) return "VRCFury";
            if (id == IconId.LACTextureCompressor) return "LAC Texture Compressor";
            if (AvatarOptimizerArtwork.Labels.TryGetValue(id, out var label)) return label;
            var type = Icons.ComponentType(id);
            var menu = type == null ? null : Attribute.GetCustomAttribute(type, typeof(AddComponentMenu)) as AddComponentMenu;
            string path = menu?.componentMenu;
            label = string.IsNullOrEmpty(path)
                ? ObjectNames.NicifyVariableName(id.ToString()).Replace("Modular Avatar ", "MA ")
                : path.Substring(path.LastIndexOf('/') + 1);
            return label;
        }
    }
}
