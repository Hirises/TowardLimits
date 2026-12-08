# 전투 속성 및 내성

공격 속성은 `None=0`, `Zero=1`, `Infinite=2`로 정의한다. 아군 일반 공격과 스킬은 발사 시점의 `UnitModel.attackType`을 탄환에 저장하며, 삼차함수 관통탄도 같은 속성을 사용한다.

아군과 적군의 내성은 `zeroResistance`, `infiniteResistance` bool로 지정한다. 기본 아군 내성은 모두 `false`이며, 적 공격은 `None`을 사용한다. 기본 적 내성은 파란 EIR의 Infinite와 노란 EIR의 Zero가 `true`이고 나머지는 `false`다.

`CommonSettingsModel.resistanceDamageReductionPercent`는 내성 공격의 피해 감소율(%)이며 기본값은 50이다. 적용 범위는 0~100이고, 최종 피해는 `Mathf.RoundToInt(피해 × (1 - 감소율 / 100))`로 계산한다. `None`과 내성 없는 속성은 원래 피해를 적용한다.

내성 공격의 피해 텍스트는 회색(`Color.gray`), 일반 피해는 프리팹의 기본 색상을 사용한다. 기존 `PopTextVFX`의 0.25초 이동·알파 애니메이션과 종료 시 삭제 이벤트를 사용한다. 확정 피해와 내성 여부는 사망 처리 전 `onBeforeDamageApplied` 이벤트로 전달하므로 치명타격도 표시한다.

외부 JSON 필드와 이전 방어력 키의 변환은 [Override Data 가이드](../OverrideData_Format.md)를 참조한다.
