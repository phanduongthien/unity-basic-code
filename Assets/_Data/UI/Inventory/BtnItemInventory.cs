using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BtnItemInventory : ButtonAbstract
{
    [SerializeField] protected TextMeshProUGUI textItemName;
    [SerializeField] protected TextMeshProUGUI textItemCount;
    protected ItemInventory itemInventory;
    public ItemInventory ItemInventory => itemInventory;
    protected virtual void FixedUpdate()
    {
        this.ItemUpdating();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadItemText();
        this.LoadItemCount();
    }
    protected virtual void LoadItemText()
    {
        if (textItemName != null) return;
        this.textItemName = transform.Find("ItemName").GetComponent<TextMeshProUGUI>();
    }
    protected virtual void LoadItemCount()
    {
        if (textItemCount != null) return;
        this.textItemCount = transform.Find("ItemCount").GetComponent<TextMeshProUGUI>();
    }
    public virtual void SetItem(ItemInventory itemInventory)
    {
        this.itemInventory = itemInventory;
    }

    protected override void Onclick()
    {
            
    }
    protected virtual void ItemUpdating()
    {
        this.textItemName.text = this.itemInventory.itemName;
        this.textItemCount.text = this.itemInventory.itemCount.ToString();
        if (this.itemInventory.itemCount == 0)
        {   
            Destroy(this.gameObject);
        }

    }

  
}
