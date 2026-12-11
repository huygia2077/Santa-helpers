using UnityEngine;
using Mirror;

public class TrashBin : Item
{
    
    // bool IsIngredient(HoldableItem item)
    // {
    //     return (

    //         item.Is(ItemName.DYNAMIC_FLOUR) ||
    //         item.Is(ItemName.DYNAMIC_BUTTER) ||
    //         item.Is(ItemName.DYNAMIC_EGG)

    //     );
    // }
    // bool IsDough(HoldableItem item)
    // {
    //     return (

    //         item.Is(ItemName.DYNAMIC_BOWL) && item is Bowl && ((Bowl)item).IsHasSomething()
            
    //     );
    // }

    // bool IsProccessedDough(HoldableItem item)
    // {
    //     return (

    //         item.Is(ItemName.DYNAMIC_TRAY) && item is Tray && ((Tray)item).IsHasSomething()

    //     );
    // }

    // public override void Touched(Player source)
    // {
    //     if (source==null || source.hand.IsFree()) return;

    //     HoldableItem item = source.hand.holdingObject;

    //     if(!IsIngredient(item) && !IsDough(item) && !IsProccessedDough(item)) return;

    //     CmdTouched(source);
    // }

    // [Command(requiresAuthority = false)]
    // public void CmdTouched(Player source)
    // {
    //     if (source==null || source.hand.IsFree()) return;

    //     HoldableItem item = source.hand.holdingObject;

    //     if (IsIngredient(item))
    //     {
    //         item.ReleaseOnServer(source, transform.position);
    //         NetworkServer.Destroy(item.gameObject);
    //     }
    //     else if(IsDough(item))
    //     {
    //         Bowl bowl = (Bowl)item;
    //         bowl.ClearBowl();
    //     }
    //     else if(IsProccessedDough(item))
    //     {
    //         Tray tray = (Tray)item;
    //         tray.ClearTray();
    //     }

    // }

}