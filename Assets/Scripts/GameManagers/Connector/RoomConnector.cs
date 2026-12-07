using UnityEngine;
using TMPro;
using Mirror;

public class RoomConnector : MonoBehaviour
{
    public TMP_InputField roomNameInputField;
    public TMP_InputField playerNameInputField;

    void Start()
    {
        playerNameInputField.text = Prefs.GetString(PKey.NICKNAME);
    }


    public void CreateRoom()
    {
        SavePlayerName();
        NetworkManager.singleton.maxConnections = 4;
        NetworkManager.singleton.StartHost();
    }

    public void JoinRoom()
    {
        SavePlayerName();
        NetworkManager.singleton.networkAddress = roomNameInputField.text.Trim();
        NetworkManager.singleton.StartClient();
    }

    private void SavePlayerName()
    {
        string finalName = string.IsNullOrWhiteSpace(playerNameInputField.text)
            ? "Player " + Random.Range(100, 999)
            : playerNameInputField.text;

        Prefs.SetString(PKey.NICKNAME, finalName);
    }
}