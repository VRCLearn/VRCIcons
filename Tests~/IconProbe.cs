using System;
using UnityEditor;
using UnityEngine;
using VRCLearn.VRCIcons;

public static class IconProbe
{
    public static void Run()
    {
        int count = 0, files = 0;
        foreach (IconId id in Enum.GetValues(typeof(IconId)))
        {
            if (!Icons.TryGet(id, out var icon) || icon.width == 0 || icon.height == 0 ||
                !ReferenceEquals(icon, Icons.Get(id))) throw new Exception("Icon failed: " + id);
            if (AssetDatabase.Contains(icon)) files++;
            count++;
        }
        if (files != 6 || count != 26 || Icons.Get(typeof(Transform)) != null ||
            Icons.Get((Type)null) != null || Icons.Get((Component)null) != null ||
            Icons.Get((IconId)1000) != null)
            throw new Exception("Unexpected catalog or resolver result.");
        Debug.Log("PASS 26 IDs, six PNGs, cache and null handling");
    }
}
