using UnityEngine;

public class WandCtrl : WeaponAbstract
{
    [SerializeField] protected Animator animator;
    [SerializeField] protected HumanBodyBones handBone = HumanBodyBones.RightHand;
    [SerializeField] protected Vector3 localPosition = Vector3.zero;
    [SerializeField] protected Vector3 localRotation = Vector3.zero;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAnimator();
        this.LoadAttackPoint();
    }

    protected virtual void LoadAnimator()
    {
        if (this.animator != null) return;
        PlayerCtrl playerCtrl = FindAnyObjectByType<PlayerCtrl>();
        if (playerCtrl != null) this.animator = playerCtrl.GetComponent<Animator>();
        Debug.Log(transform.name + ": LoadAnimator", gameObject);
    }

    protected override void Start()
    {
        base.Start();
        this.AttachToHand();
     
    }

    [ContextMenu("Attach To Hand")]
    public virtual void AttachToHand()
    {
        if (this.animator == null) this.LoadAnimator();
        if (this.animator == null || !this.animator.isHuman)
        {
            Debug.LogWarning(transform.name + ": Không tìm thấy Animator Humanoid", gameObject);
            return;
        }

        Transform hand = this.animator.GetBoneTransform(this.handBone);
        if (hand == null) return;

        // Gắn vào object Weapons nằm dưới tay (nếu có), không tách khỏi Weapons
        Weapon weaponHolder = hand.GetComponentInChildren<Weapon>();
        Transform parent = weaponHolder != null ? weaponHolder.transform : hand;

        transform.SetParent(parent, false);
        transform.localPosition = this.localPosition;
        transform.localRotation = Quaternion.Euler(this.localRotation);
    }

    [ContextMenu("Save Current Offset")]
    protected virtual void SaveCurrentOffset()
    {
        this.localPosition = transform.localPosition;
        this.localRotation = transform.localEulerAngles;
    }
}
