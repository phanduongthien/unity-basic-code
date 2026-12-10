using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public abstract class DameSender : SaiMonoBehaviour
{
    [SerializeField] protected int damage = 1;
    [SerializeField] protected Rigidbody rigidbody;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRigidBody();    
    }
    protected virtual void LoadRigidBody()
    {
        if (rigidbody != null) return;
        this.rigidbody = GetComponent<Rigidbody>();
        this.rigidbody.useGravity = false;
      //  Debug.Log("LoadRigidBody" + transform.name, gameObject);
    }
    public virtual void OnTriggerEnter(Collider collider)
    {
        DameReceiver dameReceiver = collider.GetComponent<DameReceiver>();
        if (dameReceiver == null) return;
        this.Send(dameReceiver);
      //  Debug.Log("on trigger enter");
    }
    public virtual void Send(DameReceiver dameReceiver)
    {
        dameReceiver.Deduct(this.damage);
    }
}
