<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="../website/favicon.png" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <strong>日本語</strong> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ja-JP/overview.svg" width="100%" alt="VRCIcons · VRChat、Modular Avatar、Avatar Optimizer のアイコン Unity エディターで検索して C# で利用"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="#installation">インストール</a> &nbsp; · &nbsp; <a href="#usage">使い方</a></p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">コンポーネント一覧</a> · <a href="#usage">C# API</a> · <a href="#artwork">画像のライセンス</a></p>

## 主な機能

### アイコンを検索して C# のプロパティをコピー

**Tools → VRCLearn → VRCIcons** を開きます。カテゴリで絞り込むか、メニュー名や C# のクラス名を入力します。**Copy** で完全修飾されたプロパティ式をコピーできます。

<p align="center"><img src="assets/demos/ja-JP/search.svg" alt="PhysBone を検索 → Copy"></p>

### サイズと背景を切り替える

16、32、64 px から選び、**Light** で背景を切り替えます。API はエディターのテーマに従います。

<p align="center"><img src="assets/demos/ja-JP/preview.svg" alt="サイズと背景を切り替える"></p>

VRCIcons は単独で動作します。同梱のアイコンはコンポーネントがなくてもプレビューできます。C# API には対応するコンポーネントが必要です。一部のアイコンには元のパッケージのテクスチャも必要です。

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

UPM または VPM で導入した場合は **Package Manager → VRCIcons → Samples** から **Icon button** をインポートし、**Tools → VRCLearn → Samples → Icon button** を開きます。次の拡張機能も VRCIcons を自動検出します。

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)

## ライセンス

Copyright (c) 2026 VRCLearn

### コードとドキュメント

ソースコード、描画・合成処理、サンプル、テスト、ドキュメント、パッケージのメタデータには [MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md) を選べます。

SPDX-License-Identifier: MIT OR Apache-2.0

<a id="artwork" name="artwork"></a>

### オリジナルの画像

VRCLearn は `Icons/` 以下のオリジナル画像と、バッジなどプログラムで描く独自の図案に対する権利に [CC0 1.0](../Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt) を適用します。商用でもクレジットなしで再利用できます。合成画像では独自部分のみが対象です。`Icons/` には CC0 で公開できる自作画像のみを追加してください。

SPDX-License-Identifier: CC0-1.0

### インストール済みのリソース

同梱 PNG があっても API が返す画像には第三者の素材が含まれる場合があります。再配布の前に[第三者の権利に関する注意事項](../THIRD-PARTY-NOTICES.md)をご確認ください。
