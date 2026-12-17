using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public abstract class SliderAbstract : SaiMonoBehaviour
{
    [SerializeField] protected Slider slider;
    protected override void Start()
    {
        base.Start();
        // Lay gia tri that (vd: am luong trong SoundManager) dat len thanh truoc.
        // SetValueWithoutNotify: doi so tren thanh ma KHONG goi OnSliderValueChanged
        this.slider.SetValueWithoutNotify(this.GetStartValue());
        this.slider.onValueChanged.AddListener(OnSliderValueChanged);
    }
    // Lop con override de bao thanh nen bat dau o so may. Mac dinh giu nguyen.
    protected virtual float GetStartValue()
    {
        return this.slider.value;
    }
    protected virtual void OnSliderValueChanged(float value)
    {
        //
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlider();
    }
    protected virtual void LoadSlider()
    {
        if (this.slider!=null)return;
        this.slider = GetComponent<Slider>();
    }
}
