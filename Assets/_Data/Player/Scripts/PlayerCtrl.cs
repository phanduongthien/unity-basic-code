using Invector.vCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerCtrl : SaiSingleton<PlayerCtrl>
{
    [SerializeField]protected vThirdPersonCamera vThirdPersonCamera;
    [SerializeField]protected vThirdPersonAnimator vThirdPersonAnimator;
    [SerializeField] protected vThirdPersonController vThirdPersonController;
    public vThirdPersonCamera ThirdPersonCamera => vThirdPersonCamera;
    public vThirdPersonController ThirdPersonController => vThirdPersonController;
    [SerializeField] protected Weapon weapons;
    public Weapon Weapons => weapons;
    [SerializeField] protected Rig headAimRig;
    [SerializeField] protected Rig handAimRig;
    public Rig HeadAimRig => headAimRig;
    public Rig HandAimRig => handAimRig;
    [SerializeField] CrossHairPointer crossHairPointer;
    public CrossHairPointer CrossHairPointer => crossHairPointer;
    [SerializeField] LevelAbstract level;
    public LevelAbstract Level => level;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadvThirdPersonCamera();
        this.LoadvThirdPersonAnimator();
        this.loadvThirdPersonController();
        this.LoadAimRigs();
        this.LoadWeapons();          // thêm dòng này
        this.LoadCrossHairPointer();
        this.LoadLevel();
    }
    protected virtual void LoadLevel()
    {
        if (this.level != null) return;
        this.level = GetComponentInChildren<LevelAbstract>();
    }

    protected virtual void LoadCrossHairPointer()
    {
        if (this.crossHairPointer != null) return;
        this.crossHairPointer = GetComponentInChildren<CrossHairPointer>();
        // CrossHairPointer nam ngoai Player thi tim trong ca scene
        if (this.crossHairPointer == null) this.crossHairPointer = FindAnyObjectByType<CrossHairPointer>();
    }

    protected virtual void LoadWeapons()
    {
        if (this.weapons != null) return;
        this.weapons = GetComponentInChildren<Weapon>(true);
        Debug.Log(transform.name + ": LoadWeapons", gameObject);
    }

    protected void LoadAimRigs()
    {
        foreach (Rig rig in GetComponentsInChildren<Rig>(true))
        {
            if (headAimRig == null && rig.name == "HeadAimRig") headAimRig = rig;
            if (handAimRig == null && rig.name == "HandAimRig") handAimRig = rig;
        }
        Debug.Log(transform.name + " LoadAimRigs", gameObject);
    }
    protected void LoadvThirdPersonCamera()
    {
        if (vThirdPersonCamera != null)
        {
            return;
        }
        this.vThirdPersonCamera = FindAnyObjectByType<vThirdPersonCamera>();
        Debug.Log(transform.name + " LoadvThirdPersonCamera", gameObject);
    }
    protected void LoadvThirdPersonAnimator()
    {
        if (vThirdPersonAnimator != null)
        {
            return;
        }
        this.vThirdPersonAnimator = GetComponent<vThirdPersonAnimator>();
        Debug.Log(transform.name + " LoadvThirdPersonAnimator", gameObject);
    }
    protected void loadvThirdPersonController()
    {
        if (vThirdPersonController != null)
        {
            return;
        }
        this.vThirdPersonController = GetComponent<vThirdPersonController>();
        Debug.Log(transform.name + " loadvThirdPersonController", gameObject);
    }

}
