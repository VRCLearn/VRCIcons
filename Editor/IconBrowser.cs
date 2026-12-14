using System;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.VRCIcons
{
    internal sealed class IconBrowser : EditorWindow
    {
        private static readonly IconId[] Entries = (IconId[])Enum.GetValues(typeof(IconId));
        private static readonly string[] Groups = { "All", "Avatars", "Worlds", "Dynamics", "Constraints", "Modular Avatar" };
        private static readonly string[] Sizes = { "16", "32", "64" };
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
            window.minSize = new Vector2(360, 240);
        }

        private static int Category(IconId id)
        {
            switch (id)
            {
                case IconId.AvatarDescriptor: return 1;
                case IconId.MirrorReflection: return 2;
                case IconId.PhysBone:
                case IconId.PhysBoneCollider:
                case IconId.ContactReceiver:
                case IconId.ContactSender: return 3;
                default: return id.ToString().StartsWith("MA", StringComparison.Ordinal) ? 5 : 4;
            }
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
                if (group != 0 && group != category) continue;
                if ((key + " " + Groups[category].Replace(" ", "")).IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                float height = Mathf.Max(52, pixels + 12);
                Rect row = EditorGUILayout.GetControlRect(false, height);
                count++;
                if (row.yMax < scroll.y || row.y > scroll.y + position.height) continue;
                var box = new Rect(row.x + 5, row.y + 4, height - 8, height - 8);
                EditorGUI.DrawRect(box, light ? new Color(.88f, .88f, .88f) : new Color(.14f, .14f, .14f));
                if (Event.current.type == EventType.Repaint && Icons.TryGet(id, out var icon))
                    GUI.DrawTexture(new Rect(box.center.x - pixels / 2f, box.center.y - pixels / 2f, pixels, pixels),
                        icon, ScaleMode.ScaleToFit);
                float x = box.xMax + 9;
                float y = row.center.y;
                float width = row.xMax - x - 107;
                EditorGUI.LabelField(new Rect(x, y - 17, width, 18), new GUIContent(key, key), EditorStyles.boldLabel);
                string path = Icons.SourcePath(id);
                bool file = !string.IsNullOrEmpty(path);
                EditorGUI.LabelField(new Rect(x, y + 1, width, 16), Groups[category] + (file ? "  ·  PNG" : "  ·  Generated"), caption);
                string code = "VRCLearn.VRCIcons.Icons.Get(VRCLearn.VRCIcons.IconId." + key + ")";
                if (GUI.Button(new Rect(row.xMax - 103, y - 10, 54, 20), new GUIContent("Copy", code), EditorStyles.miniButton))
                {
                    EditorGUIUtility.systemCopyBuffer = code;
                    ShowNotification(new GUIContent("Copied " + key), 1);
                }
                using (new EditorGUI.DisabledScope(!file))
                    if (GUI.Button(new Rect(row.xMax - 46, y - 10, 40, 20),
                        new GUIContent("Ping", file ? path : "Generated in memory"), EditorStyles.miniButton))
                        EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(path));
                EditorGUI.DrawRect(new Rect(row.x, row.yMax - 1, row.width, 1), new Color(.5f, .5f, .5f, .17f));
            }
            if (count == 0) EditorGUILayout.HelpBox("No matching icons. Try another name or category.", MessageType.Info);
            EditorGUILayout.EndScrollView();
        }
    }
}
