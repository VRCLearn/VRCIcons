using UnityEditor;
using UnityEngine;
using VRCLearn.VRCIcons;

internal sealed class IconButtonSample : EditorWindow
{
    [MenuItem("Tools/VRCLearn/Samples/Icon button")]
    private static void Open() => GetWindow<IconButtonSample>("Icon button");

    private void OnGUI()
    {
        if (GUILayout.Button(new GUIContent(" PhysBone", Icons.Get(IconId.PhysBone))))
            ShowNotification(new GUIContent("No SDK required"));
        if (Selection.activeGameObject == null) return;
        foreach (var component in Selection.activeGameObject.GetComponents<Component>())
            if (Icons.TryGet(component, out var icon))
                GUILayout.Label(new GUIContent(" " + component.GetType().Name, icon));
    }
}
