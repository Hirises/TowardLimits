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
    [TextArea] public string stageInfoDialogue = "북쪽 {north_enemy} ({north_wave_count}웨이브, DT {north_dt}), 남쪽 {south_enemy} ({south_wave_count}웨이브, DT {south_dt})! 조심해!";
    [TextArea] public string bossStageInfoDialogue = "보스야! 북쪽 {north_enemy} ({north_wave_count}웨이브, DT {north_dt}), 남쪽 {south_enemy} ({south_wave_count}웨이브, DT {south_dt})!";
    [TextArea] public string finalBossStageInfoDialogue = "최종 보스야! 북쪽 {north_enemy} ({north_wave_count}웨이브, DT {north_dt}), 남쪽 {south_enemy} ({south_wave_count}웨이브, DT {south_dt})!";
}
