# Merge Blocks

Unity(C#)로 **1인 기획·개발**한 블록 병합 퍼즐 게임입니다. (2025.08.26 ~ 2025.11.02)

- 웹 플레이: https://mergeblocksproject.netlify.app/
- 개발 환경: Unity, C#, Visual Studio
- 배포: Google Play 배포 경험 있음(개발자 계정 비활성화 정책으로 현재 게시 종료), 웹 빌드(Netlify) 운영 중

> 스토어 표시 이름은 **MegaBlocks : 블록 합치기**(개발자명 Ludamusne)이며, 이 저장소의 프로젝트와 같은 게임입니다.

## 스크린샷

**Google Play 출시 당시 스토어 페이지** (현재는 개발자 계정 비활성화 정책으로 게시 종료)

![store page](docs/store-page.png)

**웹 빌드 플레이 화면** (Netlify, 현재 실행 가능)

![web play](docs/web-play.png)

## 게임 규칙

- 6×7 격자에 블록이 떨어지는 2048 스타일 퍼즐입니다.
- 같은 값의 블록이 상하좌우로 2개 이상 이어지면 병합됩니다.
- 병합 값 = 기준 값 × 2^(병합 개수 − 1), 최대 2048
- 병합 후 중력이 적용되고, 다시 병합 가능하면 연쇄 병합이 일어납니다.
- 게임오버: 블록을 놓을 맨 위 칸이 차 있거나, 맨 위 줄에 착지한 블록이 병합되지 못할 때
- 게임오버 후 다이아 1개로 최상단 줄을 제거하고 이어할 수 있습니다.

## 구현 내용

| 영역 | 설명 | 주요 파일 |
|---|---|---|
| 낙하·병합·연쇄 | 연결된 같은 값 블록을 DFS로 탐색해 병합, 코루틴으로 중력 → 낙하 대기 → 병합을 반복 처리 | `Gameplay/GridManager.cs`, `Gameplay/BlockFall.cs` |
| 입력·블록 생성 | 클릭 위치 → 열 계산, 다음 블록 미리보기, 아이템 사용 시 블록 제거 | `Gameplay/BlockSpawner.cs`, `Gameplay/Block.cs` |
| 점수·게임오버·아이템 | 최고 점수, 게임오버 판정, 망치(블록 1개 제거)·폭탄(같은 값 전체 제거), 사용 취소 시 수량 환불 | `Gameplay/GameManager.cs`, `Economy/` |
| 보상 | 게임오버 시 코인과 아이템을 확률·개수 범위(인스펙터 설정)로 지급 | `Gameplay/GameOverManager.cs` |
| 이어하기(저장) | 보드 상태를 JSON으로 직렬화해 저장. 씬 이동용 임시 저장 + 앱 종료 후에도 유지되는 영구 저장 | `Save/GameSaveManager.cs`, `Scene/ChangeSceneManager.cs` |
| 저장 보안 | AES 암호화(랜덤 IV) + HMAC-SHA256 검증으로 PlayerPrefs 데이터 변조 감지 | `Save/SecurePrefs.cs` |
| 티켓(행동력) | 마지막 충전 시각(UTC) 기준으로 경과 시간만큼 자동 충전, 앱을 꺼 둔 동안에도 반영 | `Economy/CurrencyManager.cs` |
| 사운드·이펙트 | BGM/SFX 관리, 병합·아이템 파티클 이펙트 | `Audio/SoundManager.cs`, `Effects/EffectManager.cs`, `Effects/BlockMergeEffect.cs` |

## 구조 (기능별)

```
Gameplay/   블록, 격자(병합·중력·연쇄), 낙하, 블록 생성, 점수·게임오버, 보상
Save/       이어하기 저장(GameSaveManager), PlayerPrefs 암호화 래퍼(SecurePrefs)
Economy/    코인·티켓(CurrencyManager), 상점, 아이템(ScriptableObject)
UI/         메인 화면 UI, HUD(설정·종료)
Scene/      씬 전환과 이어하기 분기(ChangeSceneManager)
Audio/      BGM·효과음
Effects/    병합·아이템 파티클 이펙트
```

## 알려진 한계 / 개선 예정

- 저장 시점이 앱 종료(`OnApplicationQuit`)뿐이라 모바일 강제 종료 시 유실 가능 → `OnApplicationPause` 저장 추가 예정
- 코인·다이아·아이템 수량의 영구 저장 미구현 → SecurePrefs로 저장 예정
- 저장 데이터가 로컬(PlayerPrefs)에 있어 서버 검증이 없음 → 서버/DB 기반으로 확장 시 JSON 구조 재사용 가능
- 매니저 간 싱글톤 직접 참조로 결합도가 높음 → 이벤트/인터페이스로 분리 예정

## 참고

이 저장소에는 C# 스크립트만 포함되어 있습니다. 사용하려면 Unity 프로젝트의 `Assets/` 아래에 복사하세요. (`.meta` 파일을 함께 두면 기존 씬·프리팹의 스크립트 연결이 유지됩니다.) 씬, 프리팹, 이미지·사운드 에셋은 포함하지 않았습니다.
