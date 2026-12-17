using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Noi duy nhat doc phim tat (hotkey). Cac script khac chi hoi "frame nay co bam khong?"
public class InputHotkeys : SaiSingleton<InputHotkeys>
{
    [SerializeField] protected KeyCode inventoryKey = KeyCode.Tab;    // doi phim trong Inspector neu muon
    [SerializeField] protected KeyCode settingKey = KeyCode.Escape;

    protected bool isToogleInventoryUI = false;
    public bool IsToogleInventoryUI => isToogleInventoryUI;

    protected bool isToogleSettingUI = false;
    public bool IsToogleSettingUI => isToogleSettingUI;

    protected virtual void Update()
    {
        this.OpenInventory();
        this.OpenSetting();
    }

    protected virtual void OpenInventory()
    {
        // GetKeyDown: chi true dung 1 frame luc vua an phim xuong
        this.isToogleInventoryUI = Input.GetKeyDown(this.inventoryKey);
    }

    protected virtual void OpenSetting()
    {
        this.isToogleSettingUI = Input.GetKeyDown(this.settingKey);
    }
}
