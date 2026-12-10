using Invector.vCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AttackAbstract : SaiMonoBehaviour
{
    [SerializeField] protected PlayerCtrl playerCtrl;
    [SerializeField]  protected EffectSpawner effectSpawner;
    [SerializeField] protected EffectPrefabs effectPrefabs;
    protected void Update()
    {
        this.Attacking();
    }
    protected abstract void Attacking();
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPlayerCtrl();
        this.LoadEffectSpawner();
        this.LoadEffectPrefabs();
    }
    protected virtual void LoadEffectSpawner()
    {
        if (effectSpawner != null)
        {
            return;
        }
        this.effectSpawner = GameObject.FindAnyObjectByType<EffectSpawner>();
    }
    protected virtual void LoadEffectPrefabs()
    {
        if (effectPrefabs != null)
        {
            return;
        }
        this.effectPrefabs = GameObject.FindAnyObjectByType<EffectPrefabs>();
    }
    protected virtual void LoadPlayerCtrl()
    {
        if (playerCtrl != null)
        {
            return;
        }
        this.playerCtrl = transform.GetComponentInParent<PlayerCtrl>();
    }

    protected virtual AttackPoint GetAttackPoint() {
        return this.playerCtrl.Weapons.GetCurrentPoint().AttackPoint;
    }
}
