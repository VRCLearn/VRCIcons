# 使用指南

[VRCIcons](README.zh-CN.md)

<a id="installation" name="installation"></a>

## 安装

需要 **Unity 2022.3 或更高版本**。每个项目只安装一份，插件仅在编辑器中运行。

<a id="install-via-git" name="install-via-git"></a>

### 通过 Git 安装

在 Package Manager 中选择 **Add package from git URL**，输入下方地址。要固定版本，请在地址末尾加上 `#` 和[发行标签](https://github.com/VRCLearn/VRCIcons/releases)。

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

如果已有本地源码，请选择 **Add package from disk**，然后选择 `Packages/com.vrclearn.vrcicons/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [添加 VPM 仓库](https://vrclearn.github.io/VRCIcons/)，然后在项目中安装 **VRCIcons**。

<details>
<summary><strong>手动添加 VPM 仓库</strong></summary>

将以下地址复制到包管理器中。

```text
https://vrclearn.github.io/VRCIcons/index.json
```

</details>

<details>
<summary><strong>直接下载 UnityPackage</strong></summary>

从[最新发行版](https://github.com/VRCLearn/VRCIcons/releases/latest)下载 `.unitypackage` 并导入 Unity。文件位于 `Assets/VRCLearn/VRCIcons`。

</details>

<a id="usage" name="usage"></a>

## 使用指南

### C# API

脚本放在 `Editor` 文件夹中。自定义程序集需引用 `VRCLearn.VRCIcons.Editor`。[组件目录](../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md)列出了全部属性及图标来源。

```csharp
using UnityEngine;
using VRCLearn.VRCIcons;

static class ComponentLabels
{
    public static GUIContent Aim() =>
        new GUIContent("Aim constraint", Icons.VRChat.VRCAimConstraint);

    public static GUIContent Merge() =>
        new GUIContent("Merge animator", Icons.ModularAvatar.ModularAvatarMergeAnimator);

    public static GUIContent Optimize() =>
        new GUIContent("AAO Trace And Optimize", Icons.AvatarOptimizer.TraceAndOptimize);

    public static GUIContent Simulate() =>
        new GUIContent("Gesture Manager", Icons.Tools.GestureManager);

    public static Texture2D Find(Component component) =>
        Icons.TryGet(component, out var icon) ? icon : null;
}
```

`Icons.Get` 和 `Icons.TryGet` 接受组件实例或 `System.Type`，也会查找基类。找不到时分别返回 `null` 和 `false`，请保留文字标签。共享纹理仅在编辑器主线程使用，请勿修改或销毁。

### 可选集成

要让工具在未安装 VRCIcons 时也能运行，请省略包和程序集引用，跳过示例导入。在 `OnEnable` 中调用以下方法，保存结果用于绘制。

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

<details>
<summary>图标来源与缓存</summary>

七种 VRChat 组件优先使用脚本图标，未指定时使用内置 PNG。约束图标在 Unity 图标上叠加图钉，合成需要图形设备。Modular Avatar 徽章使用原生纹理或原创设计。 AAO 共用一个主标，右下角搭配 Unity 图标或 VRCIcons 的 PhysBone 图标。

纹理按需加载，缓存在内存中，直到域重载。VRCIcons 不写入磁盘缓存，也不修改检查器、脚本、组件或资源。

</details>

### 示例与集成

通过 UPM 或 VPM 安装后，在 **Package Manager → VRCIcons → Samples** 导入 **Icon button**，再打开 **Tools → VRCLearn → Samples → Icon button**。

VPM 会自动安装 [EditorIcons](https://github.com/VRCLearn/EditorIcons) 1.0.0 或更高版本。通过 Git 或 UnityPackage 安装时，如需浏览器，请另行安装 EditorIcons。

通过 **Tools → EditorIcons** 浏览图标。以下扩展也通过 EditorIcons 显示组件图标。

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)
