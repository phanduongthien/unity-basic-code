using UnityEngine;

// Don danh cua quai: danh nha va danh player. Giai doan 6 se them nhay AOE.
public class EnemyAttack : SaiMonoBehaviour
{
    [SerializeField] protected int damage = 4;
    public int Damage => damage;
    [SerializeField] protected float attackDelay = 1.5f;   // bao nhieu giay danh 1 cai
    [SerializeField] protected float attackRange = 2f;     // dung cach tuong nha bao xa thi danh
    public float AttackRange => attackRange;

    protected float attackTimer = 0f;

    protected virtual void OnEnable()
    {
        this.attackTimer = 0f;
    }

    // EnemyMoving goi moi FixedUpdate khi quai dang dung sat nha
    public virtual void AttackHouse(HouseCtrl house)
    {
        if (house == null || house.IsDestroyed) return;
        this.attackTimer += Time.fixedDeltaTime;
        if (this.attackTimer < this.attackDelay) return;
        this.attackTimer = 0f;
        house.Receiver.TakeEnemyHit(this.damage);
    }

    // EnemyMoving goi moi FixedUpdate khi quai dang dung sat player
    public virtual void AttackPlayer(PlayerDameReceiver player)
    {
        if (player == null || player.IdDead) return;
        this.attackTimer += Time.fixedDeltaTime;
        if (this.attackTimer < this.attackDelay) return;
        this.attackTimer = 0f;
        player.TakeEnemyHit(this.damage);
    }

    // WaveManager se dung de tang dame theo level
    public virtual void SetDamage(int newDamage)
    {
        this.damage = Mathf.Max(0, newDamage);
    }
}
