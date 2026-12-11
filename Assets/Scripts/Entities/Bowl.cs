using Mirror;
using UnityEngine;

public class Bowl : HoldableItem, IHolder
{
    public HoldableItem dough;
    [field: SerializeField] public HoldableItem holdingObject { get; set; }
    [field: SerializeField] public Transform holdTransform { get; private set; }

    public IHolder holder => this;

    bool IsIngredient(HoldableItem item)
    {
        if (item == null) return false;

        return (
            item.Is(ItemName.DYNAMIC_FLOUR) ||
            item.Is(ItemName.DYNAMIC_EGG) ||
            item.Is(ItemName.DYNAMIC_BUTTER)
        );
    }

    bool IsSpoon(HoldableItem item)
    {
        return item != null && item.Is(ItemName.DYNAMIC_SPOON);
    }

    public bool HasDough()
    {
        return holdingObject is Dough;
    }

    public bool DoughIsFull()
    {
        return HasDough() && ((Dough)holdingObject).IsFull();
    }

    public bool DoughIsNeed(HoldableItem item)
    {
        return HasDough() && ((Dough)holdingObject).IsNeed(item);
    }

    public bool DoughIsDone()
    {
        return HasDough() && ((Dough)holdingObject).IsDone();
    }

    [Server]
    void AddIngredient(HoldableItem item)
    {
        if (!HasDough()) return;
        ((Dough)holdingObject).AddIngredient(item);
    }

    public override void Touched(Player source)
    {
        if (source == null || source.hand == null) return;

        HoldableItem item = source.hand.holdingObject;
        if (!IsIngredient(item) && !IsSpoon(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        BowlWorking(source);
    }

    [Server]
    public void BowlWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (item == null) return;

        if (IsIngredient(item))
        {
            if (holdingObject == null)
            {
                CreateDough();
                if (HasDough())
                {
                    AddIngredient(item);
                    item.ConsumeOnServer(source.netIdentity);
                    NetworkServer.Destroy(item.gameObject);
                }
            }
            else if (DoughIsNeed(item))
            {
                AddIngredient(item);
                item.ConsumeOnServer(source.netIdentity);
                NetworkServer.Destroy(item.gameObject);
            }
        }
        else if (IsSpoon(item) && DoughIsFull())
        {
            ((Dough)holdingObject).Stirring();
        }
    }

    [Server]
    public void CreateDough()
    {
        HoldableItem newDough = Instantiate(dough, holdTransform.position, Quaternion.identity);
        NetworkServer.Spawn(newDough.gameObject);
        newDough.PickOnServer(this.netIdentity);
    }
}
