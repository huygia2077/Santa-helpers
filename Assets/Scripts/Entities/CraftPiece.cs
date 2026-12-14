using System.Collections;
using Mirror;
using UnityEngine;

public class CraftPiece : HoldableItem
{
    [SyncVar(hook = nameof(OnCraftCodeChanged))]
    public string craftCode;

    [SyncVar(hook = nameof(OnSettledChanged))]
    private bool settled = false;

    [Header("Physics Settle")]
    [SerializeField] private float stopSpeedThreshold = 0.05f;
    [SerializeField] private float maxSlideTime = 1.5f;

    public override void OnStartServer()
    {
        base.OnStartServer();
        craftCode = GetPieceChar();

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            StartCoroutine(SettleRoutine());
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        ApplySettledState(settled);
        SetSprite();
    }

    [Server]
    private IEnumerator SettleRoutine()
    {
        yield return new WaitForFixedUpdate();

        float elapsed = 0f;
        while (!settled && !isLocked && elapsed < maxSlideTime)
        {
            if (rb == null || rb.linearVelocity.sqrMagnitude <= stopSpeedThreshold * stopSpeedThreshold)
            {
                break;
            }

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        settled = true;
        ApplySettledState(true);
    }

    private void OnSettledChanged(bool oldValue, bool newValue)
    {
        ApplySettledState(newValue);
    }

    private void ApplySettledState(bool value)
    {
        isSettled = value;
        if (!value || rb == null) return;

        if (rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.linearVelocity = Vector2.zero;
        }
        rb.bodyType = RigidbodyType2D.Kinematic;
        ApplyLockState(isLocked);
    }

    void SetSprite()
    {
        SpriteRenderer renderer = GetSr();
        if (renderer == null || CraftingManager.instance == null) return;

        var toy = CraftingManager.instance.GetToyFromCode(craftCode);
        if (toy == null) return;

        renderer.color = toy.color;
    }

    private void OnCraftCodeChanged(string oldCode, string newCode)
    {
        SetSprite();
    }

    string GetPieceChar()
    {
        if (Is(ItemName.DYNAMIC_SCREW)) return "s";
        if (Is(ItemName.DYNAMIC_NUT)) return "n";
        return "";
    }

    bool CanCombine(HoldableItem item)
    {
        if (item == null || item == this) return false;
        return item is CraftPiece piece && piece.GetPieceChar() != "";
    }

    public override void Touched(Player source)
    {
        
        if (source == null || source.hand == null) return;
        
        if (source != null && source.hand != null && source.hand.holdingObject is IStorager storager)
        {
            storager.RequestCollect(source, this);
            return;
        }



        HoldableItem item = source.hand.holdingObject;
        if (!CanCombine(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        CraftWorking(source);
    }

    [Server]
    void CraftWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (!CanCombine(item)) return;

        CraftPiece heldPiece = (CraftPiece)item;
        craftCode += heldPiece.GetPieceChar();

        heldPiece.ConsumeOnServer(source.netIdentity);
        NetworkServer.Destroy(heldPiece.gameObject);
    }
}
