// Run only in a disposable project with both decorators and VRCIcons installed.
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "RuleProbe")]
[assembly: AssemblyMetadata("VRCLearn.EditorIconRules", "SecondPack")]

public static class RuleProbe
{
    public const string A = "639f11b5f194499887a997c47de4135f";
    public const string B = "4737e377a0a64b0ba44e4023d5d49444";
    public const string C = "2ac47d3c97ec4040a4431d4933e19ab1";
    private const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Static;

    public static void RegisterPack(Action<string, string, string, string> add) =>
        add("RuleProbe", "RuleProbe", "Tests", null);

    public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
    {
        add("icon0", "icon0", new[] { "Tests" }, null, null, false, light => Asset(A));
        add("icon1", "icon1", new[] { "Tests" }, null, null, false, light => Asset(B));
        add("icon2", "icon2", new[] { "Tests" }, null, null, false, light => Asset(C));
    }

    public static void RegisterComponentRules(Action<Type, string, long, string> add)
    {
        add(typeof(IconParent), null, 0, "icon2");
        add(typeof(IconParent), A, 2800000, "icon1");
        add(typeof(IconParent), B, 2800000, "icon0");
        add(typeof(IconChild), B, 123, "icon0");
    }

    public static Texture2D Asset(string guid) =>
        AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid));

    public static void Run()
    {
        var script = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/IconChild.cs");
        var original = EditorGUIUtility.GetIconForObject(script);
        var a = Asset(A);
        var b = Asset(B);
        var c = Asset(C);
        if (!a || !b || !c) throw new Exception("Missing test assets");
        try
        {
            foreach (var package in new[] { "HierarchyDecorator", "InspectorDecorator" })
            {
                var assembly = "VRCLearn." + package + ".Editor";
                var provider = Type.GetType(assembly + ".ComponentIconProviders, " + assembly, true);
                var get = provider.GetMethod("Get", Flags);
                var display = provider.GetMethod("Display", Flags);
                void Check(Texture2D source, Texture2D expected)
                {
                    EditorGUIUtility.SetIconForObject(script, source);
                    var result = get.Invoke(null, new object[] { typeof(IconChild) }) as Texture2D;
                    var shown = display.Invoke(null, new object[] { typeof(IconChild), null }) as Texture;
                    if (result != expected || shown != (expected != null ? expected : source))
                        throw new Exception($"{package}: {source} returned {result}, displayed {shown}, expected {expected}");
                }
                Check(null, c);
                Check(a, b); // Inherited rule. The replacement must not be matched again.
                Check(b, c); // A second provider has a more specific type and the correct local ID.
                Check(c, null);
                Check(a, b);
                Check(EditorGUIUtility.whiteTexture, null);
                Check(null, c);
                Debug.Log("PASS icon transitions " + package);
            }
        }
        finally { EditorGUIUtility.SetIconForObject(script, original); }
    }
}

public static class SecondPack
{
    public static void RegisterPack(Action<string, string, string, string> add) =>
        add("SecondPack", "SecondPack", "Tests", null);

    public static void RegisterIcons(Action<string, string, string[], string, string, bool, Func<bool, Texture2D>> add)
    {
        add("icon0", "icon0", new[] { "Tests" }, null, null, false, light => RuleProbe.Asset(RuleProbe.C));
    }

    public static void RegisterComponentRules(Action<Type, string, long, string> add) =>
        add(typeof(IconChild), RuleProbe.B, 2800000, "icon0");
}
