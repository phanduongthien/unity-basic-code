using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Spawner<T> : SaiMonoBehaviour where T:PoolObj
{
    [SerializeField] protected int spawnCount = 0;
    [SerializeField] protected Transform poolHolder;
    [SerializeField] protected List<T> inPoolObjs;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPoolHolder();
    }

    protected virtual void LoadPoolHolder()
    {
        if (this.poolHolder != null) return;
        this.poolHolder = transform.Find("PoolHolder");
        if (this.poolHolder == null)
        {
            this.poolHolder = new GameObject("PoolHolder").transform;
            this.poolHolder.parent = transform;
        }
    }

    public virtual T Spawn(T prefab)
    {
        T newObject = this.GetObjFrompool(prefab);
        if (newObject==null)
        {
            newObject = Instantiate(prefab);
            this.spawnCount++;
            this.UpdateName(prefab.transform, newObject.transform);
        }
        if (this.poolHolder!=null)
        {
            newObject.transform.parent=this.poolHolder.transform;
        }
        return newObject;
    }
    protected virtual void UpdateName(Transform prefab,Transform newObject)
    {
        newObject.name = prefab.name+"_"+spawnCount;
    }
    public virtual T Spawn(T prefab, Vector3 position)
    {
        T newBullet = Spawn(prefab);
        newBullet.transform.position = position;
       
        return newBullet;
    }
    public virtual void Despawn(Transform obj)
    {
         Destroy(obj.gameObject);
       
    }
    public virtual void Despawn(T obj)
    {
        if(obj is MonoBehaviour monoBehaviour)
        {
            monoBehaviour.gameObject.SetActive(false);
            this.AddObjectToPool(obj);
        }
      
    }
    protected virtual void AddObjectToPool(T obj)
    {
        this.inPoolObjs.Add(obj);
    }
    protected virtual T GetObjFrompool(T prefab)
    {
       foreach(T inPoolobj in this.inPoolObjs)
        {
            if (prefab.GetName() == inPoolobj.GetName())
            {
                this.RemoveObjectFromPool(inPoolobj);
                return inPoolobj;
            }
        }
        return null;
    }
    protected virtual void RemoveObjectFromPool(T obj)
    {
        this.inPoolObjs.Remove(obj);
    }
}
