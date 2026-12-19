using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelByItem : LevelAbstract
{
    [SerializeField] protected ItemCode expItem = ItemCode.PlayerExp;

    protected override int GetCurrentExp()
    {
        ItemInventory item = InventoryManager.Instance.Items().FindItem(expItem);
        if (item == null) return 0;
        return item.itemCount;
    }

    protected override bool DeductExp(int exp)
    {
        ItemInventory item = InventoryManager.Instance.Items().FindItem(expItem);
        if (item == null || item.itemCount < exp) return false;
        item.Deduct(exp);
        return true;
    }

}
