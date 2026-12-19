using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Sinh quai theo dot (level).
// Moi level: so quai = baseCount + countPerLevel x level (L1: 9, L2: 12, L3: 15...).
// Giet het dot -> nghi restTime giay -> len level -> dot moi dong hon, trau hon, danh dau hon.
public class EnemySpawning : EnemyManagerAbstract
{
    [SerializeField] protected float spawnSpeed = 0.5f;   // bao nhieu giay sinh 1 con
    [SerializeField] protected int maxSpawn = 70;         // toi da bao nhieu con CUNG LUC tren map
    [SerializeField] protected float spawnSpeedPerLevel = 0.1f;//level sau toc do spawn nhanh hon
    [Header("Cho sinh quai (toa do the gioi)")]
    [SerializeField] protected bool useSpawnPosition = true;   // tat di thi sinh tai vi tri object EnemySpawning
    [SerializeField] protected Vector3 spawnPosition = new Vector3(-7.5f, 0f, -86.2f);

    [Header("Dot quai theo level")]
    [SerializeField] protected int baseCount = 25;
    [SerializeField] protected int countPerLevel = 20;
    [SerializeField] protected float restTime = 5f;       // nghi giua 2 dot (sau nay mo shop o day)

    [Header("Quai manh dan theo level")]
    [SerializeField] protected int baseHP = 25;
    [SerializeField] protected float hpPerLevel = 0.30f;      // +30% mau moi level
    [SerializeField] protected int baseDamage = 4;
    [SerializeField] protected float damagePerLevel = 0.2f;  // +20% dame moi level

    [Header("Dang chay (chi de xem)")]
    [SerializeField] protected int toSpawn = 0;           // con bao nhieu con chua sinh trong dot nay
    [SerializeField] protected bool isWaveRunning = false;

    public int ToSpawn => toSpawn;
    public int AliveCount => spawnEnemies.Count;
    public int RemainingEnemies => toSpawn + spawnEnemies.Count;
    public bool IsWaveRunning => isWaveRunning;
    public int CurrentLevel => GameManager.HasInstance ? GameManager.Instance.Level : 1;

    protected List<EnemyCtrl> spawnEnemies = new List<EnemyCtrl>();

    protected override void Start()
    {
        base.Start();
        this.StartWave();
        Invoke(nameof(this.Spawning), this.spawnSpeed);
    }

    protected virtual void FixedUpdate()
    {
        this.RemoveDeadOne();
    }

    public virtual int GetEnemyCount(int level)
    {
        return this.baseCount + this.countPerLevel * level;
    }

    // Level cang cao sinh cang nhanh: L1 = spawnSpeed, moi level bot spawnSpeedPerLevel giay (nhanh nhat 0.1 giay)
    public virtual float GetSpawnDelay(int level)
    {
        return Mathf.Max(0.1f, this.spawnSpeed - this.spawnSpeedPerLevel * (level - 1));
    }

    public virtual Vector3 GetSpawnPosition()
    {
        return this.useSpawnPosition ? this.spawnPosition : transform.position;
    }

    // Ve qua cau do o cho sinh quai trong cua so Scene
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.GetSpawnPosition(), 1.5f);
    }

    public virtual void StartWave()
    {
        int level = this.CurrentLevel;
        this.toSpawn = this.GetEnemyCount(level);
        this.isWaveRunning = true;

        if (GameManager.HasInstance)
        {
            bool isBoss = GameManager.Instance.IsBossLevel(level);
            GameManager.Instance.SetState(isBoss ? GameState.BossWave : GameState.Wave);
        }
        Debug.Log("Bat dau level " + level + ": " + this.toSpawn + " quai", gameObject);
    }

    protected virtual void Spawning()
    {
        Invoke(nameof(this.Spawning), this.GetSpawnDelay(this.CurrentLevel));
        this.RemoveDeadOne();

        if (GameManager.HasInstance && GameManager.Instance.IsGameOver) return;
        if (!this.isWaveRunning) return;

        if (this.toSpawn <= 0)
        {
            // Da sinh du, cho giet het con cuoi cung
            if (this.spawnEnemies.Count == 0) this.WaveCleared();
            return;
        }

        if (this.spawnEnemies.Count >= this.maxSpawn) return;

        EnemyCtrl prefabs = this.enemyManagerCtrl.EnemyPrefabs.GetRandom();
        EnemyCtrl newEnemy = this.enemyManagerCtrl.EnemySpawner.Spawn(prefabs, this.GetSpawnPosition());
        newEnemy.gameObject.SetActive(true);
        this.ApplyLevel(newEnemy, this.CurrentLevel);
        this.spawnEnemies.Add(newEnemy);
        this.toSpawn--;
    }

    protected virtual void WaveCleared()
    {
        this.isWaveRunning = false;
        Debug.Log("Xong level " + this.CurrentLevel + ", nghi " + this.restTime + " giay", gameObject);
        if (GameManager.HasInstance)
        {
            GameManager.Instance.SetState(GameState.Shop);
            GameManager.Instance.NextLevel();
        }
        Invoke(nameof(this.StartWave), this.restTime);
    }

    // Quai lay tu pool co the con mau cua level truoc -> dat lai theo level hien tai
    protected virtual void ApplyLevel(EnemyCtrl enemy, int level)
    {
        int hp = Mathf.RoundToInt(this.baseHP * (1f + this.hpPerLevel * (level - 1)));
        enemy.EnemyDameReceiver.SetMaxHP(hp);

        int damage = Mathf.RoundToInt(this.baseDamage * (1f + this.damagePerLevel * (level - 1)));
        if (enemy.EnemyAttack != null) enemy.EnemyAttack.SetDamage(damage);
    }

    protected virtual void RemoveDeadOne()
    {
        // Xoa khoi list: quai da chet HOAC da bi despawn (tat di, ve pool)
        this.spawnEnemies.RemoveAll(enemy =>
            enemy == null
            || !enemy.gameObject.activeInHierarchy
            || enemy.EnemyDameReceiver.IsDead());
    }
}
