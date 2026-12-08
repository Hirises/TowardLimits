using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CommonSettingsModel
{
    [SerializeField] public List<UnitType> initalUnitlist;
    [SerializeField] public float skillCost;
    [SerializeField] public float skillGagePerSecond;
    [SerializeField] public float startSkillGage;
    [SerializeField] public float maxSkillGage;
    [SerializeField] public float backgroundScrollSpeed;
    [SerializeField] public float regularHealRatio;
    [Range(0f, 100f)] public float resistanceDamageReductionPercent = 50f;

    [Header("Stage Info")]
    [TextArea] public string stageInfoDialogue = "북쪽으로 가면 {0}! 남쪽으로는 {1}! 적들이 매복 중이니 조심해!";
    [TextArea] public string bossStageInfoDialogue = "조심해! 보스가 나타났어. 북쪽은 {0}, 남쪽은 {1}! 단단히 준비하고 출발하자!";
    [TextArea] public string finalBossStageInfoDialogue = "마지막 결전이야! 최종 보스가 나타났어. 북쪽은 {0}, 남쪽은 {1}! 모두 힘을 모아야 해!";
}
