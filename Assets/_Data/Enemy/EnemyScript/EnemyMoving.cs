using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMoving : SaiMonoBehaviour
{
    [SerializeField] protected Transform target;
    [SerializeField] protected EnemyCtrl enemyCtrl;
    [SerializeField] protected int pathIndex = 0;
    [SerializeField] protected Path enemyPath;
    [SerializeField] protected Point currentPoint;
    [SerializeField] protected string pathName = "path_1";
    [SerializeField] protected float pointDistance = Mathf.Infinity;
    [SerializeField] protected float stopDistance = 1f;
    [SerializeField] protected bool isFinish = false;
    [SerializeField] protected bool canMove = true;
    [SerializeField] protected bool isMoving = false;

    protected virtual void OnEnable()
    {
        this.OnReborn();
    }

    protected override void Start()
    {
        base.Start();
        this.LoadEnemyPath();
    }

    protected virtual void FixedUpdate()
    {
        this.Moving();
        this.CheckMoving();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
    }

    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.GetComponentInParent<EnemyCtrl>();
      //  Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }

    protected virtual void LoadEnemyPath()
    {
        if (this.enemyPath != null) return;
        if (PathsManager.Instance == null) return;

        // Ưu tiên tìm theo tên, không thấy thì lấy theo index
        this.enemyPath = PathsManager.Instance.GetPath(this.pathName);
        if (this.enemyPath == null) this.enemyPath = PathsManager.Instance.GetPath(this.pathIndex);

        if (this.enemyPath == null)
        {
            Debug.LogError(transform.name + ": Không tìm thấy path " + this.pathName, gameObject);
            return;
        }
       // Debug.Log(transform.name + ": LoadEnemyPath " + this.enemyPath.name, gameObject);
    }

    protected virtual void Moving()
    {
        NavMeshAgent agent = this.enemyCtrl.Agent;
        if (agent == null || !agent.isOnNavMesh) return;

        if (!this.canMove || this.enemyCtrl.EnemyDameReceiver.IsDead())
        {
            agent.isStopped = true;
            return;
        }

        this.FindNextPoint();

        if (this.isFinish)
        {
            // Quai da di het duong -> cat vao pool, de EnemySpawning spawn con moi
            agent.isStopped = true;
            this.enemyCtrl.Despawn.DoDespawn();
            return;
        }

        if (this.target == null)
        {
            agent.isStopped = true;
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(this.target.position);
    }

    protected virtual void FindNextPoint()
    {
        if (this.enemyPath == null) this.LoadEnemyPath();
        if (this.enemyPath == null) return;

        if (this.currentPoint == null) this.currentPoint = this.enemyPath.GetPoint(0);
        if (this.currentPoint == null) return;

        // Đo khoảng cách theo mặt phẳng XZ để chênh lệch độ cao không làm kẹt enemy
        Vector3 enemyPos = this.enemyCtrl.transform.position;
        Vector3 pointPos = this.currentPoint.transform.position;
        enemyPos.y = 0;
        pointPos.y = 0;
        this.pointDistance = Vector3.Distance(enemyPos, pointPos);

        if (this.pointDistance < this.stopDistance)
        {
            this.currentPoint = this.currentPoint.NextPoint;
            if (this.currentPoint == null) this.isFinish = true;
        }

        this.target = this.currentPoint != null ? this.currentPoint.transform : null;
    }

    protected virtual void CheckMoving()
    {
        if (this.enemyCtrl.Animator == null) return;
        this.isMoving = this.enemyCtrl.Agent.velocity.magnitude > 0.1f;
        this.enemyCtrl.Animator.SetBool("isMoving", this.isMoving);
    }

    protected virtual void OnReborn()
    {
        this.isFinish = false;
        this.currentPoint = null;
        this.target = null;
        this.pointDistance = Mathf.Infinity;
    }
}
