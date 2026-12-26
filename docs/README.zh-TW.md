<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="../website/favicon.png" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <strong>繁體中文</strong>
</p>

<h1 align="center"><img src="assets/demos/zh-TW/overview.svg" width="100%" alt="VRCIcons · VRChat、Modular Avatar 與 Avatar Optimizer 圖示 在 Unity 中搜尋，在 C# 中使用"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 僅限編輯器 &nbsp; · &nbsp; <a href="#installation">安裝</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">元件目錄</a> · <a href="#usage">C# API</a> · <a href="#artwork">圖像授權</a></p>

## 主要功能

### 搜尋圖示並複製 C# 屬性

開啟 **Tools → VRCLearn → VRCIcons**，依類別篩選，或輸入元件選單名稱、C# 類別名稱。點選 **Copy** 即可複製包含命名空間的完整屬性運算式。

<p align="center"><img src="assets/demos/zh-TW/search.svg" alt="搜尋 PhysBone → Copy"></p>

### 預覽尺寸與背景

切換 16、32、64 像素預覽，用 **Light** 比較深淺背景。API 傳回的圖示會跟隨編輯器佈景主題。

<p align="center"><img src="assets/demos/zh-TW/preview.svg" alt="預覽尺寸與背景"></p>

VRCIcons 可獨立執行。無須安裝對應元件即可預覽內建圖示。C# API 需要對應的元件類型，部分圖示還需要原套件的紋理。

<a id="installation" name="installation"></a>

## 安裝

需要 **Unity 2022.3 或更高版本**。每個專案只安裝一份，外掛程式僅在編輯器中執行。

<a id="install-via-git" name="install-via-git"></a>

### 透過 Git 安裝

在 Package Manager 中選擇 **Add package from git URL**，輸入下方網址。要固定版本，請在網址末尾加上 `#` 和[發行標籤](https://github.com/VRCLearn/VRCIcons/releases)。

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

如果已有本機原始碼，請選擇 **Add package from disk**，然後選擇 `Packages/com.vrclearn.vrcicons/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [新增 VPM 套件庫](https://vrclearn.github.io/VRCIcons/)，然後在專案中安裝 **VRCIcons**。

<details>
<summary><strong>手動新增 VPM 套件庫</strong></summary>

將以下網址貼到套件管理員中。

```text
https://vrclearn.github.io/VRCIcons/index.json
```

</details>

<details>
<summary><strong>直接下載 UnityPackage</strong></summary>

從[最新發行版](https://github.com/VRCLearn/VRCIcons/releases/latest)下載 `.unitypackage` 並匯入 Unity。檔案位於 `Assets/VRCLearn/VRCIcons`。

</details>

<a id="usage" name="usage"></a>

## 使用指南

### C# API

將指令碼放在 `Editor` 資料夾中。自訂組件需參考 `VRCLearn.VRCIcons.Editor`。[元件目錄](../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md)列出所有屬性及圖示來源。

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

`Icons.Get` 和 `Icons.TryGet` 接受元件實例或 `System.Type`，也會搜尋基底類別。找不到時分別傳回 `null` 和 `false`，請保留文字標籤。共用紋理僅限在編輯器主執行緒使用，請勿修改或銷毀。

### 選用整合

若要讓工具在未安裝 VRCIcons 時也能執行，請省略套件和組件參考，略過範例匯入。在 `OnEnable` 中呼叫以下方法，保留結果供繪製使用。

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

<details>
<summary>圖示來源與快取</summary>

七種 VRChat 元件優先使用指令碼圖示，未指定時使用內建 PNG。約束圖示在 Unity 圖示上疊加圖釘，合成需要圖形裝置。Modular Avatar 徽章使用原生紋理或原創設計。 AAO 共用一個主標，右下角搭配 Unity 圖示或 VRCIcons 的 PhysBone 圖示。

紋理按需載入，快取於記憶體中，直到網域重新載入。VRCIcons 不寫入磁碟快取，也不修改檢視器、指令碼、元件或資源。

</details>

### 範例與整合

透過 UPM 或 VPM 安裝後，在 **Package Manager → VRCIcons → Samples** 匯入 **Icon button**，再開啟 **Tools → VRCLearn → Samples → Icon button**。以下擴充功能也會自動偵測 VRCIcons。

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)

## 授權條款

Copyright (c) 2026 VRCLearn

### 程式碼與文件

原始碼（含繪製與合成程式碼）、範例、測試、文件及套件中繼資料可選用 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)。

SPDX-License-Identifier: MIT OR Apache-2.0

<a id="artwork" name="artwork"></a>

### 原創圖像

VRCLearn 對 `Icons/` 下的原創圖像及程式繪製的原創設計（含徽章）所享有的權利適用 [CC0 1.0](../Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt)，可免署名商用。合成圖僅原創部分適用。`Icons/` 只能放入有權以 CC0 發布的原創圖像。

SPDX-License-Identifier: CC0-1.0

### 已安裝的資源

即使內含 PNG，API 傳回的紋理也可能包含第三方圖像。重新散布前請參閱[第三方聲明](../THIRD-PARTY-NOTICES.md)。
