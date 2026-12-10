using UnityEngine;
using Mirror;

public class Oven : Item
{
    [field:SerializeField] HoldableItem holding;
    public float cookingTimer = 0;

    void Start()
    {
        cookingTimer = Config.cookingCooldown;
    }

    public bool IsEmpty()
    {
        return holding==null;
    }

    bool IsProccessedDough(HoldableItem item)
    {
        return 
        (
            item.Is(ItemName.DYNAMIC_TRAY) && item is Tray &&( (Tray)item).Proccessed() && IsEmpty()
        );
    }

    bool IsEmptyTray(HoldableItem item)
    {
        return
        (

            item.Is(ItemName.DYNAMIC_TRAY) && item is Tray && ( (Tray)item).IsEmpty() && !IsEmpty()

        );
    }

    public override void Touched(Player source)
    {
        if(source==null || source.hand.IsFree()) return;
        
        HoldableItem item = source.hand.holdingObject;

        if(!IsProccessedDough(item)) return;
        if (!IsEmptyTray(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    void CmdTouched(Player source)
    {
        RpcTouched(source);
    }
    [ClientRpc]
    void RpcTouched(Player source)
    {

        if (!source.hand.holdingObject.Is(ItemName.DYNAMIC_DOUGH)) return;

        // logic of coocking here, idk! :)
    }
}