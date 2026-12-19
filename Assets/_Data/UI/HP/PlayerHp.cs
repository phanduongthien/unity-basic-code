using UnityEngine;

// Gan vao Slider mau player tren Canvas
public class PlayerHp : SliderHp
{
    protected override float GetValue()
    {
        if (!PlayerCtrl.HasInstance || PlayerCtrl.Instance.DameReceiver == null) return 0f;
        DameReceiver receiver = PlayerCtrl.Instance.DameReceiver;
        return (float)receiver.CurrentHP / (float)receiver.MaxMP;
    }
}
