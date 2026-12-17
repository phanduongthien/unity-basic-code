using UnityEngine;

// Gan vao AimingRightHand_target (va AimingRightHand_hint).
// Khi camera ngoc len / cui xuong, object nay se xoay quanh vai phai,
// nen tay cam gay (Two Bone IK) cung huong len / xuong theo.
// Dang Play van keo/xoay object nay duoc: script se nho vi tri moi lam "tu the goc".
public class AimFollowCameraPitch : MonoBehaviour
{
    [SerializeField] protected Animator animator;
    [SerializeField] protected HumanBodyBones pivotBone = HumanBodyBones.RightUpperArm;
    [SerializeField] protected float minPitch = -60f; // ngoc len toi da
    [SerializeField] protected float maxPitch = 60f;  // cui xuong toi da
    [SerializeField] protected float pitchMultiplier = 1f;

    [Header("Tu the goc (tu cap nhat khi ban keo luc dang Play)")]
    [SerializeField] protected bool useSavedBase = false;
    [SerializeField] protected Vector3 savedLocalPosition;
    [SerializeField] protected Vector3 savedLocalRotation;

    protected Transform body;          // object Player (chua Animator)
    protected Vector3 startLocalPos;
    protected Quaternion startLocalRot;
    protected Vector3 pivotLocal;      // vi tri vai, tinh theo parent cua object nay
    protected Vector3 lastWrittenPos;
    protected Quaternion lastWrittenRot;
    protected Quaternion lastQ = Quaternion.identity;

    protected virtual void Start()
    {
        if (this.animator == null)
        {
            PlayerCtrl playerCtrl = FindAnyObjectByType<PlayerCtrl>();
            if (playerCtrl != null) this.animator = playerCtrl.GetComponent<Animator>();
        }
        if (this.animator == null) return;

        this.body = this.animator.transform;

        if (this.useSavedBase)
        {
            transform.localPosition = this.savedLocalPosition;
            transform.localRotation = Quaternion.Euler(this.savedLocalRotation);
        }
        this.startLocalPos = transform.localPosition;
        this.startLocalRot = transform.localRotation;
        this.lastWrittenPos = transform.localPosition;
        this.lastWrittenRot = transform.localRotation;

        Transform pivot = this.animator.GetBoneTransform(this.pivotBone);
        Vector3 pivotWorld = pivot != null ? pivot.position : transform.position;
        this.pivotLocal = transform.parent.InverseTransformPoint(pivotWorld);
    }

    // Update chay truoc Animation, nen Animation Rigging se doc duoc vi tri moi
    protected virtual void Update()
    {
        if (this.body == null || Camera.main == null) return;

        this.AbsorbManualEdit();

        Vector3 camForward = Camera.main.transform.forward;
        // Goc ngoc/cui so voi mat phang ngang cua nhan vat (cui xuong = so duong)
        float pitch = -Mathf.Asin(Mathf.Clamp(Vector3.Dot(camForward, this.body.up), -1f, 1f)) * Mathf.Rad2Deg;
        pitch = Mathf.Clamp(pitch * this.pitchMultiplier, this.minPitch, this.maxPitch);

        // Xoay quanh truc "ben phai" cua nhan vat, doi sang he toa do cua parent
        Vector3 axisLocal = transform.parent.InverseTransformDirection(this.body.right);
        Quaternion q = Quaternion.AngleAxis(pitch, axisLocal);

        transform.localPosition = this.pivotLocal + q * (this.startLocalPos - this.pivotLocal);
        transform.localRotation = q * this.startLocalRot;

        this.lastQ = q;
        this.lastWrittenPos = transform.localPosition;
        this.lastWrittenRot = transform.localRotation;
    }

    // Neu ban vua keo/xoay object trong Scene, tinh nguoc lai "tu the goc" tu vi tri moi
    protected virtual void AbsorbManualEdit()
    {
        bool moved = (transform.localPosition - this.lastWrittenPos).sqrMagnitude > 0.000001f;
        bool rotated = Quaternion.Angle(transform.localRotation, this.lastWrittenRot) > 0.01f;
        if (!moved && !rotated) return;

        Quaternion inv = Quaternion.Inverse(this.lastQ);
        this.startLocalPos = this.pivotLocal + inv * (transform.localPosition - this.pivotLocal);
        this.startLocalRot = inv * transform.localRotation;

        this.useSavedBase = true;
        this.savedLocalPosition = this.startLocalPos;
        this.savedLocalRotation = this.startLocalRot.eulerAngles;
    }
}
