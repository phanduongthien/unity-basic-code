using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsDropManager : SaiSingleton<ItemsDropManager>
{
    [SerializeField] protected ItemDropSpawner spawner;
    public ItemDropSpawner Spawner => spawner;
    [SerializeField] protected ItemDropPrefabs itemDropPrefabs;
    [SerializeField] protected float pushForce = 3f;   // văng ra xa bao nhiêu
    [SerializeField] protected float upForce = 1.5f;   // nảy lên cao bao nhiêu

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpawner();
        this.LoadItemDropPrefabs();
    }
    protected virtual void LoadSpawner()
    {
        if (this.spawner != null) return;
        this.spawner = GetComponent<ItemDropSpawner>();
    }
    protected virtual void LoadItemDropPrefabs()
    {
        if (this.itemDropPrefabs != null) return;
        // ItemDropPrefabs là object con của ItemsDropManager
        this.itemDropPrefabs = GetComponentInChildren<ItemDropPrefabs>(true);
    }

    public virtual void Drop(ItemCode itemCode, int dropCount, Vector3 dropPosition)
    {
        // Prefab trong ItemDropPrefabs đặt tên trùng ItemCode (vd: "Gold")
        ItemDropCtrl prefab = this.itemDropPrefabs.getByName(itemCode.ToString());
        if (prefab == null)
        {
            prefab = this.itemDropPrefabs.getByName("DefaultDrop");
        }
        
        for (int i = 0; i < dropCount; i++)
        {
            // Spawn chỉ nhận 1 tham số (prefab) và trả về ItemDropCtrl
            ItemDropCtrl item = this.spawner.Spawn(prefab);
            item.transform.position = dropPosition + Vector3.up * 0.5f; // nhấc lên để khỏi kẹt đất
            item.transform.rotation = Quaternion.identity;
            // Vàng vào túi tiền (Monies), đồ khác vào túi đồ (Items)
            InvCodeName invCodeName = itemCode == ItemCode.Gold ? InvCodeName.Currency : InvCodeName.Items;
            item.SetValue(itemCode, 1, invCodeName);
            item.gameObject.SetActive(true);

            Rigidbody rb = item.Rigidbody;
            rb.velocity = Vector3.zero;        // object lấy lại từ pool vẫn còn vận tốc cũ
            rb.angularVelocity = Vector3.zero;
  
            Vector2 r = Random.insideUnitCircle.normalized; // hướng ngẫu nhiên trên mặt đất
            Vector3 dir = new Vector3(r.x, upForce, r.y);
            rb.AddForce(dir * pushForce, ForceMode.Impulse);
        }
    }
}
