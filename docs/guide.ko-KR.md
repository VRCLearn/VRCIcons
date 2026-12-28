# 시작하기

[VRCIcons](README.ko-KR.md)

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

    public static GUIContent Simulate() =>
        new GUIContent("Gesture Manager", Icons.Tools.GestureManager);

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

UPM 또는 VPM으로 설치한 경우 **Package Manager → VRCIcons → Samples**에서 **Icon button**을 가져온 뒤 **Tools → VRCLearn → Samples → Icon button**을 엽니다.

VPM은 [EditorIcons](https://github.com/VRCLearn/EditorIcons) 1.0.0 이상을 자동으로 설치합니다. Git 또는 UnityPackage로 설치한 경우 브라우저를 사용하려면 EditorIcons를 별도로 설치하세요.

**Tools → EditorIcons**에서 아이콘을 확인할 수 있습니다. 다음 확장 기능도 EditorIcons를 사용합니다.

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator)
