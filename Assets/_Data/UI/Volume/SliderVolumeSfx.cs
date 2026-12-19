using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SliderVolumeSfx : SliderAbstract
{
    protected override float GetStartValue()
    {
        return SoundManager.Instance.VolumeSfx;
    }
    protected override void OnSliderValueChanged(float value)
    {
        SoundManager.Instance.VolumeSfxUpdating(value);
    }
}
