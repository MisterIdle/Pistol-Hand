using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class EventSystem : MonoBehaviour
{
    public static EventSystem Instance { get; private set; }

    private void Awake()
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
