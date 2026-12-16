using Mirror;
using UnityEngine;

public class Dough : HoldableItem
{
    [SyncVar(hook = nameof(OnIngredientChanged))]
    private bool hasFlour;
    [SyncVar(hook = nameof(OnIngredientChanged))]
    private bool hasEgg;
    [SyncVar(hook = nameof(OnIngredientChanged))]
    private bool hasButter;
    [SyncVar(hook = nameof(OnStirChanged))]
    private int stirTimes = Config.maxStirTimes;

    [SyncVar(hook = nameof(OnFlavorChanged))]
    private ItemName flavor = ItemName.NONE;
    [SyncVar(hook = nameof(OnShapeChanged))]
    private ItemName shape = ItemName.NONE;
    [SyncVar(hook = nameof(OnStateChanged))]
    private DoughState doughState = DoughState.RAW;

    [Header("Flavor Colors")]
    [SerializeField] private Color chocolateColor = new Color(0.36f, 0.20f, 0.12f, 1f);
    [SerializeField] private Color vaniColor = new Color(0.98f, 0.93f, 0.78f, 1f);
    [SerializeField] private Color coffeeColor = new Color(0.45f, 0.28f, 0.16f, 1f);

    [Header("Shape Sprites")]
    [SerializeField] private Sprite circleSprite;
    [SerializeField] private Sprite squareSprite;
    [SerializeField] private Sprite humanSprite;

    public ItemName GetFlavor() => flavor;
    public ItemName GetShape() => shape;

    public override void OnStartClient()
    {
        base.OnStartClient();
        SetSprite();
    }

    public void SetSprite()
    {
        SpriteRenderer sr = GetSr();
        if (sr == null) return;

        if (doughState == DoughState.OVERCOOKED)
        {
            sr.color = Color.black;
        }
        else if (flavor != ItemName.NONE)
        {
            sr.color = GetFlavorColor(flavor);
        }
        else
        {
            int ingredientCount = (hasFlour ? 1 : 0) + (hasEgg ? 1 : 0) + (hasButter ? 1 : 0);
            Color orange = new Color(1f, 0.5f, 0f, 1f);
            Color baseColor = Color.Lerp(Color.white, Color.yellow, ingredientCount / 3f);

            float stirProgress = Config.maxStirTimes > 0
                ? 1f - Mathf.Clamp01((float)stirTimes / Config.maxStirTimes)
                : 1f;

            sr.color = Color.Lerp(baseColor, orange, stirProgress);
        }

        Sprite targetSprite = GetShapeSprite(shape);
        if (targetSprite != null)
        {
            sr.sprite = targetSprite;
        }
    }

    private Color GetFlavorColor(ItemName itemName)
    {
        switch (itemName)
        {
            case ItemName.DYNAMIC_CHOCOLATE: return chocolateColor;
            case ItemName.DYNAMIC_VANI: return vaniColor;
            case ItemName.DYNAMIC_COFFEE: return coffeeColor;
            default: return Color.white;
        }
    }

    private Sprite GetShapeSprite(ItemName itemName)
    {
        switch (itemName)
        {
            case ItemName.DYNAMIC_ROUND: return circleSprite;
            case ItemName.DYNAMIC_SQUARE: return squareSprite;
            case ItemName.DYNAMIC_HUMAN__SHAPED: return humanSprite;
            default: return null;
        }
    }

    private bool IsEditable()
    {
        return doughState == DoughState.RAW;
    }

    public bool IsDone()
    {
        return hasFlour && hasEgg && hasButter && stirTimes <= 0;
    }

    public bool IsFull()
    {
        return hasFlour && hasEgg && hasButter;
    }

    public bool IsDoughProccessed()
    {
        return IsDone() && flavor != ItemName.NONE && shape != ItemName.NONE;
    }

    public bool IsCooked()
    {
        return doughState == DoughState.COOKED;
    }

    public bool IsOvercooked()
    {
        return doughState == DoughState.OVERCOOKED;
    }

    public bool IsNeed(HoldableItem item)
    {
        if (!IsEditable() || item == null) return false;

        if (item.Is(ItemName.DYNAMIC_FLOUR))
        {
            return !hasFlour;
        }
        else if (item.Is(ItemName.DYNAMIC_EGG))
        {
            return !hasEgg;
        }
        else if (item.Is(ItemName.DYNAMIC_BUTTER))
        {
            return !hasButter;
        }

        return false;
    }

    private void OnStirChanged(int oldValue, int newValue)
    {
        SetSprite();
    }

    private void OnIngredientChanged(bool oldValue, bool newValue)
    {
        SetSprite();
    }

    private void OnFlavorChanged(ItemName oldValue, ItemName newValue)
    {
        SetSprite();
    }

    private void OnShapeChanged(ItemName oldValue, ItemName newValue)
    {
        SetSprite();
    }

    private void OnStateChanged(DoughState oldValue, DoughState newValue)
    {
        SetSprite();
    }

    public override void Touched(Player source)
    {
        if (source != null && source.hand != null && source.hand.holdingObject is IStorager storager)
        {
            storager.RequestCollect(source, this);
            return;
        }
    }


    [Server]
    public void ClearIngredient()
    {
        hasFlour = false;
        hasEgg = false;
        hasButter = false;
        stirTimes = Config.maxStirTimes;
        flavor = ItemName.NONE;
        shape = ItemName.NONE;
        doughState = DoughState.RAW;
    }

    [Server]
    public void Stirring()
    {
        if (!IsEditable() || stirTimes <= 0) return;

        stirTimes--;
    }

    [Server]
    public void AddIngredient(HoldableItem item)
    {
        if (!IsEditable() || item == null) return;

        if (item.Is(ItemName.DYNAMIC_FLOUR))
        {
            hasFlour = true;
        }
        else if (item.Is(ItemName.DYNAMIC_EGG))
        {
            hasEgg = true;
        }
        else if (item.Is(ItemName.DYNAMIC_BUTTER))
        {
            hasButter = true;
        }
    }

    [Server]
    public void SetFlavor(ItemName newFlavor)
    {
        if (!IsEditable() || flavor != ItemName.NONE) return;

        if (newFlavor != ItemName.DYNAMIC_CHOCOLATE &&
            newFlavor != ItemName.DYNAMIC_VANI &&
            newFlavor != ItemName.DYNAMIC_COFFEE)
        {
            return;
        }

        flavor = newFlavor;
    }

    [Server]
    public void SetShape(ItemName newShape)
    {
        if (!IsEditable()) return;

        if (newShape != ItemName.DYNAMIC_ROUND &&
            newShape != ItemName.DYNAMIC_SQUARE &&
            newShape != ItemName.DYNAMIC_HUMAN__SHAPED)
        {
            return;
        }

        shape = newShape;
    }

    [Server]
    public void SetDoughState(DoughState newState)
    {
        if (doughState == DoughState.OVERCOOKED) return;
        if (doughState == DoughState.COOKED && newState == DoughState.RAW) return;

        doughState = newState;
    }
}
