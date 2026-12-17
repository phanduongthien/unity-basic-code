using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISetting : SaiSingleton<UISetting>
{
    protected bool isShow = true;
    public bool IsShow => isShow; // public de HideMouse doc duoc

    [SerializeField] protected Transform showHide;

    protected override void Start()
    {
        base.Start();
        this.Hide();
    }

    protected virtual void LateUpdate()
    {
        this.HotkeyToogleSetting();
    }

    protected virtual void HotkeyToogleSetting()
    {
        if (InputHotkeys.Instance.IsToogleSettingUI) this.Toggle();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadShowHide();
    }

    protected virtual void LoadShowHide()
    {
        if (this.showHide != null) return;
        this.showHide = transform.Find("ShowHide");
        Debug.Log(transform.name + ": LoadShowHide", gameObject);
    }

    public virtual void Show()
    {
        this.isShow = true;
        this.showHide.gameObject.SetActive(this.isShow);
    }

    public virtual void Hide()
    {
        this.showHide.gameObject.SetActive(false);
        this.isShow = false;
    }

    public virtual void Toggle()
    {
        if (this.isShow) this.Hide();
        else this.Show();
    }

}
