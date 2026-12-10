using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class TextAbstract : SaiMonoBehaviour
{
    [SerializeField] protected TextMeshProUGUI textPro;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTextPro();
    }
    protected virtual void LoadTextPro()
    {
        if (textPro != null) return;
        this.textPro = transform.GetComponent<TextMeshProUGUI>();
    }

}
