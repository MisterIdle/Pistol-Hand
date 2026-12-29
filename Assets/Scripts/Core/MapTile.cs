using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class MapTile : MonoBehaviour
{
    public static MapTile Instance { get; private set; }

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
