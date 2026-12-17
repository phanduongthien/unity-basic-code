using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManagerCtrl : SaiMonoBehaviour
{
    [SerializeField] protected EnemyPrefabs enemyPrefabs;
    public EnemyPrefabs EnemyPrefabs=>enemyPrefabs;
    [SerializeField] protected EnemySpawner enemySpawner;
    public EnemySpawner EnemySpawner => enemySpawner;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyEnemyPrefabs();
        this.LoadEnemyEnemySpawner();
    }
    protected virtual void LoadEnemyEnemyPrefabs()
    {
        if (this.enemyPrefabs != null) return;
        this.enemyPrefabs = transform.GetComponentInChildren<EnemyPrefabs>();
        Debug.Log(transform.name + ": LoadEnemyEnemyPrefabs", gameObject);
    }
    protected virtual void LoadEnemyEnemySpawner()
    {
        if (this.enemySpawner != null) return;
        this.enemySpawner = transform.GetComponentInChildren<EnemySpawner>();
        Debug.Log(transform.name + ": LoadEnemyEnemySpawner", gameObject);
    }

}
