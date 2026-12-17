using System.Collections;
using com.cyborgAssets.inspectorButtonPro;
using System.Collections.Generic;
using UnityEngine;

public class InventoryTester : SaiMonoBehaviour
{
    [ProButton]
    protected virtual void AddTestItems(ItemCode itemCode,int count)
    {
        InventoryCtrl items = InventoryManager.Instance.GetByName(InvCodeName.Items);
        for (int i = 0; i < count; i++)
        {
            ItemInventory wand = new();
            wand.itemProfile = InventoryManager.Instance.GetProfileByCode(itemCode);
            wand.itemName = wand.itemProfile.itemName;
            wand.itemCount = 1;
            items.AddItem(wand);
        }
    }
    [ProButton]
    protected virtual void RemoveTestItems(ItemCode itemCode, int count)
    {
        InventoryCtrl items = InventoryManager.Instance.GetByName(InvCodeName.Items);
        for (int i = 0; i < count; i++)
        {
            ItemInventory wand = new();
            wand.itemProfile = InventoryManager.Instance.GetProfileByCode(itemCode);
            wand.itemName = wand.itemProfile.itemName;
            wand.itemCount = 1;
            items.RemoveItem(wand);
        }
    }

    [ProButton]
    protected virtual void AddTestGold(int count)
    {
        InventoryCtrl inventoryCtrl = InventoryManager.Instance.GetByName(InvCodeName.Currency);
        ItemInventory gold = new();
        gold.itemId = UnityEngine.Random.Range(0, 999999999);
        gold.itemProfile = InventoryManager.Instance.GetProfileByCode(ItemCode.Gold);
        gold.itemName = gold.itemProfile.itemName;
        gold.itemCount = count;
        inventoryCtrl.AddItem(gold);   
    }
    [ProButton]
    protected virtual void RemoveTestGold(int count)
    {
        InventoryCtrl inventoryCtrl = InventoryManager.Instance.GetByName(InvCodeName.Currency);
        ItemInventory gold = new();
        gold.itemId = UnityEngine.Random.Range(0, 999999999);
        gold.itemProfile = InventoryManager.Instance.GetProfileByCode(ItemCode.Gold);
        gold.itemName = gold.itemProfile.itemName;
        gold.itemCount = count;
        inventoryCtrl.RemoveItem(gold);
    }


}
