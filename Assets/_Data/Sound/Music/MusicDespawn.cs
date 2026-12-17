using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicDespawn : Despawn<SoundCtrl>
{
    protected override void ResetValue()
    {
        base.ResetValue();
        this.isDespawnByTime = false;
    }
}
