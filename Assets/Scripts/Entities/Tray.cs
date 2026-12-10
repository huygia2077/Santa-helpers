using UnityEngine;
using Mirror;
using System.Collections.Generic;

public class Tray : HoldableItem
{
    [Header("Sprite states")]
    [Tooltip("[0] - Empty Tray, [1] - Filled Tray, [2] - Proccessed Dough")]
    public List<Sprite> spriteStates = new List<Sprite>();
    public SpriteRenderer cookieSr;

    public bool hasDough = false;
    public Color color;
    public Sprite shape;


    void Start()
    {
        color=Config.doughColor;
    }
    bool IsDough(HoldableItem item)
    {
        return item.Is(ItemName.DYNAMIC_BOWL) && item is Bowl && ((Bowl)item).IsDone() && !hasDough;
    }
    bool IsColorable(HoldableItem item)
    {
        return (
            (item.Is(ItemName.DYNAMIC_VANI) ||
            item.Is(ItemName.DYNAMIC_COFFEE) ||
            item.Is(ItemName.DYNAMIC_CHOCOLATE))
            && color==Config.doughColor
            && hasDough
        );
    }
    bool IsShapable(HoldableItem item)
    {
        return (
            (item.Is(ItemName.DYNAMIC_CIRCLE) ||
            item.Is(ItemName.DYNAMIC_SQUARE) ||
            item.Is(ItemName.DYNAMIC_HUMAN) )
            && hasDough
        );
    }


    public bool Proccessed()
    {
        return color!=Config.doughColor && shape!=null;
    }

    void SetSprite()
    {
        // if(spriteStates.Count == 0) return;

        if(!hasDough)
        {
            // sr.sprite = spriteStates[0];
            cookieSr.color = new Color(1,1,0,0);

        }
        else
        {
            cookieSr.color = color;

            if(shape!=null)
            {
                cookieSr.sprite = shape;
            }
            
            // sr.sprite = spriteStates[1];
        }
    }

    public bool IsHasSomething()
    {
        return hasDough;
    }
    public bool IsEmpty()
    {
        return !hasDough;
    }

    [Server]
    public void ClearTray()
    {
        RpcClearTray();
    }

    [ClientRpc]
    private void RpcClearTray()
    {
        hasDough = false;
        color = Config.doughColor;
        shape = null;
        SetSprite();
    }

    public override void Touched(Player source)
    {

        if (source == null || source.hand.IsFree()) return;

        HoldableItem item = source.hand.holdingObject;

        if (!IsDough(item) && !IsColorable(item) && !IsShapable(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if(source==null || source.hand.IsFree()) return;
        HoldableItem holding = source.hand.holdingObject;

        if (IsDough(holding) && holding is Bowl)
        {
            Bowl bowl = (Bowl)holding;
            bowl.ClearBowl();
            RpcGetDough(holding);
        }
        else if (IsColorable(holding))
        {
            RpcColoring(holding); 
        }
        else if (IsShapable(holding))
        {
            RpcShaping(holding);
        }

    }

    [ClientRpc]
    public void RpcGetDough(HoldableItem item)
    {
        hasDough = true;
        SetSprite();
    }

    [ClientRpc]
    public void RpcColoring(HoldableItem item)
    {
        color = item.GetSr().color;
        SetSprite();
    }

    [ClientRpc]
    public void RpcShaping(HoldableItem item)
    {
        shape = item.GetSr().sprite;
        SetSprite();
    }

}