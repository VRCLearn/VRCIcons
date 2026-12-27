<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="assets/icon.svg" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<strong>한국어</strong>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/ko-KR.svg" width="100%" alt="VRCIcons · VRChat, Modular Avatar 및 Avatar Optimizer 아이콘 Unity 에디터에서 검색하고 C#에서 사용"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/VRCIcons?label=version&amp;color=64558f" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="guide.ko-KR.md#installation">설치</a> &nbsp; · &nbsp; <a href="guide.ko-KR.md">시작하기</a>
</p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">컴포넌트 목록</a> · <a href="guide.ko-KR.md#usage">C# API</a> · <a href="#artwork">이미지 라이선스</a></p>

## 주요 기능

### 아이콘 검색 및 C# 프로퍼티 복사

**Tools → VRCLearn → VRCIcons**를 엽니다. 카테고리로 필터링하거나 메뉴 이름 또는 C# 클래스 이름을 입력하세요. **Copy**를 누르면 전체 프로퍼티 표현식이 복사됩니다.

<p align="center"><img src="assets/demos/ko-KR/search.svg" alt="PhysBone 검색 → Copy"></p>

### 크기와 배경 미리 보기

16, 32, 64px 중에서 선택하고 **Light**로 배경을 전환하세요. API는 에디터 테마를 따릅니다.

<p align="center"><img src="assets/demos/ko-KR/preview.svg" alt="크기와 배경 미리 보기"></p>

VRCIcons는 독립적으로 실행됩니다. 해당 컴포넌트 없이도 내장 아이콘을 미리 볼 수 있습니다. C# API에는 해당 컴포넌트 타입이 필요하며 일부 아이콘에는 원본 패키지의 텍스처도 필요합니다.

<a id="install-via-git"></a>

## Git으로 설치

Unity에서 **Window → Package Manager → + → Add package from git URL** 을 선택하고 아래 URL을 붙여넣은 후 **Add** 를 누릅니다.

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

## 라이선스

Copyright (c) 2026 VRCLearn

### 코드 및 문서

소스 코드, 그리기 및 합성 코드, 샘플, 테스트, 문서, 패키지 메타데이터에는 [MIT](../LICENSE-MIT.md) 또는 [Apache-2.0](../LICENSE-APACHE.md)을 선택할 수 있습니다.

SPDX-License-Identifier: MIT OR Apache-2.0

<a id="artwork" name="artwork"></a>

### 원본 그래픽

VRCLearn은 `Icons/` 아래의 원본 이미지와 배지 등 코드로 그린 독창적인 디자인에 대한 권리에 [CC0 1.0](../Packages/com.vrclearn.vrcicons/Icons/LICENSE.txt)을 적용합니다. 출처 표시 없이 상업적으로 재사용할 수 있습니다. 합성 이미지에서는 독창적인 부분만 해당됩니다. `Icons/`에는 CC0으로 공개할 권한이 있는 원본만 넣으세요.

SPDX-License-Identifier: CC0-1.0

### 설치된 리소스

PNG가 포함되어 있어도 API가 반환한 이미지에는 타사 자료가 포함될 수 있습니다. 재배포 전에 [타사 고지 사항](../THIRD-PARTY-NOTICES.md)을 확인하세요.
