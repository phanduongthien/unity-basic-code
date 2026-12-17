using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropCtrl : PoolObj
{
    [SerializeField] protected Rigidbody _rigi;
    public Rigidbody Rigidbody => _rigi;
    protected InvCodeName invCodeName = InvCodeName.Items;
    public InvCodeName InvCodeName => invCodeName;
    protected ItemCode itemCode;
    public ItemCode ItemCode => itemCode;
    protected int itemCount = 1;
    public int ItemCount => itemCount;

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
        // Pool dùng tên này để biết object nào là loại nào.
        // Prefab tên "Gold", bản copy tên "Gold_5" -> cả hai đều trả về "Gold".
        // Trước đây trả về "item drop" cho mọi loại, nên Spawn(Wand) lấy nhầm cục Gold trong pool.
        return this.name.Split('_')[0];
    }
    // Gọi khi người chơi chạm vào item: cộng vào túi rồi despawn
    public virtual void PickUp()
    {
        ItemProfileSO profile = InventoryManager.Instance.GetProfileByCode(this.itemCode);
        if (profile == null)
        {
            // Thiếu file ItemProfile (.asset) trong Resources/ItemProfile cho itemCode này
            Debug.LogWarning("Chua co ItemProfile cho " + this.itemCode + ", khong cong vao tui duoc", gameObject);
        }
        else
        {
            ItemInventory item = new();
            item.itemProfile = profile;
            item.itemCount = this.itemCount;
            InventoryManager.Instance.GetByName(this.invCodeName).AddItem(item);
        }
        this.despawn.DoDespawn();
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
