using UnityEngine;
using Mirror;

public class Oven : Item
{
    [field:SerializeField] HoldableItem holding;

    public override void Touched(Player source)
    {
        if(source==null || source.hand.IsFree()) return;

        CmdTouched(source);
    }
    public override void Picked(Player source)
    {
        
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