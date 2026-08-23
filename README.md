# StardewSkillMod

Stardew Valley에서 커스텀 전투 스킬을 구현하기 위한 SMAPI 기반 C# 모드 프로젝트입니다.

현재는 프로젝트 초기 개발 환경만 구성되어 있으며, 실제 스킬이나 게임 플레이 기능은 아직 구현되지 않았습니다.

## 개발 환경

- Stardew Valley 1.6
- SMAPI 4.x
- C#
- .NET 6 SDK
- Visual Studio
- `Pathoschild.Stardew.ModBuildConfig` 4.4.0

## 프로젝트 목표

몬스터가 존재하는 지역에서 플레이어가 키 입력을 통해 커스텀 스킬을 사용할 수 있는 시스템을 구현하는 것을 목표로 합니다.

첫 번째 프로토타입에서는 다음 기능을 순차적으로 구현할 예정입니다.

1. 스킬 키 입력 감지
2. 현재 지역의 몬스터 확인
3. 플레이어 주변 범위 판정
4. 몬스터에게 데미지 적용
5. 스킬 쿨다운 적용
6. 스킬 시각 효과 추가

## 프로젝트 구조

```text
StardewSkillMod/
├─ StardewSkillMod.sln
├─ StardewSkillMod.csproj
├─ ModEntry.cs
├─ manifest.json
├─ .gitignore
└─ README.md
```

기능 개발이 진행되면 스킬, 설정, 서비스, 리소스 등을 별도 디렉터리로 분리할 예정입니다.

## 시작 전 설정

`manifest.json`의 아래 값을 자신의 모드 작성자 정보에 맞게 변경합니다.

```json
"Author": "YourName",
"UniqueID": "YourName.StardewSkillMod"
```

예를 들어 작성자 이름을 `commata`로 사용할 경우 다음과 같이 설정할 수 있습니다.

```json
"Author": "commata",
"UniqueID": "commata.StardewSkillMod"
```

## 빌드 방법

프로젝트 루트에서 다음 명령어를 실행합니다.

```powershell
dotnet restore
dotnet build
```

`Pathoschild.Stardew.ModBuildConfig`가 Stardew Valley 설치 경로를 정상적으로 탐지하면 빌드 결과가 게임의 `Mods` 폴더에 배포됩니다.

## Git 커밋 규칙

커밋 메시지는 **영문 타입 + 한글 설명** 형식으로 작성합니다.

```text
<type>: <한글 설명>
```

예시:

```text
chore: 프로젝트 초기 설정
feat: 범위 공격 스킬 추가
fix: 스킬 쿨다운이 적용되지 않는 문제 수정
docs: README 수정
refactor: 스킬 처리 로직 분리
test: 스킬 데미지 테스트 추가
```

사용하는 커밋 타입은 다음과 같습니다.

| 타입 | 용도 | 예시 |
| --- | --- | --- |
| `feat` | 새로운 기능 추가 | `feat: 기본 공격 스킬 추가` |
| `fix` | 버그 수정 | `fix: 몬스터 데미지 중복 적용 수정` |
| `refactor` | 기능 변경 없는 코드 구조 개선 | `refactor: 스킬 처리 로직 분리` |
| `docs` | 문서 수정 | `docs: README 수정` |
| `test` | 테스트 코드 또는 테스트 관련 수정 | `test: 스킬 범위 판정 테스트 추가` |
| `chore` | 프로젝트 설정, 의존성, 기타 유지보수 | `chore: 프로젝트 초기 설정` |
| `style` | 코드 동작에 영향을 주지 않는 형식 수정 | `style: 코드 포맷 정리` |
| `build` | 빌드 설정 및 패키지 관련 변경 | `build: 모드 빌드 설정 수정` |

### 커밋 작성 원칙

- 커밋 타입은 영문 소문자로 작성합니다.
- 콜론(`:`) 뒤에는 한 칸을 띄우고 한글로 변경 내용을 작성합니다.
- 한 커밋에는 가능한 한 하나의 목적만 포함합니다.
- 구현 기능과 무관한 변경을 하나의 커밋에 섞지 않습니다.
- 커밋 메시지는 변경 내용을 짧고 명확하게 표현합니다.

## 현재 상태

- SMAPI C# 프로젝트 초기 구성 완료
- .NET 6 설정 완료
- Stardew ModBuildConfig 적용 완료
- Git 저장소 초기화 완료
- 실제 스킬 기능 미구현
