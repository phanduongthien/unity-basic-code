using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLevelCount : TextAbstract
{
    protected virtual void FixedUpdate()
    {
        this.LoadCount();
    }
    protected virtual void LoadCount()
    {
        this.textPro.text = PlayerCtrl.Instance.Level.CurrentLevel.ToString();
    }
}
