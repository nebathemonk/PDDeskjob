using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class NetworkMenu : MonoBehaviour
{
    [SerializeField] Button HostButton;
    [SerializeField] Button JoinButton;

    public void OnHostButtonClicked() 
    {
        NetworkManager.Singleton.StartHost();
    }
    public void OnJoinButtonClicked() 
    {
        NetworkManager.Singleton.StartClient();
    }
}
