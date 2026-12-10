using UnityEngine;
using Mirror;
using System.Collections.Generic;

public class Bowl : HoldableItem
{
    [Header("Sprite states")]
    [Tooltip("[0] - Empty Bowl, [1] - Filled Bowl, [2] Dough")]
    public List<Sprite> spriteStates = new List<Sprite>();

    [field:SerializeField]private SpriteRenderer doughSr;

    private int stirTimes = Config.maxStirTimes;
    private bool hasFlour;
    private bool hasEgg;
    private bool hasButter;


    [Server]
    public void ClearBowl()
    {
        RpcClearBowl();
    }

    [ClientRpc]
    private void RpcClearBowl()
    {
        stirTimes = Config.maxStirTimes;
        hasFlour = false;
        hasEgg = false;
        hasButter = false;
        SetSprite();
    }

    void SetSprite()
    {
        if (doughSr == null) return;

        // 1. Khi tô chưa có gì -> Ẩn phần bột đi (Alpha = 0)
        if (!hasFlour && !hasEgg && !hasButter)
        {
            doughSr.color = new Color(1, 1, 1, 0);
            return;
        }

        // 2. Tính màu pha trộn từ các nguyên liệu đã bỏ vào
        Color mixedColor = Color.black;
        int count = 0;

        if (hasFlour)
        {
            mixedColor += Color.white; // Bột màu trắng
            count++;
        }
        if (hasEgg)
        {
            mixedColor += new Color(1f, 0.5f, 0f, 1f); // Trứng màu cam
            count++;
        }
        if (hasButter)
        {
            mixedColor += Color.yellow; // Bơ màu vàng
            count++;
        }

        // Lấy trung bình cộng để ra màu pha trộn chuẩn và giữ Alpha = 1
        mixedColor /= count;
        mixedColor.a = 1f;

        // 3. Nếu đã đủ 3 món -> Chuyển màu dần từ mixedColor sang Config.doughColor theo tiến độ khuấy
        if (IsFull())
        {
            // Tính tỷ lệ tiến độ từ 0.0 (chưa khuấy) -> 1.0 (khuấy xong)
            float progress = 1f - ((float)stirTimes / Config.maxStirTimes);
            doughSr.color = Color.Lerp(mixedColor, Config.doughColor, Mathf.Clamp01(progress));
        }
        else
        {
            // Chưa đủ 3 món -> Hiển thị màu pha trộn của các nguyên liệu hiện có
            doughSr.color = mixedColor;
        }
    }

    void SetItem(HoldableItem item, Player source)
    {
        if (item.Is(ItemName.DYNAMIC_FLOUR))
        {
            hasFlour = true;
            item.gameObject.SetActive(false);
        }
        else if (item.Is(ItemName.DYNAMIC_EGG))
        {
            hasEgg = true;
            item.gameObject.SetActive(false);
        }
        else if (item.Is(ItemName.DYNAMIC_BUTTER))
        {   
            hasButter = true;
            item.gameObject.SetActive(false);
        }
        
    }
    private bool IsStired() => stirTimes <= 0;
    private bool IsIngredient(HoldableItem item)
    {
        if (item == null) return false;

        if (item.Is(ItemName.DYNAMIC_FLOUR)) return !hasFlour;
        if (item.Is(ItemName.DYNAMIC_EGG)) return !hasEgg;
        if (item.Is(ItemName.DYNAMIC_BUTTER)) return !hasButter;

        return false;
    }
    private bool IsFull()
    {
        return hasFlour && hasEgg && hasButter;
    }
    private bool IsSpoon(HoldableItem item)
    {
        if (item==null) return false;

        return item.Is(ItemName.DYNAMIC_SPOON) && IsFull() && stirTimes > 0;
    }

    public bool IsDone()
    {
        return IsFull() && IsStired();
    }
    public bool IsHasSomething()
    {
        return hasFlour || hasEgg || hasButter;
    }

    public override void Touched(Player source)
    {

        if (source == null || source.hand.IsFree()) return;

        HoldableItem item = source.hand.holdingObject;

        if (!IsIngredient(item) && !IsSpoon(item)) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if(source==null || source.hand.IsFree()) return;
        HoldableItem holding = source.hand.holdingObject;

        if (IsIngredient(holding))
        {
            holding.ReleaseOnServer(source, transform.position);
            RpcTouched(source, holding);
        }
        else if (IsSpoon(holding))
        {
            RpcStirring();
        }

    }

    [ClientRpc]
    public void RpcTouched(Player source, HoldableItem item)
    {
        SetItem(item, source);
        SetSprite();
    }

    [ClientRpc]
    public void RpcStirring()
    {
        stirTimes --;
        SetSprite();
    }

}