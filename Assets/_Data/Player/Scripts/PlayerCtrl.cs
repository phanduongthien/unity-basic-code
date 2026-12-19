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
    [SerializeField] protected PlayerDameReceiver dameReceiver;
    public PlayerDameReceiver DameReceiver => dameReceiver;
    public bool IsDead => this.dameReceiver != null && this.dameReceiver.IdDead;
    protected Renderer[] hiddenRenderers = new Renderer[0];
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadvThirdPersonCamera();
        this.LoadvThirdPersonAnimator();
        this.loadvThirdPersonController();
        this.LoadAimRigs();
        this.LoadWeapons();          // them dong nay
        this.LoadCrossHairPointer();
        this.LoadLevel();
        this.LoadDameReceiver();
    }
    protected virtual void LoadDameReceiver()
    {
        if (this.dameReceiver != null) return;
        this.dameReceiver = GetComponent<PlayerDameReceiver>();
        if (this.dameReceiver != null) return;
        // Chua gan thi tu them, mau mac dinh 100
        this.dameReceiver = gameObject.AddComponent<PlayerDameReceiver>();
        this.dameReceiver.SetMaxHP(100);
        Debug.Log(transform.name + ": tu them PlayerDameReceiver", gameObject);
    }

    // Chet: khoa dieu khien, an nhan vat. Song lai: mo lai nhu cu.
    public virtual void SetAlive(bool alive)
    {
        vThirdPersonInput input = GetComponent<vThirdPersonInput>();
        if (input != null) input.enabled = alive;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (!alive) rb.velocity = Vector3.zero;
            rb.isKinematic = !alive; // khong roi xuyen dat khi dang an
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = alive; // quai va dan khong trung xac

        if (!alive)
        {
            // Chi an nhung renderer dang hien, luc song lai chi bat lai dung may cai do
            System.Collections.Generic.List<Renderer> list = new System.Collections.Generic.List<Renderer>();
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled) continue;
                r.enabled = false;
                list.Add(r);
            }
            this.hiddenRenderers = list.ToArray();
        }
        else
        {
            foreach (Renderer r in this.hiddenRenderers) if (r != null) r.enabled = true;
            this.hiddenRenderers = new Renderer[0];
        }
    }

    public virtual void Teleport(Vector3 position, Quaternion rotation)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) { rb.position = position; rb.rotation = rotation; rb.velocity = Vector3.zero; }
        transform.SetPositionAndRotation(position, rotation);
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
