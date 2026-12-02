using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class StagePlan
{
    public int StageNumber { get; }
    public Polar Direction { get; }
    public StageModel Stage { get; }
    public IReadOnlyList<WaveModel> Waves { get; }

    private StagePlan(int stageNumber, Polar direction, StageModel stage, WaveModel[] waves){
        StageNumber = stageNumber;
        Direction = direction;
        Stage = stage;
        Waves = Array.AsReadOnly(waves);
    }

    public static StagePlan Create(int stageNumber, Polar direction){
        StageModel[] stages = DataFetcher.stageData.Where(stage => stage.stageNumber.x <= stageNumber
            && stage.stageNumber.y >= stageNumber
            && (stage.direction == direction || stage.direction == Polar.Both || direction == Polar.Both)).ToArray();
        if(stages.Length == 0){
            throw new InvalidOperationException($"No stage found for stage: {stageNumber}, direction: {direction}");
        }
        StageModel selectedStage = stages[UnityEngine.Random.Range(0, stages.Length)];
        WaveModel[] waves = new WaveModel[selectedStage.waveCount];
        for(int i = 0; i < waves.Length; i++){
            bool forFinalBoss = i == waves.Length - 1;
            WaveModel[] candidates = DataFetcher.waveData.Where(w => w.difficulty.x <= i && (w.difficulty.y < 0 || i <= w.difficulty.y)
                && (w.polar == direction || w.polar == Polar.Both || direction == Polar.Both) && w.forFinalBoss == forFinalBoss
                && w.stageRange.x <= stageNumber && (w.stageRange.y < 0 || stageNumber <= w.stageRange.y)).ToArray();
            if(candidates.Length == 0){
                throw new InvalidOperationException($"No wave chart found for difficulty: {i}, polar: {direction}, forFinalBoss: {forFinalBoss}, stage: {stageNumber}");
            }
            WaveModel source = candidates[UnityEngine.Random.Range(0, candidates.Length)];
            // 같은 차트가 여러 Wave에 선택되어도 전투 중 Load/Unload 상태는 각자 유지한다.
            waves[i] = new WaveModel{
                polar = source.polar,
                stageRange = source.stageRange,
                difficulty = source.difficulty,
                forFinalBoss = source.forFinalBoss,
                duration = source.duration,
                isOverriden = source.isOverriden,
                enemyList = source.enemyList,
            };
        }
        return new StagePlan(stageNumber, direction, selectedStage, waves);
    }
}
