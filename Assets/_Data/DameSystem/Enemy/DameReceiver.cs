using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DameReceiver : SaiMonoBehaviour
{
    // SerializeField: chinh duoc mau trong Inspector (vd: Nha 500 mau)
    [SerializeField] protected int maxHP = 20;
    public int MaxMP => maxHP;
    [SerializeField] protected int currentHP = 10;
    public int CurrentHP => currentHP;
    protected bool isDead = false;
    public bool IdDead => isDead;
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

    // Doi mau toi da (WaveManager dung de tang mau quai theo level, shop dung de nang mau)
    public virtual void SetMaxHP(int newMaxHP, bool refill = true)
    {
        this.maxHP = Mathf.Max(1, newMaxHP);
        if (refill) this.currentHP = this.maxHP;
        else this.currentHP = Mathf.Min(this.currentHP, this.maxHP);
    }

    // Hoi mau, khong vuot qua maxHP, da chet thi khong hoi
    public virtual void Heal(int hp)
    {
        if (this.isDead || hp <= 0) return;
        this.currentHP = Mathf.Min(this.currentHP + hp, this.maxHP);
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
        this.currentHP = this.maxHP;
        this.isDead = false;
    }
}
