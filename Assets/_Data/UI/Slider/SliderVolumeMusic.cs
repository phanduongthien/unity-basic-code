using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SliderVolumeMusic : SliderAbstract
{
    protected override float GetStartValue()
    {
        return SoundManager.Instance.VolumeMusic;
    }
    protected override void OnSliderValueChanged(float value)
    {
        SoundManager.Instance.VolumeMusicUpdating(value);
    }
}
