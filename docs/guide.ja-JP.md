# はじめに

[VRCIcons](README.ja-JP.md)

<a id="installation" name="installation"></a>

## インストール

**Unity 2022.3 以降**が必要です。プロジェクトごとに 1 つだけインストールしてください。エディター内でのみ動作します。

<a id="install-via-git" name="install-via-git"></a>

### Git でインストール

Package Manager で **Add package from git URL** を選び、次の URL を入力します。バージョンを固定するには末尾に `#` と[リリースタグ](https://github.com/VRCLearn/VRCIcons/releases)を付けます。

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

ローカルに取得済みの場合は **Add package from disk** を選び、`Packages/com.vrclearn.vrcicons/package.json` を指定します。

### VPM & UnityPackage

**VCC または ALCOMD3 をお使いの場合**は、[VPM リポジトリを追加](https://vrclearn.github.io/VRCIcons/)し、プロジェクトに **VRCIcons** をインストールします。

<details>
<summary><strong>VPM リポジトリを手動で追加する</strong></summary>

次の URL をパッケージマネージャーに貼り付けます。

```text
https://vrclearn.github.io/VRCIcons/index.json
```

</details>

<details>
<summary><strong>UnityPackage を直接ダウンロードする</strong></summary>

[最新リリース](https://github.com/VRCLearn/VRCIcons/releases/latest)から `.unitypackage` をダウンロードし、Unity にインポートします。ファイルは `Assets/VRCLearn/VRCIcons` に配置されます。

</details>

<a id="usage" name="usage"></a>

## 使い方

### C# API

スクリプトを `Editor` フォルダーに置きます。独自のアセンブリでは `VRCLearn.VRCIcons.Editor` を参照してください。[一覧](../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md)で各プロパティと画像の出典を確認できます。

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

`Icons.Get` と `Icons.TryGet` はコンポーネントまたは `System.Type` を受け取り、基底型も検索します。取得できない場合は `null` または `false` を返すため、テキストも表示してください。共有テクスチャはエディターのメインスレッドで使い、変更や破棄はしないでください。

### 任意の依存関係として使う

VRCIcons のない環境でも動かす場合は、パッケージとアセンブリの参照を追加せず、サンプルも導入しません。`OnEnable` で次のメソッドを呼び、描画用に結果を保持します。

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

<details>
<summary>アイコンの出典とキャッシュ</summary>

VRChat の 7 種のコンポーネントはスクリプトのアイコンを優先し、ない場合は同梱 PNG を使います。制約アイコンは Unity の画像にピンを重ねるため、グラフィックスデバイスが必要です。Modular Avatar のバッジは元のテクスチャか独自の図案を使います。 AAO は共通のマークに Unity のアイコンまたは VRCIcons の PhysBone アイコンを重ねます。

テクスチャは必要なときに読み込み、ドメインの再読み込みまでメモリに保持します。ディスクキャッシュを作成せず、インスペクター、スクリプト、コンポーネント、アセットは変更しません。

</details>

### サンプルと連携

UPM または VPM で導入した場合は **Package Manager → VRCIcons → Samples** から **Icon button** をインポートし、**Tools → VRCLearn → Samples → Icon button** を開きます。

VPM は [EditorIcons](https://github.com/VRCLearn/EditorIcons) 1.0.0 以降を自動でインストールします。Git または UnityPackage でブラウザーを使う場合は EditorIcons を別途インストールしてください。

**Tools → EditorIcons** でアイコンを確認できます。次の拡張機能も EditorIcons を利用します。

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)
