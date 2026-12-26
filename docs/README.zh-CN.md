<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="../website/favicon.png" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <strong>简体中文</strong> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/zh-CN/overview.svg" width="100%" alt="VRCIcons · VRChat、Modular Avatar 与 Avatar Optimizer 图标 在 Unity 中查找，在 C# 中调用"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 仅限编辑器 &nbsp; · &nbsp; <a href="#installation">安装</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">组件目录</a> · <a href="#usage">C# API</a> · <a href="#artwork">图形授权</a></p>

## 主要功能

### 查找图标，复制 C# 属性

打开 **Tools → VRCLearn → VRCIcons**，按类别筛选，或输入组件菜单名称、C# 类名。点击 **Copy** 即可复制包含命名空间的完整属性表达式。

<p align="center"><img src="assets/demos/zh-CN/search.svg" alt="搜索 PhysBone → Copy"></p>

### 预览尺寸和背景

切换 16、32、64 像素预览，用 **Light** 对比深浅背景。API 返回的图标跟随编辑器主题。

<p align="center"><img src="assets/demos/zh-CN/preview.svg" alt="预览尺寸和背景"></p>

VRCIcons 可以独立运行。无需安装对应组件即可预览内置图标。C# API 需要对应的组件类型，部分图标还需要原包的纹理。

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

通过 UPM 或 VPM 安装后，在 **Package Manager → VRCIcons → Samples** 导入 **Icon button**，再打开 **Tools → VRCLearn → Samples → Icon button**。以下扩展也会自动识别 VRCIcons。

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)

## 许可证

Copyright (c) 2026 VRCLearn

### 代码与文档

源码（含绘制与合成代码）、示例、测试、文档及包元数据可选择 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)。

SPDX-License-Identifier: MIT OR Apache-2.0

<a id="artwork" name="artwork"></a>

### 原创图形

VRCLearn 对 `Icons/` 下的原创图形及程序绘制的原创设计（包括徽章）所享有的权利适用 [CC0 1.0](../Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt)，允许免署名商用。合成图仅原创部分适用。`Icons/` 只能放入有权以 CC0 发布的原创图形。

SPDX-License-Identifier: CC0-1.0

### 已安装的资源

即使自带 PNG，API 返回的纹理也可能包含第三方图形。再次分发前请查阅[第三方声明](../THIRD-PARTY-NOTICES.md)。
