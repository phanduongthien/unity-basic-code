using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : SaiMonoBehaviour
{
    [SerializeField]protected List<WeaponAbstract> weapons = new List<WeaponAbstract>();

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadWeapons();
    }
    protected virtual void LoadWeapons()
    {
        if (this.weapons.Count > 0)
        {
            return;
        }
        foreach (Transform child in transform)
        {
            WeaponAbstract weapon = child.GetComponent<WeaponAbstract>();
            if (weapon == null)
            {
                  continue;
            }
            this.weapons.Add(weapon);
        }
    }
    public virtual WeaponAbstract GetCurrentPoint()
    {
        if (this.weapons.Count == 0)
        {
            Debug.LogError(transform.name + ": Chua co weapon nao trong list", gameObject);
            return null;
        }
        return this.weapons[0];
    }
}
