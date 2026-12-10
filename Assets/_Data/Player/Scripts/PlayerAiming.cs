using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerAiming : PlayerAbstract
{
    [SerializeField] protected bool isAlwaysAiming = false;
    protected bool isAiming = false;
    protected float closeLookDistance = 0.6f;
    protected float farLookDistance = 1.3f;
    protected float headAimBlendSpeed = 5f;
    protected float handAimBlendSpeed = 10f;

    private void Update()
    {
        this.Aiming();
        this.HeadAiming();
        this.HandAiming();
    }

    protected virtual void Aiming()
    {
        this.isAiming = this.isAlwaysAiming || InputManager.Instance.IsAiming();
        if (this.isAiming) this.LookClose();
        else this.LookFar();
    }

    protected virtual void HeadAiming()
    {
        Rig headAimRig = this.playerCtrl.HeadAimRig;
        if (headAimRig == null) return;
        float targetWeight = this.playerCtrl.ThirdPersonController.isSprinting ? 0f : 1f;
        headAimRig.weight = Mathf.MoveTowards(headAimRig.weight, targetWeight, this.headAimBlendSpeed * Time.deltaTime);
    }

    protected virtual void HandAiming()
    {
        Rig handAimRig = this.playerCtrl.HandAimRig;
        if (handAimRig == null) return;
        float targetWeight = this.isAiming ? 1f : 0f;
        handAimRig.weight = Mathf.MoveTowards(handAimRig.weight, targetWeight, this.handAimBlendSpeed * Time.deltaTime);
    }

    protected virtual void LookClose()
    {
        this.playerCtrl.ThirdPersonCamera.defaultDistance = this.closeLookDistance;
        this.RotateToAim();
        this.playerCtrl.ThirdPersonController.Sprint(false);
    }

    protected virtual void RotateToAim()
    {
        Vector3 aimDirection = Camera.main.transform.forward;
        this.playerCtrl.ThirdPersonController.RotateToDirection(aimDirection);
    }

    protected virtual void LookFar()
    {
        this.playerCtrl.ThirdPersonCamera.defaultDistance = this.farLookDistance;
    }
}
