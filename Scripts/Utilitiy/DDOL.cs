using Unity.Netcode;
using UnityEngine;

public class DDOL : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        GetComponent<NetworkManager>().enabled = true;
    }
}
