// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEngine;
using VRCLearn.VRCIcons;

internal sealed class IconButtonSample : EditorWindow
{
    [MenuItem("Tools/VRCLearn/Samples/Icon button")]
    private static void Open() => GetWindow<IconButtonSample>("Icon button");

    private void OnGUI()
    {
        if (GUILayout.Button(new GUIContent(" Aim constraint", Icons.VRChat.VRCAimConstraint)))
            ShowNotification(new GUIContent("Button works with or without an icon"));
        if (Selection.activeGameObject == null) return;
        foreach (var component in Selection.activeGameObject.GetComponents<Component>())
            if (Icons.TryGet(component, out var icon))
                GUILayout.Label(new GUIContent(" " + component.GetType().Name, icon));
    }
}
