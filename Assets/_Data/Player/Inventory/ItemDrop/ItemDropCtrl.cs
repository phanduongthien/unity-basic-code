using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropCtrl : PoolObj
{
    [SerializeField] protected Rigidbody _rigi;
    protected InvCodeName invCodeName = InvCodeName.Items;

    protected ItemCode itemCode;
    protected int itemCount = 1;
    public Rigidbody Rigidbody
    {
        get
        {
            this.LoadRigidbody();
            return this._rigi;
        }
    }
    public virtual void SetValue(ItemCode itemCode,int itemCount)
    {
        this.itemCode = itemCode;
        this.itemCount = itemCount;
    }
    public virtual void SetValue(ItemCode itemCode, int itemCount,InvCodeName invCodeName)
    {
        this.itemCode = itemCode;
        this.itemCount = itemCount;
        this.invCodeName = invCodeName;
    }
    public override string GetName()
    {
        return "item drop";
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRigidbody();
    }
    protected virtual void LoadRigidbody()
    {
        if (this._rigi != null) return;
        this._rigi = GetComponent<Rigidbody>();
        // Chưa gắn Rigidbody thì tự thêm, để vàng có trọng lực và bị đẩy được
        if (this._rigi == null) this._rigi = gameObject.AddComponent<Rigidbody>();
    }

}
