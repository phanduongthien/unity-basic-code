using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class DameReceiver : SaiMonoBehaviour
{
    protected int maxHP = 20;
    public int MaxMP =>maxHP;
 protected int currentHP = 10;
    public int CurrentHP=>currentHP;
    protected bool isDead = false;
    public bool IdDead=>isDead;
    [SerializeField] protected bool isImmortal = false;
    protected virtual void OnEnable()
    {
        this.OnReborn();
    }

    public virtual int Deduct(int hp)
    {
        if (this.isDead || this.isImmortal) return this.currentHP;
        this.currentHP -= hp;
        if (this.currentHP <= 0)
        {
            this.currentHP = 0;
            this.IsDead();
            this.onDead();
        }
        else
        {
            this.onHurt();
        }
        return this.currentHP;
    }
    public virtual bool IsDead()
    {
        return this.isDead = this.currentHP <= 0;
    }
    protected virtual void onDead()
    {
        
    }
    protected virtual void onHurt()
    {

    }
    protected virtual void OnReborn()
    {
        this.currentHP=this.maxHP;
    }
}
