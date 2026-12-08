using System;
using System.Linq;

public static class StageInfoDialogue
{
    public static string Build(StagePlan north, StagePlan south, CommonSettingsModel settings){
        EnemyType[] northEnemies = GetEnemyTypes(north);
        EnemyType[] southEnemies = GetEnemyTypes(south);
        EnemyType[] enemies = northEnemies.Concat(southEnemies).ToArray();
        string template = enemies.Contains(EnemyType.PolarBear_Captine) ? settings.finalBossStageInfoDialogue
            : enemies.Contains(EnemyType.PolarBear) ? settings.bossStageInfoDialogue
            : settings.stageInfoDialogue;
        return template
            .Replace("{north_enemy}", north == null ? "진입 불가" : JoinEnemyNames(northEnemies))
            .Replace("{south_enemy}", south == null ? "진입 불가" : JoinEnemyNames(southEnemies))
            .Replace("{north_wave_count}", north?.Waves.Count.ToString() ?? "-")
            .Replace("{north_dt}", north?.Stage.DT.ToString() ?? "-")
            .Replace("{south_wave_count}", south?.Waves.Count.ToString() ?? "-")
            .Replace("{south_dt}", south?.Stage.DT.ToString() ?? "-");
    }

    private static EnemyType[] GetEnemyTypes(StagePlan plan){
        if(plan == null) return Array.Empty<EnemyType>();
        return plan.Waves.SelectMany(wave => wave.enemyList
            .Where(enemy => enemy.emitOnce || enemy.count > 0)
            .OrderBy(enemy => enemy.startTime)
            .Select(enemy => enemy.enemyType_enum)).Distinct().ToArray();
    }

    private static string JoinEnemyNames(EnemyType[] enemies){
        return enemies.Length == 0 ? "적 없음" : string.Join(", ", enemies.Select(GetEnemyName));
    }

    private static string GetEnemyName(EnemyType enemy){
        return enemy switch{
            EnemyType.EIRNormal => "일반 EIR단",
            EnemyType.EIRBlue => "파란 EIR단",
            EnemyType.EIRYellow => "노란 EIR단",
            EnemyType.EIRPurple => "보라 EIR단",
            EnemyType.PolarBear => "극곰",
            EnemyType.Snowball => "눈덩이",
            EnemyType.PolarBear_Captine => "대장 극곰",
            EnemyType.Snowball2Line => "2라인 눈덩이",
            _ => throw new ArgumentOutOfRangeException(nameof(enemy), enemy, "Unknown stage info enemy type"),
        };
    }
}
