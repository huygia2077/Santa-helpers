using Mirror;
using UnityEngine;

public class LetterPile : Item
{
    public static LetterPile instance { get; private set; }

    [SyncVar(hook = nameof(OnCollectedChanged))]
    private bool isCollected = false;

    private Collider2D col2d;
    private SpriteRenderer sr;

    private void Awake()
    {
        instance = this;
        col2d = GetComponentInChildren<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        ApplyVisualState(isCollected);
    }

    private void OnCollectedChanged(bool oldValue, bool newValue)
    {
        ApplyVisualState(newValue);
    }

    private void ApplyVisualState(bool collected)
    {
        if (col2d != null) col2d.enabled = !collected;
        if (sr != null) sr.enabled = !collected;
    }

    public override void Picked(IHolder holder)
    {
        if (holder == null || isCollected) return;
        CmdCollectPile();
    }

    public override void Touched(Player source)
    {
        if (source == null || isCollected) return;
        CmdCollectPile();
    }

    [Command(requiresAuthority = false)]
    private void CmdCollectPile()
    {
        if (isCollected) return;

        isCollected = true;
        ApplyVisualState(true);

        if (LetterManager.instance != null)
        {
            LetterManager.instance.GenerateLetters();
        }
    }

    [Server]
    public void ResetPile()
    {
        isCollected = false;
        ApplyVisualState(false);
    }
}
