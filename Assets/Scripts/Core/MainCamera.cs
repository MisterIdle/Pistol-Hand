using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class MainCamera : MonoBehaviour
{
    public static MainCamera Instance { get; private set; }

    void Awake()
    {
        InitializeSingleton();
    }

    private void InitializeSingleton()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
