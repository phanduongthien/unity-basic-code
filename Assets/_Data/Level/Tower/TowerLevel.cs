using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerLevel : LevelAbstract
{
    [SerializeField] protected TowerCtrl towerCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTowerCtrl();
    }
    protected virtual void LoadTowerCtrl()
    {
        if (towerCtrl != null) return;
        this.towerCtrl = GetComponentInParent<TowerCtrl>();
    }
    protected override bool DeductExp(int exp)
    {
        return this.towerCtrl.TowerShooting.DeductKillCount(exp);
    }

    protected override int GetCurrentExp()
    {
        return this.towerCtrl.TowerShooting.KillCount;
    }
    protected override int GetNextLevelExp()
    {
        return this.nextLevelExp = this.currentLevel * 2;
    }

}
