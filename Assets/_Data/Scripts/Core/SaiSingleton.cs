using UnityEngine;
public abstract class SaiSingleton<T> : SaiMonoBehaviour where T : SaiMonoBehaviour
{
    private static T _instance;
    // Kiem tra co instance chua ma khong bao loi (dung cho object khong bat buoc co trong scene)
    public static bool HasInstance => _instance != null;
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("Singleton instance has not been created yet!");
            }

            return _instance;
        }
    }
    protected override void Awake()
    {
        base.Awake();
        this.LoadInstance();
    }
    protected virtual void LoadInstance()
    {
        if (_instance == null)
        {
            _instance = this as T;
            return;
        }
        if (_instance == this) return;

        Destroy(this.gameObject);
    }
}