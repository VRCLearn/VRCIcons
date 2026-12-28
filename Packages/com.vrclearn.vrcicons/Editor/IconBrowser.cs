// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine;

namespace VRCLearn.VRCIcons
{
    internal sealed class IconBrowser : EditorWindow
    {
        private static readonly IconId[] Entries = (IconId[])Enum.GetValues(typeof(IconId));
        private static readonly string[] Groups = { "All", "Avatars", "Worlds", "Dynamics", "Constraints", "Modular Avatar", "Shared", "AAO", "Tools" };
        private static readonly string[] Sizes = { "16", "32", "64" };
        private readonly Dictionary<IconId, string> labels = new Dictionary<IconId, string>();
        private Vector2 scroll;
        private string query = "";
        private int group;
        private int size = 1;
        private bool light;
        private GUIStyle titleStyle;
        private GUIStyle caption;

        [MenuItem("Tools/VRCLearn/VRCIcons")]
        private static void Open()
        {
            var window = GetWindow<IconBrowser>("VRCIcons");
            window.minSize = new Vector2(425, 240);
        }

        private static int Category(IconId id)
        {
            if (AvatarOptimizerArtwork.Labels.ContainsKey(id)) return 7;
            switch (id)
            {
                case IconId.VRCAvatarDescriptor: return 1;
                case IconId.GestureManager:
                case IconId.VRCFury:
                case IconId.LACTextureCompressor: return 8;
                case IconId.PipelineManager: return 6;
                case IconId.UdonBehaviour:
                case IconId.UdonSharpBehaviour:
                case IconId.VRCSceneDescriptor:
                case IconId.VRCMirrorReflection: return 2;
                case IconId.VRCPhysBone:
                case IconId.VRCPhysBoneCollider:
                case IconId.VRCContactReceiver:
                case IconId.VRCContactSender: return 3;
                default: return id.ToString().StartsWith("ModularAvatar", StringComparison.Ordinal) ? 5 : 4;
            }
        }

        private string DisplayName(IconId id)
        {
            if (id == IconId.UdonSharpBehaviour) return "UdonSharp Behaviour";
            if (id == IconId.VRCFury) return "VRCFury";
            if (id == IconId.LACTextureCompressor) return "LAC Texture Compressor";
            if (labels.TryGetValue(id, out var label)) return label;
            if (AvatarOptimizerArtwork.Labels.TryGetValue(id, out label)) return label;
            var type = Icons.ComponentType(id);
            var menu = type == null ? null : Attribute.GetCustomAttribute(type, typeof(AddComponentMenu)) as AddComponentMenu;
            string path = menu?.componentMenu;
            label = string.IsNullOrEmpty(path)
                ? ObjectNames.NicifyVariableName(id.ToString()).Replace("Modular Avatar ", "MA ")
                : path.Substring(path.LastIndexOf('/') + 1);
            return labels[id] = label;
        }

        private void OnGUI()
        {
            titleStyle ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 15 };
            caption ??= new GUIStyle(EditorStyles.miniLabel) { normal = { textColor = Color.gray } };
            GUILayout.Space(8);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(6);
                GUILayout.Label("VRCIcons", titleStyle, GUILayout.Height(22));
                GUILayout.FlexibleSpace();
                size = GUILayout.Toolbar(size, Sizes, GUILayout.Width(104));
                light = GUILayout.Toggle(light, "Light", EditorStyles.miniButton, GUILayout.Width(48));
                GUILayout.Space(6);
            }
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                EditorGUI.BeginChangeCheck();
                query = EditorGUILayout.TextField(query, EditorStyles.toolbarSearchField);
                group = EditorGUILayout.Popup(group, Groups, EditorStyles.toolbarPopup, GUILayout.Width(126));
                if (EditorGUI.EndChangeCheck()) scroll = Vector2.zero;
            }
            int pixels = 16 << size;
            int count = 0;
            string filter = query.Trim().Replace(" ", "");
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (IconId id in Entries)
            {
                int category = Category(id);
                string key = id.ToString();
                bool shared = category == 6;
                if (group != 0 && group != category && !(shared && (group == 1 || group == 2))) continue;
                string label = DisplayName(id);
                string provider = category == 8 ? "Tools" : category == 7 ? "AvatarOptimizer" : category == 5 ? "ModularAvatar" : "VRChat";
                string categoryName = shared ? "Avatars & Worlds" : Groups[category];
                string alias = id == IconId.GestureManager ? "GM" : id == IconId.UdonSharpBehaviour ? "U#" : "";
                if ((alias + " " + key + " " + label + " " + categoryName + " " + provider).Replace(" ", "")
                    .IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                float height = Mathf.Max(64, pixels + 12);
                Rect row = EditorGUILayout.GetControlRect(false, height);
                count++;
                if (row.yMax < scroll.y || row.y > scroll.y + position.height) continue;
                var box = new Rect(row.x + 5, row.y + 4, height - 8, height - 8);
                EditorGUI.DrawRect(box, light ? new Color(.88f, .88f, .88f) : new Color(.14f, .14f, .14f));
                var icon = Icons.Preview(id, light);
                if (icon != null && Event.current.type == EventType.Repaint)
                    GUI.DrawTexture(new Rect(box.center.x - pixels / 2f, box.center.y - pixels / 2f, pixels, pixels),
                        icon, ScaleMode.ScaleToFit);
                float x = box.xMax + 9;
                float y = row.center.y;
                float width = row.xMax - x - 68;
                EditorGUI.LabelField(new Rect(x, y - 26, width, 18), new GUIContent(label, label), EditorStyles.boldLabel);
                EditorGUI.LabelField(new Rect(x, y - 7, width, 16), new GUIContent(key, key), EditorStyles.miniLabel);
                string status = categoryName;
                if (Icons.ComponentType(id) == null)
                    status = icon != null ? "Preview only (component unavailable)" :
                        (category == 8 ? label : category == 5 ? "Modular Avatar" : category == 1 ? "Avatars SDK" :
                        category == 2 ? "Worlds SDK" : "VRChat SDK") + " not installed or type unavailable";
                else if (icon == null)
                    status = "No native icon available";
                EditorGUI.LabelField(new Rect(x, y + 10, width, 16), new GUIContent(status, status), caption);
                string code = "VRCLearn.VRCIcons.Icons." + provider + "." + key;
                if (GUI.Button(new Rect(row.xMax - 58, y - 10, 54, 20), new GUIContent("Copy", code), EditorStyles.miniButton))
                {
                    EditorGUIUtility.systemCopyBuffer = code;
                    ShowNotification(new GUIContent("Copied " + key), 1);
                }
                EditorGUI.DrawRect(new Rect(row.x, row.yMax - 1, row.width, 1), new Color(.5f, .5f, .5f, .17f));
            }
            if (count == 0) EditorGUILayout.HelpBox("No matching icons. Try another name or category.", MessageType.Info);
            EditorGUILayout.EndScrollView();
        }
    }
}
