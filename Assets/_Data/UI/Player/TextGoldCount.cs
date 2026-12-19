using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextGoldCount : TextAbstract
{

    protected virtual void FixedUpdate()
    {
        this.LoadGoldCount();
    }
    protected virtual void LoadGoldCount()
    {
        ItemInventory item =InventoryManager.Instance.Monies().FindItem(ItemCode.Gold);
        string goldCOunt;
        if (item == null) goldCOunt = "0";
        else goldCOunt = item.itemCount.ToString();
        this.textPro.text = goldCOunt;
    }
}
