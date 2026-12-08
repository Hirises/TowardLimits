using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class UnitX3 : DefaultUnitBehavior
{
    [SerializeField] private BulletX3Behavior skillBulletPrefab;

    public override UnitType unitType => UnitType.UnitX3;

    protected override UniTask SkillLoop(CancellationToken ct){
        ShootBullet(skillBulletPrefab, slot.position.y, 3, 2);
        return UniTask.CompletedTask;
    }
}
