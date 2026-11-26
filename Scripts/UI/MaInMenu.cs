using UnityEngine;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;

public class MaInMenu : MonoBehaviour
{
    [SerializeField] TMP_InputField joinCodeField;
    [SerializeField] Slider playersSlider;
    [SerializeField] string GameSceneName="Game";
    public async void StartHost()
    {
        await HostSingleton.Instance.gameManager.StartHostAsync((int)playersSlider.value,GameSceneName);
    }

    public async void StartClient()
    {
        await ClientSingleton.Instance.gameManager.StartClientAsync(joinCodeField.text);
    }
}
