using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolPrefabs<T> : SaiMonoBehaviour where T : MonoBehaviour
{
    [SerializeField] protected List<T> prefabs = new List<T>();
    protected override void Awake()
    {
        base.Awake();
        this.HidePrefabs();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyPrefabs();
    }
    protected virtual void LoadEnemyPrefabs()
    {
        // Quet tat ca object con, them cai nao con thieu (vd: Fire2 chua co trong list)
        foreach (Transform child in transform)
        {
            T enemyCtrl = child.GetComponent<T>();
            if (enemyCtrl && !this.prefabs.Contains(enemyCtrl)) this.prefabs.Add(enemyCtrl);
        }
      //  Debug.Log(transform.name + ": LoadEnemyPrefabs", gameObject);
    }
    protected virtual void HidePrefabs()
    {
        foreach (T enemyCtrl in this.prefabs)
        {
            enemyCtrl.gameObject.SetActive(false);
        }
    }
    public virtual T GetRandom()
    {
        int rand = Random.Range(0, this.prefabs.Count);
        return this.prefabs[rand];

    }
    public virtual T getByName(string prefabName)
    {
        foreach (T prefab in this.prefabs)
        {
            if (prefab.name != prefabName) continue;
            return prefab;
        }
        return null;
    }
}
