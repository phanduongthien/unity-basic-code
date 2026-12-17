using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MusicCtrl : SoundCtrl
{
    protected override void ResetValue()
    {
        base.ResetValue();
        this.audioSource.loop = true;
    }

    protected override void LoadAudioSource()
    {
        base.LoadAudioSource();
        // Nhac nen luon lap lai (ResetValue chi chay khi Add Component/Reset nen khong du)
        if (this.audioSource == null) return;
        this.audioSource.loop = true;
        // Priority 0 = uu tien cao nhat: ban nhieu SFX cung luc thi Unity khong cat mat nhac nen
        this.audioSource.priority = 0;
    }
}
