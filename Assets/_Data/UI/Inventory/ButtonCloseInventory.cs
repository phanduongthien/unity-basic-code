using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonCloseInventory : ButtonAbstract
{
    public virtual void CloseInventoryUI()
    {
        InventoryUI.Instance.Hide();
    }
    protected override void OnClick()
    {
        this.CloseInventoryUI();
    }

}
