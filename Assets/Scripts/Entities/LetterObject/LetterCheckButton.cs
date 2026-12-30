using Mirror;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(NetworkIdentity))]
public class LetterCheckButton : NetworkBehaviour
{
    [SerializeField] private Button checkButton;
    [SerializeField] private Image checkImage;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite tickSprite;

    [SyncVar(hook = nameof(OnCheckedChanged))]
    private bool isChecked = false;

    private void Awake()
    {
        if (checkButton != null)
            checkButton.onClick.AddListener(OnCheckClicked);
    }

    private void OnDestroy()
    {
        if (checkButton != null)
            checkButton.onClick.RemoveListener(OnCheckClicked);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (LocalUIManager.instance != null)
        {
            Transform targetParent = LocalUIManager.instance.GetLetterParent();
            if (targetParent != null)
            {
                transform.SetParent(targetParent, false);
            }
        }

        UpdateVisual(isChecked);
    }

    private void OnCheckClicked()
    {
        if (!NetworkClient.active) return;
        CmdToggleCheck();
    }

    [Command(requiresAuthority = false)]
    private void CmdToggleCheck()
    {
        isChecked = !isChecked;
    }

    private void OnCheckedChanged(bool oldVal, bool newVal)
    {
        UpdateVisual(newVal);
    }

    private void UpdateVisual(bool state)
    {
        if (checkImage != null)
            checkImage.sprite = state ? tickSprite : defaultSprite;
    }
}
