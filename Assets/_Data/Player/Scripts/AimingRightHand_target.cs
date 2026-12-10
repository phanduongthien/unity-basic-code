using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingRightHand_target : SaiMonoBehaviour
{
    protected override void ResetValue()
    {
        base.ResetValue();
        transform.localPosition = new Vector3(-36.614f, 1.697f, -5.161f);
        transform.localRotation = Quaternion.Euler(30.593f, -90.134f, -57.381f);
    }
}
