using Mirror;
using UnityEngine;

public class CraftPiece : HoldableItem
{
    [SyncVar(hook = nameof(OnCraftCodeChanged))]
    public string craftCode;

    public override void OnStartServer()
    {
        base.OnStartServer();
        craftCode = (this.itemName == ItemName.DYNAMIC_SCREW) ? "s" : "n";
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        SetSprite();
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
