using UnityEngine;
using Mirror ;
using System.Collections.Generic;

public interface IInteractable
{
    void Touched(Player source);
    void Picked(IHolder holder);
    void Released(IHolder holder, Vector3 position);
}

public interface IHolder
{
    HoldableItem holdingObject { get; set; }
    Transform holdTransform { get; }

    public bool IsFree()
    {
        return holdingObject == null;
    }

    public void Drop()
    {
        if (holdingObject == null) return;
        holdingObject.transform.SetParent(null);
        holdingObject = null;
    }

    public void Pick(HoldableItem holdableItem)
    {
        if (holdableItem == null) return;
        holdingObject = holdableItem;
        holdingObject.transform.SetParent(holdTransform);
        holdingObject.transform.localPosition = Vector3.zero;
    }
}

public interface IStorager
{
    bool IsStorageEmpty();
    int GetStoredCount();
    List<HoldableItem> GetStoredItems();
    bool CanCollectFrom(HoldableItem target);
    void RequestCollect(Player source, HoldableItem target);
    void RequestPop(IHolder holder, Vector3 dropPosition);
}
