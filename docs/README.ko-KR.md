<p align="center">
  <a href="https://github.com/VRCLearn/VRCIcons"><img src="../website/favicon.png" width="84" alt="VRCLearn"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <strong>한국어</strong> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ko-KR/overview.svg" width="100%" alt="VRCIcons · VRChat, Modular Avatar 및 Avatar Optimizer 아이콘 Unity 에디터에서 검색하고 C#에서 사용"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/VRCIcons/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/VRCIcons/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="#installation">설치</a> &nbsp; · &nbsp; <a href="#usage">사용 안내</a></p>

<p align="center"><a href="../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md">컴포넌트 목록</a> · <a href="#usage">C# API</a> · <a href="#artwork">이미지 라이선스</a></p>

## 주요 기능

### 아이콘 검색 및 C# 프로퍼티 복사

**Tools → VRCLearn → VRCIcons**를 엽니다. 카테고리로 필터링하거나 메뉴 이름 또는 C# 클래스 이름을 입력하세요. **Copy**를 누르면 전체 프로퍼티 표현식이 복사됩니다.

<p align="center"><img src="assets/demos/ko-KR/search.svg" alt="PhysBone 검색 → Copy"></p>

### 크기와 배경 미리 보기

16, 32, 64px 중에서 선택하고 **Light**로 배경을 전환하세요. API는 에디터 테마를 따릅니다.

<p align="center"><img src="assets/demos/ko-KR/preview.svg" alt="크기와 배경 미리 보기"></p>

VRCIcons는 독립적으로 실행됩니다. 해당 컴포넌트 없이도 내장 아이콘을 미리 볼 수 있습니다. C# API에는 해당 컴포넌트 타입이 필요하며 일부 아이콘에는 원본 패키지의 텍스처도 필요합니다.

<a id="installation" name="installation"></a>

## 설치

**Unity 2022.3 이상**이 필요합니다. 프로젝트마다 한 번만 설치하세요. 에디터에서만 실행됩니다.

<a id="install-via-git" name="install-via-git"></a>

### Git으로 설치

Package Manager에서 **Add package from git URL**을 선택하고 아래 URL을 입력하세요. 특정 버전을 고정하려면 끝에 `#`과 [릴리스 태그](https://github.com/VRCLearn/VRCIcons/releases)를 붙이세요.

```text
https://github.com/VRCLearn/VRCIcons.git?path=/Packages/com.vrclearn.vrcicons
```

로컬에 소스가 있다면 **Add package from disk**를 선택한 다음 `Packages/com.vrclearn.vrcicons/package.json`을 지정하세요.

### VPM & UnityPackage

**VCC 또는 ALCOMD3를 사용하시나요?** [VPM 저장소를 추가](https://vrclearn.github.io/VRCIcons/)한 다음 프로젝트에 **VRCIcons**를 설치하세요.

<details>
<summary><strong>VPM 저장소 직접 추가</strong></summary>

다음 URL을 패키지 관리자에 붙여 넣으세요.

```text
https://vrclearn.github.io/VRCIcons/index.json
```

</details>

<details>
<summary><strong>UnityPackage 직접 다운로드</strong></summary>

[최신 릴리스](https://github.com/VRCLearn/VRCIcons/releases/latest)에서 `.unitypackage`를 내려받아 Unity로 임포트하세요. 파일은 `Assets/VRCLearn/VRCIcons`에 설치됩니다.

</details>

<a id="usage" name="usage"></a>

## 사용 안내

### C# API

스크립트를 `Editor` 폴더에 넣으세요. 별도 어셈블리에서는 `VRCLearn.VRCIcons.Editor`를 참조하세요. [목록](../Packages/com.vrclearn.vrcicons/Documentation~/Catalog.md)에서 각 프로퍼티와 출처를 확인할 수 있습니다.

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

`Icons.Get`과 `Icons.TryGet`은 컴포넌트 또는 `System.Type`을 받아 기본 타입까지 검색합니다. 실패하면 `null` 또는 `false`를 반환하므로 텍스트도 표시하세요. 공유 텍스처는 에디터 메인 스레드에서만 사용하고 수정하거나 삭제하지 마세요.

### 선택적 연동

VRCIcons 없이도 동작하려면 패키지 및 어셈블리 참조를 생략하고 샘플을 가져오지 마세요. `OnEnable`에서 다음 메서드를 호출하고 결과를 저장해 그릴 때 사용하세요.

```csharp
static UnityEngine.Texture2D FindAimIcon()
{
    var group = System.Type.GetType("VRCLearn.VRCIcons.Icons+VRChat, VRCLearn.VRCIcons.Editor");
    return group?.GetProperty("VRCAimConstraint")?.GetValue(null) as UnityEngine.Texture2D;
}
```

<details>
<summary>아이콘 출처 및 캐시</summary>

VRChat 컴포넌트 7종은 스크립트 아이콘을 우선 사용하며 없으면 내장 PNG를 사용합니다. 제약 아이콘은 Unity 이미지에 핀을 합성하므로 그래픽 장치가 필요합니다. Modular Avatar 배지는 원본 텍스처 또는 자체 디자인을 사용합니다. AAO는 공통 로고에 Unity 아이콘이나 VRCIcons의 PhysBone 아이콘을 조합합니다.

텍스처는 필요할 때 불러오며 도메인을 다시 로드할 때까지 메모리에 보관합니다. 디스크 캐시를 만들거나 인스펙터, 스크립트, 컴포넌트, 에셋을 변경하지 않습니다.

</details>

### 샘플 및 연동

UPM 또는 VPM으로 설치한 경우 **Package Manager → VRCIcons → Samples**에서 **Icon button**을 가져온 뒤 **Tools → VRCLearn → Samples → Icon button**을 엽니다. 다음 확장 기능도 VRCIcons를 자동으로 감지합니다.

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)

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
