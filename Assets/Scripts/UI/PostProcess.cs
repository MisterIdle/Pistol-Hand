using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class PostProcess : MonoBehaviour
{
    public static PostProcess Instance { get; private set; }

    public void Awake()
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
