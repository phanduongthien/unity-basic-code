using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackHeavy : AttackAbstract
{
    protected string effectName = "ProjectTie3";
    protected SoundName shootSfxName = SoundName.LaserHeavyShoot;

    protected override void Attacking()
    {
        // IsAttackHeavy() chi dung true dung 1 frame (frame tha chuot),
        // nen khong duoc dung timer cong don o day (se khong bao gio du 0.1s)
        if (!InputManager.Instance.IsAttackHeavy()) return;
        AttackPoint attackPoint = this.GetAttackPoint();
        EffectCtrl effectCtrl = this.effectSpawner.Spawn(this.GetEffect(), attackPoint.transform.position);
        EffectFlyAbstract effectFly = (EffectFlyAbstract)effectCtrl;
        effectFly.FlyToTarget.SetTarget(this.playerCtrl.CrossHairPointer.transform);
        effectCtrl.gameObject.SetActive(true);
        this.SpawnSound(effectFly.transform.position);
        // Bam vao dong log nay trong Console, Unity se chi ra vien dan trong Hierarchy
        Debug.Log("Heavy: da ban " + effectCtrl.name + " tai " + attackPoint.transform.position, effectCtrl);
    }
    protected virtual EffectCtrl GetEffect()
    {
        return this.effectPrefabs.getByName(this.effectName);
    }

    protected virtual void SpawnSound(Vector3 position)
    {
        SFXCtrl newSfx = SoundManager.Instance.CreateSfx(this.shootSfxName);
        newSfx.transform.position = position;
        newSfx.gameObject.SetActive(true);
    }
}
