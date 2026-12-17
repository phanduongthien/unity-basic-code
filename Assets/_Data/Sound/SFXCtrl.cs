using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SFXCtrl : SoundCtrl
{
    protected override void LoadDespawn()
    {
        base.LoadDespawn();
        if (this.despawn != null) return;
        // Chua co object con "Despawn" thi tu tao: phat xong tieng thi tra ve pool,
        // khong thi moi phat ban lai tao them 1 object moi mai mai
        GameObject despawnObj = new GameObject("Despawn");
        despawnObj.transform.SetParent(transform, false);
        SoundDespawn soundDespawn = despawnObj.AddComponent<SoundDespawn>();
        float timeLife = 2f;
        if (this.audioSource != null && this.audioSource.clip != null) timeLife = this.audioSource.clip.length;
        soundDespawn.SetTimeLife(timeLife);
        this.despawn = soundDespawn;
    }
}
