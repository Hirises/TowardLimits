# 출전 정보

[인덱스](../INDEX.md)

## Stage·Wave 사전 확정

베이스캠프 초기화 시 현재 출전할 스테이지 번호에 대해 북쪽(적분)과 남쪽(미분)의 Stage 및 전체 Wave 순서를 각각 확정한다. 같은 번호에서는 베이스캠프 재초기화, 정보 조회 및 방향 선택에 동일한 결과를 사용한다. 스테이지 번호가 증가하면 새 결과를 준비한다.

`GameManager.GetUpcomingStage(direction)`은 방향별 `StagePlan`을 제공한다. 해당 방향의 Stage가 없으면 `null`을 반환하고 대화에는 `진입 불가`를 표시한다. `SelectPreparedStage(direction)`은 진입 가능한 방향의 결과를 현재 전투로 선택한다. 전투 씬에 직접 진입하는 경우에도 선택된 방향의 계획을 준비한다. `Polar.Both`는 디버그 진입의 기존 방향 조건을 지원한다.

Stage 범위·방향, Wave 범위·방향·난이도 및 마지막 Wave 전용 조건은 기존 추첨 조건을 유지한다. 배치, 다음 Wave 경고 및 실제 소환은 확정된 Wave를 사용한다. 각 Wave는 독립된 실행 상태를 가지며, 소환 목록과 라인 경고 정보는 전투에서 로드한다.

계획은 실행 중 메모리에 유지한다. 현재 기본 데이터의 플레이 범위는 0~4번 스테이지다.

## 망원경 대화

베이스캠프의 `GetInfo` 버튼은 싱크함수의 스프라이트와 기존 컷씬 대화창으로 출전 정보를 표시한다. 대화 중에는 현재 대화를 유지하며, 열 때의 입력은 다음 대사 진행 입력과 분리한다. 스프라이트는 BaseCampManager의 에디터 참조로 지정한다.

각 방향의 확정된 전체 Wave에서 실제 소환되는 적 종류를 최초 등장 순서로 모으고 중복을 제거한다. 종류별 이름을 `, `로 연결하여 북쪽은 `{north_enemy}`, 남쪽은 `{south_enemy}`에 넣는다. `emitOnce` 항목은 한 번 소환되며, 반복 항목은 `count > 0`인 경우 포함한다. 빈 목록은 `적 없음`으로 표시한다.

양쪽 적 목록에 대장 극곰(`PolarBear_Captine`)이 있으면 최종 보스 대사, 극곰(`PolarBear`)이 있으면 보스 대사, 그 외에는 일반 대사를 사용한다. 마지막 Wave 표식 `forFinalBoss`는 Wave 선택 조건으로 유지하며, 망원경의 보스 등급은 실제 적 종류를 따른다.

세 대사는 CommonSettings의 `stageInfoDialogue`, `bossStageInfoDialogue`, `finalBossStageInfoDialogue`로 관리한다. JSON 경로·형식은 [Override Data 가이드](../OverrideData_Format.md#1-common-settings)를 참조한다.

세 템플릿은 `{north_wave_count}`에 북쪽의 확정 Wave 수, `{north_dt}`에 북쪽의 전투 시작 DT(`Stage.DT`), `{south_wave_count}`에 남쪽의 확정 Wave 수, `{south_dt}`에 남쪽의 전투 시작 DT를 넣는다. 진입 불가 방향의 수치는 `-`로 표시한다. JSON 템플릿은 표시할 정보의 이름 기반 placeholder를 선택해서 사용한다.
