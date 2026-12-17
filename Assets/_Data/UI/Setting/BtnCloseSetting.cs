using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnCloseSetting : ButtonAbstract
{
    public virtual void CloseInventoryUI()
    {
        UISetting.Instance.Hide();
    }

    protected override void OnClick()
    {
        this.CloseInventoryUI();
    }
}
