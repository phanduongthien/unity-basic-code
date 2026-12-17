using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtPlayer : SaiMonoBehaviour
{
    [SerializeField] protected Transform playerCamera;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCamera();
    }
    protected virtual void LoadCamera()
    {
        if (this.playerCamera != null) return;
        // Camera.main = camera dang bat va co Tag "MainCamera" (vThirdPersonCamera)
        // Khong dung GameObject.Find theo ten: doi ten object la mat tham chieu
        if (Camera.main != null) this.playerCamera = Camera.main.transform;
    }
    // LateUpdate chay SAU khi camera da di chuyen xong trong frame -> chu khong bi giat/tre
    protected virtual void LateUpdate()
    {
        if (this.playerCamera == null) this.LoadCamera();
        if (this.playerCamera == null) return;
        Vector3 dir = transform.position - this.playerCamera.position;
        dir.y = 0; // bỏ trục dọc -> chỉ xoay ngang, chữ luôn đứng thẳng
        transform.rotation = Quaternion.LookRotation(dir);
    }
}
