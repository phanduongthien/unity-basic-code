using UnityEngine;

// Gan vao object Nha. Quai di het duong se di toi day danh nha.
public class HouseCtrl : SaiSingleton<HouseCtrl>
{
    [SerializeField] protected HouseDameReceiver receiver;
    public HouseDameReceiver Receiver => receiver;

    [SerializeField] protected Collider houseCollider;

    public bool IsDestroyed => this.receiver == null || this.receiver.IdDead;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadReceiver();
        this.LoadCollider();
    }

    protected virtual void LoadReceiver()
    {
        if (this.receiver != null) return;
        this.receiver = GetComponentInChildren<HouseDameReceiver>();
        if (this.receiver == null) Debug.LogError(transform.name + ": thieu HouseDameReceiver", gameObject);
    }

    protected virtual void LoadCollider()
    {
        if (this.houseCollider != null) return;
        if (this.receiver != null) this.houseCollider = this.receiver.GetComponent<Collider>();
        if (this.houseCollider == null) this.houseCollider = GetComponentInChildren<Collider>();
        if (this.houseCollider == null) Debug.LogError(transform.name + ": Nha can 1 BoxCollider", gameObject);
    }

    // Diem tren tuong nha gan quai nhat. Collider phai la Box/Sphere/Capsule (hoac Mesh tick Convex)
    public virtual Vector3 ClosestPoint(Vector3 from)
    {
        if (this.houseCollider == null) return transform.position;
        return this.houseCollider.ClosestPoint(from);
    }

    // HouseDameReceiver goi khi het mau
    public virtual void OnHouseDestroyed()
    {
        Debug.Log(transform.name + ": Nha da sap!", gameObject);
        if (GameManager.HasInstance) GameManager.Instance.TriggerGameOver();
    }
}
