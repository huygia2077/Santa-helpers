using UnityEngine;

public interface IInteractable
{
    public abstract void Touched(Player source);
    public abstract void Picked(Player source);
    public abstract void Released(Player source, Vector3 position);
}

public interface IHand
{
    public abstract void Drop();
    public abstract void Pick(HoldableItem item);
    public abstract bool IsFree();
    public abstract HoldableItem holdingObject { get; }
}