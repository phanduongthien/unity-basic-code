using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponAbstract : SaiMonoBehaviour
{
    [SerializeField]protected AttackPoint attackPoint;
    public AttackPoint AttackPoint=>attackPoint;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAttackPoint();
    }
    protected virtual void LoadAttackPoint()
    {
        if (this.attackPoint != null) return;   // ✅ đã có rồi thì thôi, chưa có thì đi tìm
        this.attackPoint = this.GetComponentInChildren<AttackPoint>();
        Debug.Log(transform.name + ": LoadAttackPoint", gameObject);
    }
}
