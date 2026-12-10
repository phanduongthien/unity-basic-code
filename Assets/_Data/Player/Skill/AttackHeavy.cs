using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackHeavy : AttackAbstract
{
    protected string effectName = "Fire2";
    protected override void Attacking()
    {
        if (!InputManager.Instance.IsAttackHeavy()) return;
        AttackPoint attackPoint = this.GetAttackPoint();
        EffectCtrl effectCtrl = this.effectSpawner.Spawn(this.GetEffect(), attackPoint.transform.position);
        EffectFlyAbstract effectFly = (EffectFlyAbstract)effectCtrl;
        effectFly.FlyToTarget.SetTarget(this.playerCtrl.CrossHairPointer.transform);
        effectCtrl.gameObject.SetActive(true);
        // Bam vao dong log nay trong Console, Unity se chi ra vien dan trong Hierarchy
        Debug.Log("Heavy: da ban " + effectCtrl.name + " tai " + attackPoint.transform.position, effectCtrl);
    }
    protected virtual EffectCtrl GetEffect()
    {
        return this.effectPrefabs.getByName(this.effectName);
    }
}
