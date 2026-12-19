using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextExpCount : TextAbstract
{

    protected virtual void FixedUpdate()
    {
        this.LoadGoldCount();
    }
    protected virtual void LoadGoldCount()
    {
        ItemInventory item =InventoryManager.Instance.Monies().FindItem(ItemCode.PlayerExp);
        string PlayerExp;
        if (item == null) PlayerExp = "0";
        else PlayerExp = item.itemCount.ToString();
        this.textPro.text = PlayerExp;
    }
}
