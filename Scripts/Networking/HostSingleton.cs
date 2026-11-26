using UnityEngine;
using System.Threading.Tasks;

public class HostSingleton : MonoBehaviour
{
    private static HostSingleton instance;
    public HostGameManager gameManager { get; private set; }
    public static HostSingleton Instance
    {
        get
        {
            if (instance != null) { return instance; }
            instance = Object.FindAnyObjectByType<HostSingleton>();
            if (instance == null) { return null; }
            return instance;
        }
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void CreateHost()
    {
        gameManager = new HostGameManager();
    }

    private void OnDestroy()
    {
        gameManager?.Dispose();
    }
}
