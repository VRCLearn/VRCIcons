# 使用指南

[VRCIcons](README.zh-TW.md)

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

    public static GUIContent Simulate() =>
        new GUIContent("Gesture Manager", Icons.Tools.GestureManager);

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

透過 UPM 或 VPM 安裝後，在 **Package Manager → VRCIcons → Samples** 匯入 **Icon button**，再開啟 **Tools → VRCLearn → Samples → Icon button**。

VPM 會自動安裝 [EditorIcons](https://github.com/VRCLearn/EditorIcons) 1.0.0 或更新版本。透過 Git 或 UnityPackage 安裝時，如需瀏覽器，請另行安裝 EditorIcons。

透過 **Tools → EditorIcons** 瀏覽圖示。以下擴充功能也透過 EditorIcons 顯示元件圖示。

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)
