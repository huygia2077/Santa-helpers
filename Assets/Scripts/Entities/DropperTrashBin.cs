using Mirror;

public class DropperTrashBin : Item
{
    bool IsRecyclable(HoldableItem item)
    {
        if (item == null) return false;
        return item is CraftPiece piece && !string.IsNullOrEmpty(piece.craftCode);
    }

    public override void Touched(Player source)
    {
        if (source == null || source.hand == null) return;

        HoldableItem item = source.hand.holdingObject;
        if (!IsRecyclable(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        RecycleWorking(source);
    }

    [Server]
    void RecycleWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (!IsRecyclable(item) || Dropper.instance == null) return;

        CraftPiece piece = (CraftPiece)item;
        Dropper.instance.AddDropChain(piece.craftCode);

        piece.ConsumeOnServer(source.netIdentity);
        NetworkServer.Destroy(piece.gameObject);
    }
}
