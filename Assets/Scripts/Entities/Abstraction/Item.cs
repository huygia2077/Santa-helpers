using UnityEngine;
using Mirror;

public abstract class Item : NetworkBehaviour, IInteractable
{
    [field: SerializeField] public ItemName itemName { get; protected set; }

    public virtual void Touched(Player source) { }

    public virtual void Picked(IHolder holder) { }

    public virtual void Released(IHolder holder, Vector3 position) { }

    public bool Is(ItemName name)
    {
        return this.itemName == name;
    }
}
