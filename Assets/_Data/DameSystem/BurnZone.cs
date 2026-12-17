using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Vung dot: cu moi giay gay dame cho MOI con quai dang dung trong ban kinh.
// Quai di vao sau vu no van bi dot, nhung khong an dame no.
// EffectDameSender tu AddComponent vao Hit3 khi HeavyAttack trung, khong can gan tay.
public class BurnZone : SaiMonoBehaviour
{
    [SerializeField] protected int damagePerTick = 3;
    [SerializeField] protected float radius = 2f;
    [SerializeField] protected float tickInterval = 0.5f; //  thoi gian dot 1 lan
    protected Coroutine burnRoutine;

    public virtual void StartBurn(int damagePerTick, float radius, float duration)
    {
        this.damagePerTick = damagePerTick;
        this.radius = radius;
        if (this.burnRoutine != null) StopCoroutine(this.burnRoutine);
        this.burnRoutine = StartCoroutine(this.Burning(duration));
    }

    protected virtual IEnumerator Burning(float duration)
    {
        float timeLeft = duration;
        while (timeLeft > 0)
        {
            yield return new WaitForSeconds(this.tickInterval);
            timeLeft -= this.tickInterval;
            // Tim lai moi giay -> con moi vao cung dinh, con da chay ra thi thoi
            foreach (DameReceiver receiver in DameEffectSender.FindReceiversInRadius(transform.position, this.radius))
            {
                receiver.Deduct(this.damagePerTick);
            }
        }
        this.burnRoutine = null;
    }

    protected virtual void OnDisable()
    {
        // Ve pool thi Unity tu dung coroutine, chi can xoa bien
        this.burnRoutine = null;
    }

    protected virtual void OnDrawGizmos()
    {
        if (this.burnRoutine == null) return;
        Gizmos.color = new Color(1f, 0.4f, 0f);
        Gizmos.DrawWireSphere(transform.position, this.radius);
    }
}
