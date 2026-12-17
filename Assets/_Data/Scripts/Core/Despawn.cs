using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Despawn<T> : DespawnBase where T:PoolObj
{
    [SerializeField] protected T parent;
    [SerializeField] protected Spawner<T> spawner;
    [SerializeField] protected float timeLife = 7f;
    [SerializeField] protected bool isDespawnByTime=true;
    [SerializeField] protected float currentTime = 7f;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadParent();
        this.LoadSpawner();
    }
    protected virtual void LoadSpawner()
    {
        if (this.spawner != null) return;
        this.spawner = GameObject.FindAnyObjectByType<Spawner<T>>();
        Debug.Log(transform.name + "LoadParent", gameObject);
    }
    protected virtual void LoadParent()
    {
        if (this.parent != null) return;
        this.parent = transform.parent.GetComponent<T>();
        Debug.Log(transform.name + "LoadParent", gameObject);
    }
    protected virtual void FixedUpdate()
    {
        this.DeSpawnChecking();
    }
    protected virtual void DeSpawnChecking()
    {
        if(!this.isDespawnByTime) return; 
        this.currentTime -= Time.fixedDeltaTime;
        if (this.currentTime > 0) return;
        this.DoDespawn();   
        this.currentTime = this.timeLife;
    }
    public virtual void SetTimeLife(float timeLife)
    {
        this.timeLife = timeLife;
        this.currentTime = timeLife;
    }
    public override void DoDespawn()
    {
        this.spawner.Despawn(this.parent);
    }
}
