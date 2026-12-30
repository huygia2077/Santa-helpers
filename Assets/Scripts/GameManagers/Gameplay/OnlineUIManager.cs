using Mirror;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(NetworkIdentity))]
public class OnlineUIManager : NetworkBehaviour
{
    public static OnlineUIManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null) return;
        instance = this;
    }

    [Server]
    public void AddLetterUI(string letterText)
    {
        if (LocalUIManager.instance == null) return;

        Transform parent = LocalUIManager.instance.GetLetterParent();
        GameObject randomPrefab = LocalUIManager.instance.GetRandomLetterPrefab();
        if (parent == null || randomPrefab == null) return;

        GameObject newLetterObj = Instantiate(randomPrefab, parent);
        NetworkServer.Spawn(newLetterObj);

        NetworkIdentity netId = newLetterObj.GetComponent<NetworkIdentity>();
        if (netId != null)
        {
            RpcSetLetterText(netId, letterText);
        }
    }

    [ClientRpc]
    private void RpcSetLetterText(NetworkIdentity letterNetId, string letterText)
    {
        if (letterNetId == null) return;

        TextMeshProUGUI tmp = letterNetId.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null)
        {
            tmp.text = letterText;
        }
    }

    [Server]
    public void RemoveLetterUI(int index)
    {
        if (LocalUIManager.instance == null) return;

        Transform parent = LocalUIManager.instance.GetLetterParent();
        if (parent == null || index < 0 || index >= parent.childCount) return;

        NetworkServer.Destroy(parent.GetChild(index).gameObject);
    }

    [Server]
    public void ClearLettersUI()
    {
        if (LocalUIManager.instance == null) return;

        Transform parent = LocalUIManager.instance.GetLetterParent();
        if (parent == null) return;

        foreach (Transform child in parent)
        {
            NetworkServer.Destroy(child.gameObject);
        }
    }
}
