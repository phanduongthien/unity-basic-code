using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class ItemInventory
{
    public int itemId;
    public ItemProfileSO itemProfile;
    
    public int itemCount;
    [SerializeField] public string itemName;
    public ItemInventory(ItemProfileSO itemProfile, int itemCount)
    {
        this.itemProfile = itemProfile;
        this.itemCount = itemCount;
        this.itemName = this.itemProfile.itemName;
    }
    public virtual void SetName(string name)
    {
        this.itemName = name;
    }
    public virtual void SetID(int id)
    {
        this.itemId = id;
    }
    public ItemInventory() { }
    public virtual string GetItemName()
    {
        if (this.itemName == null || this.itemName == "") return this.itemProfile.itemName;
        return this.itemName;
    }
    public virtual bool Deduct(int number)
    {
        if (this.itemCount < number) return false;
        this.itemCount -= number;
        return true;
    }
}
