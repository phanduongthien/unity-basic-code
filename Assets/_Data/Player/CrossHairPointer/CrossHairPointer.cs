using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossHairPointer : MonoBehaviour
{
    protected float maxDistance = 100f;
    protected Collider hitObj;
    [SerializeField] LayerMask layerMask = -1;
    [SerializeField] protected Transform owner; // object Player, de bo qua collider cua chinh nhan vat

    protected virtual void Awake()
    {
        if (this.owner != null) return;
        PlayerCtrl playerCtrl = GetComponentInParent<PlayerCtrl>();
        // CrossHairPointer da duoc keo ra ngoai Player (de Animation Rigging khong bao loi)
        if (playerCtrl == null) playerCtrl = FindAnyObjectByType<PlayerCtrl>();
        if (playerCtrl != null) this.owner = playerCtrl.transform;
    }

    protected virtual void Update()
    {
        this.Pointing();
    }

    protected virtual void Pointing()
    {
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = Camera.main.ScreenPointToRay(screenCenter);

        // Ban tia xuyen qua tat ca, sap xep tu gan toi xa
        RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, layerMask, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (this.IsIgnored(hit.collider)) continue;
            transform.position = hit.point;
            this.hitObj = hit.collider;
            return;
        }

        // Khong trung gi (nhin len troi) -> dat diem ngam o xa phia truoc
        transform.position = ray.GetPoint(maxDistance);
        this.hitObj = null;
    }

    protected virtual bool IsIgnored(Collider col)
    {
        // 1. Collider cua chinh nhan vat (luc camera sat vai, tia ban trung vai/lung)
        if (this.owner != null && col.transform.IsChildOf(this.owner)) return true;
        // 2. Trigger khong nhan dame (vien dan, vung nhat item...) thi xuyen qua
        if (col.isTrigger && col.GetComponent<DameReceiver>() == null) return true;
        return false;
    }
}
