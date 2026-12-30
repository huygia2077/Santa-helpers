using Mirror;
using UnityEngine;

public class Tray : HoldableItem, IHolder
{
    [field: SerializeField] public HoldableItem holdingObject { get; set; }
    [field: SerializeField] public Transform holdTransform { get; private set; }

    public IHolder holder => this;

    bool IsReadyBowl(HoldableItem item)
    {
        if (item == null) return false;
        return item.Is(ItemName.DYNAMIC_BOWL) && item is Bowl bowl && bowl.DoughIsDone();
    }

    bool IsFlavor(HoldableItem item)
    {
        if (item == null) return false;

        return (
            item.Is(ItemName.DYNAMIC_CHOCOLATE) ||
            item.Is(ItemName.DYNAMIC_VANI) ||
            item.Is(ItemName.DYNAMIC_COFFEE)
        );
    }

    bool IsShape(HoldableItem item)
    {
        if (item == null) return false;

        return (
            item.Is(ItemName.DYNAMIC_ROUND) ||
            item.Is(ItemName.DYNAMIC_SQUARE) ||
            item.Is(ItemName.DYNAMIC_HUMAN__SHAPED)
        );
    }

    public bool HasDough()
    {
        return holdingObject is Dough;
    }

    public bool IsEmpty()
    {
        return holdingObject == null;
    }

    public bool IsDoughProccessed()
    {
        if (!HasDough()) return false;

        Dough dough = (Dough)holdingObject;
        return dough.IsDoughProccessed() && !dough.IsCooked() && !dough.IsOvercooked();
    }

    [Server]
    public bool TransferDoughTo(NetworkIdentity targetHolder, Vector3 targetPosition)
    {
        if (targetHolder == null || !HasDough()) return false;

        Dough dough = (Dough)holdingObject;
        dough.ReleaseOnServer(this.netIdentity, targetPosition);
        dough.PickOnServer(targetHolder);
        return true;
    }

    [Server]
    void MoveDoughFromBowl(Bowl bowl)
    {
        if (bowl == null || !bowl.DoughIsDone()) return;

        Vector3 targetPos = holdTransform != null ? holdTransform.position : transform.position;
        Dough dough = (Dough)bowl.holdingObject;
        dough.ReleaseOnServer(bowl.netIdentity, targetPos);
        dough.PickOnServer(this.netIdentity);
    }

    [Server]
    void ApplyFlavor(HoldableItem item)
    {
        if (!HasDough()) return;

        Dough dough = (Dough)holdingObject;
        if (item.Is(ItemName.DYNAMIC_CHOCOLATE))
        {
            dough.SetFlavor(ItemName.DYNAMIC_CHOCOLATE);
        }
        else if (item.Is(ItemName.DYNAMIC_VANI))
        {
            dough.SetFlavor(ItemName.DYNAMIC_VANI);
        }
        else if (item.Is(ItemName.DYNAMIC_COFFEE))
        {
            dough.SetFlavor(ItemName.DYNAMIC_COFFEE);
        }
    }

    [Server]
    void ApplyShape(HoldableItem item)
    {
        if (!HasDough()) return;

        Dough dough = (Dough)holdingObject;
        if (item.Is(ItemName.DYNAMIC_ROUND))
        { 
            dough.SetShape(ItemName.DYNAMIC_ROUND);
        }
        else if (item.Is(ItemName.DYNAMIC_SQUARE))
        {
            dough.SetShape(ItemName.DYNAMIC_SQUARE);
        }
        else if (item.Is(ItemName.DYNAMIC_HUMAN__SHAPED))
        {
            dough.SetShape(ItemName.DYNAMIC_HUMAN__SHAPED);
        }
    }

    public override void Touched(Player source)
    {
        if (source == null || source.hand == null) return;

        // Đặt ở đầu hàm Touched(Player source) trong cả Tray.cs và CraftPiece.cs:
        if (source != null && source.hand != null && source.hand.holdingObject is IStorager storager)
        {
            storager.RequestCollect(source, this);
            return;
        }



        HoldableItem item = source.hand.holdingObject;
        if (!IsReadyBowl(item) && !IsFlavor(item) && !IsShape(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        TrayWorking(source);
    }

    [Server]
    public void TrayWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (item == null) return;

        if (IsReadyBowl(item))
        {
            if (!IsEmpty()) return;
            MoveDoughFromBowl((Bowl)item);
        }
        else if (IsFlavor(item) && HasDough())
        {
            ApplyFlavor(item);
        }
        else if (IsShape(item) && HasDough())
        {
            ApplyShape(item);
        }
    }
}
