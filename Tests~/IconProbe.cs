// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Reflection;
using UnityEngine;
using VRCLearn.VRCIcons;

public static class IconProbe
{
    public static void Run()
    {
        int count = 0;
        foreach (var group in new[] { typeof(Icons.VRChat), typeof(Icons.ModularAvatar), typeof(Icons.AvatarOptimizer), typeof(Icons.Tools) })
            foreach (var property in group.GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                if (property.PropertyType != typeof(Texture2D) || property.GetValue(null) != null)
                    throw new Exception("Unexpected texture without SDK: " + property.Name);
                count++;
            }
        if (count != 53 || Icons.Get(typeof(Transform)) != null ||
            Icons.Get((Type)null) != null || Icons.Get((Component)null) != null ||
            Icons.TryGet(typeof(Transform), out _) || Icons.TryGet((Component)null, out _))
            throw new Exception("Unexpected catalog or resolver result.");
        Debug.Log("PASS 53 properties, no SDK, null handling");
    }
}
