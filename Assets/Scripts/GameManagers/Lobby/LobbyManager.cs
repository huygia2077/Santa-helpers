using UnityEngine;
using Mirror;
using TMPro;
using EpicTransport;

public class LobbyManager : NetworkBehaviour
{
    public TMP_Text startButtonText;
    public TMP_InputField roomCodeInputField;

    void Start()
    {
        SetupStartButton();
        SetupRoomCodeField();
    }

    void SetupStartButton()
    {
        if (!isServer)
        {
            startButtonText.text = "Waiting for host...";
        }
        else
        {
            startButtonText.text = "Start";
        }
    }

    void SetupRoomCodeField()
    {
        if (roomCodeInputField == null) return;
        roomCodeInputField.readOnly = true;
        roomCodeInputField.text = GetRoomCode();
    }

    public void StartGame()
    {
        if (!isServer) return;

        NetworkManager.singleton.maxConnections = NetworkServer.connections.Count;
        NetworkManager.singleton.ServerChangeScene("Gameplay");
    }

    public string GetRoomCode()
    {
        return isServer ? EOSSDKComponent.LocalUserProductIdString : NetworkManager.singleton.networkAddress;
    }

    public void CopyRoomCode()
    {
        GUIUtility.systemCopyBuffer = GetRoomCode();
    }
}
