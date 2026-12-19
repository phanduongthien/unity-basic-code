using UnityEngine;

// Gan vao 1 Text (TMP) giua man hinh: hien "Hoi sinh sau 12s" khi player chet, con song thi de trong
public class TextRespawn : TextAbstract
{
    [SerializeField] protected string message = "Hoi sinh sau {0}s";

    protected virtual void Update()
    {
        if (this.textPro == null) return;
        if (!PlayerCtrl.HasInstance || !PlayerCtrl.Instance.IsDead)
        {
            if (this.textPro.text != "") this.textPro.text = "";
            return;
        }
        int seconds = Mathf.CeilToInt(PlayerCtrl.Instance.DameReceiver.RespawnTimer);
        this.textPro.text = string.Format(this.message, seconds);
    }
}
