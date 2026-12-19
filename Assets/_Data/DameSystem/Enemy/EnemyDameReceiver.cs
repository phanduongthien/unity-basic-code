using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(CapsuleCollider))]
public class EnemyDameReceiver : DameReceiver
{
    [SerializeField] protected CapsuleCollider capsuleCollider;
    [SerializeField] protected EnemyCtrl enemyCtrl;
    public EnemyCtrl EnemyCtrl => enemyCtrl;
    protected override void LoadComponents()
    {
       base.LoadComponents();
        this.LoadCapsuleCollider();
        this.LoadEnemyCtrl();
    }
    protected virtual void LoadEnemyCtrl()
    {
        if (enemyCtrl != null) return;
        this.enemyCtrl = transform.GetComponentInParent<EnemyCtrl>();
        Debug.Log("LoadEnemyCtrl" + transform.name, gameObject);
    }
    protected virtual void LoadCapsuleCollider()
    {
        if (capsuleCollider != null) return;
        this.capsuleCollider = GetComponent<CapsuleCollider>();
        this.capsuleCollider.radius = 0.4f;
        this.capsuleCollider.height = 1.8f;
        // Cách 1: Thay đổi trục y thông qua biến tạm Vector3 (Khuyên dùng)
        Vector3 currentCenter = this.capsuleCollider.center;
        currentCenter.y = 1f;
        this.capsuleCollider.center = currentCenter;

        // Hoặc Cách 2: Gán trực tiếp một Vector3 mới (giữ nguyên x, z cũ hoặc đưa về 0)
        // this.capsuleCollider.center = new Vector3(this.capsuleCollider.center.x, 1f,
        // this.capsuleCollider.center.z);
      //  Debug.Log("LoadSphereCollider" + transform.name, gameObject);
    }
    protected override void onDead()
    {
        base.onDead();
        this.enemyCtrl.Animator.SetBool("isDead", this.isDead);
        this.capsuleCollider.enabled = false;
        this.RewardOnDead();
        Invoke(nameof(this.Disappear), 4f);
    }
    protected override void onHurt()
    {
        base.onHurt();
        this.enemyCtrl.Animator.SetTrigger("isHurt");
    }
    protected virtual void Disappear()
    {
        this.enemyCtrl.Despawn.DoDespawn();
    }
    protected override void OnReborn()
    {
        base.OnReborn(); 
        this.capsuleCollider.enabled=true;
    }
    protected virtual void RewardOnDead()
    {
        //ItemInventory item = new();
        //item.itemProfile = InventoryManager.Instance.GetProfileByCode(ItemCode.Gold);
        //item.itemCount = 1;
        //InventoryManager.Instance.Monies().AddItem(item);
        int Gold = Random.Range(1, 10);
        int Wand= Random.Range(1, 2);
        ItemsDropManager.Instance.Drop(ItemCode.Gold, Gold, transform.position);
        ItemsDropManager.Instance.Drop(ItemCode.Wand, Wand, transform.position);
        // Tên ItemCode phải trùng tên prefab trong ItemDropPrefabs ("WandEnergy")
        int WandEnergy = Random.Range(1, 3); // 1 hoặc 2 (số 3 không được tính)
        ItemsDropManager.Instance.Drop(ItemCode.WandEnergy, WandEnergy, transform.position);
        this.AddPlayerExp();
    }
    [SerializeField] protected int expReward = 2;
    // Cong Exp thang vao tui Monies (cho voi TextExpCount va PlayerLevel dang doc)
    protected virtual void AddPlayerExp()
    {
        ItemProfileSO expProfile = InventoryManager.Instance.GetProfileByCode(ItemCode.PlayerExp);
        if (expProfile == null)
        {
            Debug.LogWarning("Chua co ItemProfile PlayerExp trong Resources", gameObject);
            return;
        }
        ItemInventory exp = new ItemInventory(expProfile, this.expReward);
        InventoryManager.Instance.Monies().AddItem(exp);
    }
}
