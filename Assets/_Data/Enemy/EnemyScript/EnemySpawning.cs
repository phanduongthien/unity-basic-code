using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawning : EnemyManagerAbstract
{
    [SerializeField] protected float spawnSpeed = 0.5f;
    [SerializeField] protected int maxSpawn = 25;
    protected List<EnemyCtrl> spawnEnemies = new List<EnemyCtrl>();
    protected override void Start()
    {
        base.Start();
        Invoke(nameof(this.Spawning), this.spawnSpeed);
    }
    protected virtual void FixedUpdate()
    {
        this.RemoveDeadOne();
    }

    protected virtual void Spawning()
    {
        Invoke(nameof(this.Spawning), this.spawnSpeed);
        this.RemoveDeadOne();
        if (this.spawnEnemies.Count >= this.maxSpawn) { return; } // dat toi da so quai CUNG LUC tren map
        EnemyCtrl prefabs = this.enemyManagerCtrl.EnemyPrefabs.GetRandom();
        EnemyCtrl newEnemy = this.enemyManagerCtrl.EnemySpawner.Spawn(prefabs, transform.position);
        newEnemy.gameObject.SetActive(true);
        this.spawnEnemies.Add(newEnemy);
       // Debug.Log("Spawning");
    }
    protected virtual void RemoveDeadOne()
    {
        // Xoa khoi list: quai da chet HOAC da bi despawn (tat di, ve pool)
        // -> cho trong list duoc giai phong -> spawn tiep vo han
        this.spawnEnemies.RemoveAll(enemy =>
            enemy == null
            || !enemy.gameObject.activeInHierarchy
            || enemy.EnemyDameReceiver.IsDead());
    }
}
