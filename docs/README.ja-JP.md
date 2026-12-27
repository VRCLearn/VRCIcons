<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="assets/icon.svg" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<strong>日本語</strong>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/ja-JP.svg" width="100%" alt="VRCIcons · VRChat、Modular Avatar、Avatar Optimizer のアイコン Unity エディターで検索して C# で利用"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/VRCIcons?label=version&amp;color=64558f" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="guide.ja-JP.md#installation">インストール</a> &nbsp; · &nbsp; <a href="guide.ja-JP.md">はじめに</a>
</p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">コンポーネント一覧</a> · <a href="guide.ja-JP.md#usage">C# API</a> · <a href="#artwork">画像のライセンス</a></p>

## 主な機能

### アイコンを検索して C# のプロパティをコピー

**Tools → VRCLearn → VRCIcons** を開きます。カテゴリで絞り込むか、メニュー名や C# のクラス名を入力します。**Copy** で完全修飾されたプロパティ式をコピーできます。

<p align="center"><img src="assets/demos/ja-JP/search.svg" alt="PhysBone を検索 → Copy"></p>

### サイズと背景を切り替える

16、32、64 px から選び、**Light** で背景を切り替えます。API はエディターのテーマに従います。

<p align="center"><img src="assets/demos/ja-JP/preview.svg" alt="サイズと背景を切り替える"></p>

VRCIcons は単独で動作します。同梱のアイコンはコンポーネントがなくてもプレビューできます。C# API には対応するコンポーネントが必要です。一部のアイコンには元のパッケージのテクスチャも必要です。

<a id="install-via-git"></a>

## Git でインストール

Unity で **Window → Package Manager → + → Add package from git URL** を選び、次の URL を貼り付けて **Add** を押します。

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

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
