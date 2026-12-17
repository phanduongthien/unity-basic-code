using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropDespawn : Despawn<ItemDropCtrl>
{
    // Không cộng đồ ở đây nữa: DoDespawn cũng chạy khi hết 7 giây,
    // nên trước đây đồ nằm đất hết giờ cũng tự vào túi.
    // Cộng đồ giờ nằm ở ItemDropCtrl.PickUp() (chỉ chạy khi người chơi chạm vào).
}
