<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="assets/icon.svg" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<strong>简体中文</strong>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/zh-CN.svg" width="100%" alt="VRCIcons · VRChat、Modular Avatar 与 Avatar Optimizer 图标 在 Unity 中查找，在 C# 中调用"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/VRCIcons?label=version&amp;color=64558f" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; 仅限编辑器 &nbsp; · &nbsp; <a href="guide.zh-CN.md#installation">安装</a> &nbsp; · &nbsp; <a href="guide.zh-CN.md">使用指南</a>
</p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">组件目录</a> · <a href="guide.zh-CN.md#usage">C# API</a> · <a href="#artwork">图形授权</a></p>

## 主要功能

### 查找图标，复制 C# 属性

打开 **Tools → VRCLearn → VRCIcons**，按类别筛选，或输入组件菜单名称、C# 类名。点击 **Copy** 即可复制包含命名空间的完整属性表达式。

<p align="center"><img src="assets/demos/zh-CN/search.svg" alt="搜索 PhysBone → Copy"></p>

### 预览尺寸和背景

切换 16、32、64 像素预览，用 **Light** 对比深浅背景。API 返回的图标跟随编辑器主题。

<p align="center"><img src="assets/demos/zh-CN/preview.svg" alt="预览尺寸和背景"></p>

VRCIcons 可以独立运行。无需安装对应组件即可预览内置图标。C# API 需要对应的组件类型，部分图标还需要原包的纹理。

<a id="install-via-git"></a>

## 通过 Git 安装

在 Unity 中选择 **Window → Package Manager → + → Add package from git URL**，粘贴下方地址并点击 **Add**。

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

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
