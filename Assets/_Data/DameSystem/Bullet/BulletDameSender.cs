using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class BulletDameSender : DameSender
{
    [SerializeField] protected SphereCollider sphereCollider;
    [SerializeField] protected BulletCtrl bullerCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRigidBody();
        this.LoadSphereCollider();
        this.LoadBulletCtrl();
    }
    protected virtual void LoadBulletCtrl()
    {
        if (bullerCtrl != null) return;
     //   this.bullerCtrl = transform.parent.GetComponent<BulletCtrl>();
        this.bullerCtrl = GetComponentInParent<BulletCtrl>();
        Debug.Log("LoadBulletCtrl" + transform.name, gameObject);
    }
    protected virtual void LoadSphereCollider()
    {
        if (sphereCollider != null) return;
        this.sphereCollider = GetComponent<SphereCollider>();
        this.sphereCollider.radius = 0.05f;
        this.sphereCollider.isTrigger = true;
        Debug.Log("LoadSphereCollider" + transform.name, gameObject);
    }
    public override void Send(DameReceiver dameReceiver)
    {
        base.Send(dameReceiver);
        this.bullerCtrl.Bullet.Despawn.DoDespawn();
    }


  }

