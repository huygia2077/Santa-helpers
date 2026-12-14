using Mirror;

public class Packer : Item
{
    bool CanInteract(HoldableItem item)
    {
        if (item == null) return false;
        return item is GiftBox box && !box.IsStorageEmpty();
    }

    public override void Touched(Player source)
    {
        if (source == null || source.hand == null) return;

        HoldableItem item = source.hand.holdingObject;
        if (!CanInteract(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        PackWorking(source);
    }

    [Server]
    void PackWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (!CanInteract(item)) return;

        GiftBox box = (GiftBox)item;
        GBState nextState = box.IsFreeState() ? GBState.PACKAGED : GBState.FREE;
        box.SetGiftBoxState(nextState);
    }
}
