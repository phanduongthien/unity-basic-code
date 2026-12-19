using UnityEngine;

// Mau cua Nha. Dan/phep cua player va tru sung goi Deduct -> nha KHONG mat mau.
// Chi quai danh (qua TakeEnemyHit) moi tru mau nha.
public class HouseDameReceiver : DameReceiver
{
    [SerializeField] protected HouseCtrl houseCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadHouseCtrl();
    }

    protected virtual void LoadHouseCtrl()
    {
        if (this.houseCtrl != null) return;
        this.houseCtrl = GetComponentInParent<HouseCtrl>();
    }

    protected override void ResetValue()
    {
        base.ResetValue();
        this.maxHP = 500;
        this.currentHP = 500;
    }

    // Chan ban nham vao nha
    public override int Deduct(int hp)
    {
        return this.currentHP;
    }

    // Quai goi ham nay khi danh nha
    public virtual int TakeEnemyHit(int hp)
    {
        return base.Deduct(hp);
    }

    protected override void onDead()
    {
        base.onDead();
        if (this.houseCtrl != null) this.houseCtrl.OnHouseDestroyed();
    }
}
