using UnityEngine;
using Mirror;

public abstract class Item : NetworkBehaviour, IInteractable
{
    [field: SerializeField] public ItemName ItemName { get; protected set; }
    public virtual void Touched(Player source)
    {
        
    }
    public virtual void Picked(Player source)
    {
        
    }
    public virtual void Released(Player source, Vector3 position)
    {
        
    }
}
