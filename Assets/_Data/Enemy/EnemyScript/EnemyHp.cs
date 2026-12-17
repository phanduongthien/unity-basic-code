using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHp : SliderHp
{
    [SerializeField] protected EnemyCtrl enemyCtrl;

    protected override float GetValue()
    {
        return (float)this.enemyCtrl.EnemyDameReceiver.CurrentHP / (float)this.enemyCtrl.EnemyDameReceiver.MaxMP;
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
    }
    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = GetComponentInParent<EnemyCtrl>();
    }

}
