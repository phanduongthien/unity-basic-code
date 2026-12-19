using UnityEngine;

// Gan vao Slider mau nha tren Canvas
public class HouseHp : SliderHp
{
    protected override float GetValue()
    {
        if (!HouseCtrl.HasInstance || HouseCtrl.Instance.Receiver == null) return 0f;
        DameReceiver receiver = HouseCtrl.Instance.Receiver;
        return (float)receiver.CurrentHP / (float)receiver.MaxMP;
    }
}
