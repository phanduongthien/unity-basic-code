using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class AttackLight : AttackAbstract
{
    protected string effectName = "ProjectTie2";
    protected SoundName shootSfxName = SoundName.LaserLightShoot;
    protected override void Attacking()
    {
       
          if (!InputManager.Instance.IsAttackLight()) return;
        /*   Debug.Log("1. Da nhan AttackLight");

           if (this.playerCtrl == null) { Debug.LogError("playerCtrl NULL", gameObject); return; }
           if (this.playerCtrl.Weapons == null) { Debug.LogError("Weapons NULL", playerCtrl); return; }

           WeaponAbstract weapon = this.playerCtrl.Weapons.GetCurrentPoint();
           if (weapon == null) { Debug.LogError("Weapon dang dung NULL"); return; }
          if (weapon.AttackPoint == null) { Debug.LogError("AttackPoint NULL", weapon); return; } */
        //  Debug.Log("toa do: " + weapon.AttackPoint.transform.position);
        AttackPoint attackPoint = this.GetAttackPoint();
        EffectCtrl effectCtrl = this.effectSpawner.Spawn(this.GetEffect(), attackPoint.transform.position);
        EffectFlyAbstract effectFly=(EffectFlyAbstract) effectCtrl;
        effectFly.FlyToTarget.SetTarget(this.playerCtrl.CrossHairPointer.transform);
        effectCtrl.gameObject.SetActive(true);
        this.SpawnSound(effectFly.transform.position);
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
