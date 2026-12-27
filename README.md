<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="docs/assets/icon.svg" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <strong>English</strong>&nbsp;·&nbsp;<a href="docs/README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="docs/README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="docs/README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="docs/assets/banners/en-US.svg" width="100%" alt="VRCIcons · VRChat, Modular Avatar and Avatar Optimizer icons for the Unity Editor and C#."></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/VRCIcons?label=version&amp;color=64558f" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; Editor only &nbsp; · &nbsp; <a href="docs/guide.en-US.md#installation">Installation</a> &nbsp; · &nbsp; <a href="docs/guide.en-US.md">Getting started</a>
</p>

<p align="center"><a href="Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">Component catalog</a> · <a href="docs/guide.en-US.md#usage">C# API</a> · <a href="#artwork">Artwork licenses</a></p>

## Features

### Find an icon and copy its C# property

Open **Tools → VRCLearn → VRCIcons**. Filter by category or type a menu label or C# class name. Click **Copy** to copy the full property expression.

<p align="center"><img src="docs/assets/demos/en-US/search.svg" alt="Search for PhysBone · Copy"></p>

### Preview sizes and backgrounds

Switch between 16, 32 and 64 px. Use **Light** to compare backgrounds. The API follows the editor theme.

<p align="center"><img src="docs/assets/demos/en-US/preview.svg" alt="Preview sizes and backgrounds"></p>

VRCIcons runs independently. The browser can preview bundled images without the component. The C# API requires the component type and, for some icons, the original package texture.

## Install via Git

In Unity, choose **Window → Package Manager → + → Add package from git URL**, paste the URL below and select **Add**.

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

## License

Copyright (c) 2026 VRCLearn

### Code and documentation

For the source code, samples, tests, documentation and package metadata, choose
either the [MIT License](LICENSE-MIT.md) or the [Apache License, Version 2.0](LICENSE-APACHE.md).
This includes the code that draws and composites icons.

SPDX-License-Identifier: MIT OR Apache-2.0

<a id="artwork" name="artwork"></a>

### Original artwork

Edit the [SVG sources](Artwork/src) and [export the PNGs](Artwork/README.md) before packaging.
The Unity package uses the exported textures without any SVG tooling.

VRCLearn applies [CC0 1.0 Universal](https://github.com/VRCLearn/VRCIcons/blob/main/Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt) to its rights in

- all original graphic assets under `Artwork/src/` and `Icons/`, including its subdirectories
- original graphic designs drawn programmatically by VRCIcons, including standalone badges

You may reuse these graphics without attribution, including in commercial projects.
For composites, CC0 covers only the original graphic elements. The drawing and
compositing code is covered by the software licenses above.

Only add original artwork to `Icons/` if you have authority to release it under CC0.
Keep third-party artwork outside this directory.

SPDX-License-Identifier: CC0-1.0

### Installed resources

An API result may contain third-party artwork, even when a bundled PNG exists
for that component. The package license expression describes the distribution
as a whole. Each part has the terms above. See the
[third-party notices](THIRD-PARTY-NOTICES.md) before redistributing textures.
