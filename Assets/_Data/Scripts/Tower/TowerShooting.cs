using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerShooting : TowerAbstract
{
    [SerializeField] protected int currentFirePoint = 0;
    [SerializeField] protected float targetLoadSpeed = 1f;
    [SerializeField] protected float shootingSpeed = 0.5f;
    [SerializeField] protected float rotationSpeed = 250f;
    [SerializeField] protected EnemyCtrl target;
    [SerializeField] protected Bullet bullet;
    [SerializeField] protected int killCount = 0;
    [SerializeField] protected int totalKill = 0;
    public int KillCount => killCount;
    [SerializeField] protected EffectSpawner effectSpawner;
    [SerializeField] protected EffectPrefabs effectPrefabs;
    [SerializeField] protected string muzzleName = "Muzzle1";
    [SerializeField] protected string projectileName = "ProjectTie1";
    [SerializeField] protected SoundName shootSfxName = SoundName.LaserKickDrum;
    protected override void Start()
    {
        base.Start();
        Invoke(nameof(this.TargetLoading), targetLoadSpeed);
        Invoke(nameof(this.Shooting), shootingSpeed);
    }
    protected void FixedUpdate()
    {
        this.LookingAtTarget();
        this.IsTargetDead();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEffectSpawner();
        this.LoadEffectPrefabs();
    }

    protected virtual void SpawnSound(Vector3 position)
    {
        SFXCtrl newSfx = SoundManager.Instance.CreateSfx(this.shootSfxName);
        newSfx.transform.position = position;
        newSfx.gameObject.SetActive(true);
    }
    protected virtual void LoadEffectPrefabs()
    {
        if (this.effectPrefabs != null) return;
        // Tim EffectPrefabs giong cach AttackAbstract dang lam (khong can singleton)
        this.effectPrefabs = GameObject.FindAnyObjectByType<EffectPrefabs>();
    }

    protected virtual void LoadEffectSpawner()
    {
        if (this.effectSpawner != null) return;
        this.effectSpawner = GameObject.Find("EffectSpawner").GetComponent<EffectSpawner>();
    }
    protected virtual void LookingAtTarget()
    {
        if (this.target == null) return;

        Vector3 direction = this.target.TowerTagettable.transform.position- this.towerCtrl.Rotator.position;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        this.towerCtrl.Rotator.rotation = Quaternion.RotateTowards(
            this.towerCtrl.Rotator.rotation,
            targetRotation,
            this.rotationSpeed * Time.fixedDeltaTime
        );
    }
    protected virtual void TargetLoading()
    {
        Invoke(nameof(this.TargetLoading), targetLoadSpeed);
        this.target =this.towerCtrl.TowerTageting.Nearest;
    }
    // Invoke chi goi duoc ham KHONG co tham so, nen Shooting() phai giu nguyen dang nay
    protected virtual void Shooting()
    {
        Invoke(nameof(this.Shooting), this.shootingSpeed);
        if (this.target == null) return;

        FirePoint firePoint = this.getFirePoint();
        Vector3 rotatorDirection = this.towerCtrl.Rotator.transform.forward;
        this.SpawnProjectile(firePoint.transform.position, rotatorDirection);
        this.SpawnMuzzle(firePoint.transform.position, rotatorDirection);
        this.SpawnSound(firePoint.transform.position); 
    }

    protected virtual void SpawnProjectile(Vector3 spawnPoint, Vector3 rotatorDirection)
    {
        if (this.effectPrefabs == null || this.effectSpawner == null)
        {
            Debug.LogWarning(transform.name + ": Chua tim thay EffectPrefabs hoac EffectSpawner", gameObject);
            return;
        }
        EffectCtrl effect = this.effectPrefabs.getByName(this.projectileName);
        if (effect == null)
        {
            Debug.LogWarning("Khong co prefab ten '" + this.projectileName + "' trong EffectPrefabs", gameObject);
            return;
        }
        EffectCtrl newEffect = this.effectSpawner.Spawn(effect, spawnPoint);
        newEffect.transform.forward = rotatorDirection;
        if (newEffect is EffectFlyAbstract effectFly)
        {
            effectFly.FlyToTarget.SetTarget(this.target.TowerTagettable.transform);
        }
        newEffect.gameObject.SetActive(true);
    }

    protected virtual void SpawnMuzzle(Vector3 spawnPoint, Vector3 rotatorDirection)
    {
        if (this.effectPrefabs == null || this.effectSpawner == null)
        {
            Debug.LogWarning(transform.name + ": Chua tim thay EffectPrefabs hoac EffectSpawner", gameObject);
            return;
        }
        EffectCtrl effect = this.effectPrefabs.getByName(this.muzzleName);
        if (effect == null)
        {
            Debug.LogWarning("Khong co prefab ten '" + this.muzzleName + "' trong EffectPrefabs", gameObject);
            return;
        }
        EffectCtrl newEffect = this.effectSpawner.Spawn(effect, spawnPoint);
        newEffect.transform.forward = rotatorDirection;
        newEffect.gameObject.SetActive(true);
    }
    protected virtual FirePoint getFirePoint()
    {
        FirePoint firePoint = towerCtrl.FirePoints[this.currentFirePoint];
        this.currentFirePoint++;
        if (this.currentFirePoint == this.towerCtrl.FirePoints.Count) this.currentFirePoint = 0;

        return firePoint;
    }
    protected virtual bool IsTargetDead(){
        if (this.target == null) return true;
       if (!this.target.EnemyDameReceiver.IsDead())return false;
        this.killCount++;
        this.totalKill++;
        this.target=null;
        return true;
    }
    public virtual bool DeductKillCount(int count)
    {
        if (this.killCount < count) return false;
        this.killCount-=count;
        return true;
    }
 }
