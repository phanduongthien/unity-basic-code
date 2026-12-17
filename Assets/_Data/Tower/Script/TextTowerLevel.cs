using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class TextTowerLevel : TextLevel
{
    [SerializeField] protected TowerCtrl towerCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTowerCtrl();
    }
    protected virtual void FixedUpdate()
    {
        this.UpdateLevel();
    }
    protected virtual void LoadTowerCtrl()
    {
        if (towerCtrl != null) return;
        this.towerCtrl = GetComponentInParent<TowerCtrl>();
    }
    protected override string GetLevel()
    {
       return this.textPro.text=this.towerCtrl.Level.CurrentLevel.ToString();
    }
    }
