using Mirror;

public class TrashBin : Item
{
    bool IsProtected(HoldableItem item)
    {
        if (item == null) return true;

        return (
            item.Is(ItemName.DYNAMIC_BOWL) ||
            item.Is(ItemName.DYNAMIC_TRAY) ||
            item.Is(ItemName.DYNAMIC_SPOON) ||
            item.Is(ItemName.DYNAMIC_CHOCOLATE) ||
            item.Is(ItemName.DYNAMIC_VANI) ||
            item.Is(ItemName.DYNAMIC_COFFEE) ||
            item.Is(ItemName.DYNAMIC_ROUND) ||
            item.Is(ItemName.DYNAMIC_SQUARE) ||
            item.Is(ItemName.DYNAMIC_HUMAN__SHAPED) ||
            (item is CraftPiece) ||
            (item is GiftBox giftbox && !giftbox.IsStorageEmpty())
        );
    }

    bool CanTrashHolder(HoldableItem item)
    {
        return item is IHolder holder && holder.holdingObject != null;
    }

    bool CanTrashHeldItem(HoldableItem item)
    {
        if (item == null || item is IHolder) return false;
        return !IsProtected(item);
    }

    public override void Touched(Player source)
    {
        if (source == null || source.hand == null) return;

        HoldableItem item = source.hand.holdingObject;
        if (!CanTrashHolder(item) && !CanTrashHeldItem(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        TrashWorking(source);
    }

    [Server]
    void TrashWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (item == null) return;

        if (item is IHolder holder)
        {
            if (holder.holdingObject == null || !(item is NetworkBehaviour nb)) return;
            ConsumeAndDestroy(holder.holdingObject, nb.netIdentity);
        }
        else if (CanTrashHeldItem(item))
        {
            ConsumeAndDestroy(item, source.netIdentity);
        }
    }

    [Server]
    void ConsumeAndDestroy(HoldableItem target, NetworkIdentity holderIdentity)
    {
        if (target == null || holderIdentity == null) return;

        target.ConsumeOnServer(holderIdentity);
        NetworkServer.Destroy(target.gameObject);
    }
}
