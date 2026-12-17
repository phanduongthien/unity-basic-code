using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemProfile", menuName = "ScriptableObjects/ItemProfile", order =1)]
public class ItemProfileSO : ScriptableObject
{
    public ItemCode itemCode;
    public InvCodeName invCodeName;
    public string itemName;
    public bool isStackable = false;
}
