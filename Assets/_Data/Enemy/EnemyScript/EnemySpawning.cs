using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawning : EnemyManagerAbstract
{
    [SerializeField] protected int spawnSpeed = 1;
    [SerializeField] protected int maxSpawn = 10;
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
        if (this.spawnEnemies.Count > this.maxSpawn) { return; }
        EnemyCtrl prefabs = this.enemyManagerCtrl.EnemyPrefabs.GetRandom();
        EnemyCtrl newEnemy = this.enemyManagerCtrl.EnemySpawner.Spawn(prefabs, transform.position);
        newEnemy.gameObject.SetActive(true);
        this.spawnEnemies.Add(newEnemy);
       // Debug.Log("Spawning");
    }
    protected virtual void RemoveDeadOne()
    {
        foreach (EnemyCtrl enemy in this.spawnEnemies)
        {
            if (enemy.EnemyDameReceiver.IsDead()) { 
            this.spawnEnemies.Remove(enemy);
                return;
            }

        }
    }
}
