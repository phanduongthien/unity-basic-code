using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryUI : SaiSingleton<InventoryUI>
{
    protected bool isShow = true;
    public bool IsShow => isShow;
    [SerializeField] protected Transform showHide;
    
    [SerializeField] protected BtnItemInventory defaultItemInventoryUI;
    [SerializeField] protected List<BtnItemInventory> btnItems=new();
    protected virtual void FixedUpdate()
    {
        this.ItemUpdating();
    }
    protected override void Start()
    {
        base.Start();
        this.Hide(); // vao game thi tui do dong, bam Tab moi mo
        this.HideDefaultItemInventory();
    }
    protected virtual void LateUpdate()
    {
        this.HotKeyToogleInventory();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBtnItemInventory();
        this.LoadShowHIde();
    }
    protected virtual void LoadShowHIde()
    {
        if (showHide != null) return;
        this.showHide = transform.Find("ShowHide");
    }
    protected virtual void LoadBtnItemInventory()
    {
        if (defaultItemInventoryUI != null) return;
        // true = tim ca object con dang bi tat (inactive)
        this.defaultItemInventoryUI = GetComponentInChildren<BtnItemInventory>(true);
        if (this.defaultItemInventoryUI == null)
            Debug.LogWarning(transform.name + ": khong tim thay BtnItemInventory trong con. Hay gan script BtnItemInventory vao object BtnItemInventory!", gameObject);
    }
    public virtual void Show()
    {
        this.isShow = true;
        this.showHide.gameObject.SetActive(this.isShow);
    }
    public virtual void Hide()
    {
        this.isShow = false;
        this.showHide.gameObject.SetActive(this.isShow);
    }
    public virtual void Toggle()
    {
        if (this.isShow) this.Hide();
        else this.Show();
    }
    public virtual void HideDefaultItemInventory()
    {
        if (this.defaultItemInventoryUI == null) return;
        this.defaultItemInventoryUI.gameObject.SetActive(false);
    }
    public virtual void ItemUpdating()
    {
        if(this.isShow==false) return;
        if (this.defaultItemInventoryUI == null) return;
        InventoryCtrl itemInvCtrl = InventoryManager.Instance.Items();
        foreach (ItemInventory itemInventory in itemInvCtrl.Items)
        {
            BtnItemInventory newBtnItem = this.GetExistItem(itemInventory);
            if (newBtnItem == null)
            {
                 newBtnItem = Instantiate(this.defaultItemInventoryUI);
                newBtnItem.transform.SetParent(this.defaultItemInventoryUI.transform.parent, false);
                newBtnItem.SetItem(itemInventory);
                newBtnItem.gameObject.SetActive(true);
                newBtnItem.name=itemInventory.itemName+"-"+itemInventory.itemId;
                this.btnItems.Add(newBtnItem);
            }
           
        }
    }
    protected virtual BtnItemInventory GetExistItem(ItemInventory item)
    {
        foreach(BtnItemInventory btnItemInventory in this.btnItems)
        {
            if(btnItemInventory.ItemInventory.itemId==item.itemId)return btnItemInventory;
        }
        return null;
    }
    protected virtual void HotKeyToogleInventory()
    {
        if (InputHotkeys.Instance.IsToogleInventoryUI) this.Toggle();
    }
}
