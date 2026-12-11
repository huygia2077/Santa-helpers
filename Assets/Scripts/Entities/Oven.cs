using Mirror;
using UnityEngine;

public class Oven : Item, IHolder
{
    private enum OvenColorState
    {
        EMPTY,
        COOKING,
        OVERCOOK
    }

    [field: SerializeField] public HoldableItem holdingObject { get; set; }
    [field: SerializeField] public Transform holdTransform { get; private set; }

    public IHolder holder => this;

    public float cookingTimer = 0f;

    [SyncVar(hook = nameof(OnColorStateChanged))]
    private OvenColorState colorState = OvenColorState.EMPTY;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        cookingTimer = Config.cookingCooldown;
        colorState = OvenColorState.EMPTY;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        SetSprite();
    }

    public void SetSprite()
    {
        if (sr == null) return;

        if (colorState == OvenColorState.EMPTY)
        {
            sr.color = Color.white;
        }
        else if (colorState == OvenColorState.COOKING)
        {
            sr.color = new Color(0.55f, 0.27f, 0.07f, 1f);
        }
        else
        {
            sr.color = Color.red;
        }
    }

    private void OnColorStateChanged(OvenColorState oldValue, OvenColorState newValue)
    {
        SetSprite();
    }

    public bool HasDough()
    {
        return holdingObject is Dough;
    }

    public bool IsEmpty()
    {
        return holdingObject == null;
    }

    bool IsProccessedTray(HoldableItem item)
    {
        if (item == null) return false;
        return item.Is(ItemName.DYNAMIC_TRAY) && item is Tray tray && tray.IsDoughProccessed() && IsEmpty();
    }

    bool IsEmptyTray(HoldableItem item)
    {
        if (item == null) return false;
        return item.Is(ItemName.DYNAMIC_TRAY) && item is Tray tray && tray.IsEmpty() && HasDough();
    }

    bool CanTakeOut()
    {
        if (!HasDough()) return false;
        Dough dough = (Dough)holdingObject;
        return dough.IsCooked() || dough.IsOvercooked();
    }

    [ServerCallback]
    private void Update()
    {
        if (!HasDough()) return;

        cookingTimer -= Time.deltaTime;
        Dough dough = (Dough)holdingObject;

        if (cookingTimer <= 0f)
        {
            if (!dough.IsCooked() && !dough.IsOvercooked())
            {
                dough.SetDoughState(DoughState.COOKED);
            }

            if (colorState != OvenColorState.OVERCOOK)
            {
                colorState = OvenColorState.OVERCOOK;
            }
        }

        if (cookingTimer <= Config.overcookPoint && !dough.IsOvercooked())
        {
            dough.SetDoughState(DoughState.OVERCOOKED);
        }
    }

    [Server]
    void MoveDoughFromTray(Tray tray)
    {
        if (tray == null || !tray.IsDoughProccessed() || !IsEmpty()) return;

        Vector3 targetPos = holdTransform != null ? holdTransform.position : transform.position;
        if (!tray.TransferDoughTo(this.netIdentity, targetPos)) return;

        cookingTimer = Config.cookingCooldown;
        colorState = OvenColorState.COOKING;
    }

    [Server]
    void MoveDoughToTray(Tray tray)
    {
        if (tray == null || !tray.IsEmpty() || !HasDough()) return;

        Vector3 targetPos = tray.holdTransform != null ? tray.holdTransform.position : tray.transform.position;
        Dough dough = (Dough)holdingObject;
        dough.ReleaseOnServer(this.netIdentity, targetPos);
        dough.PickOnServer(tray.netIdentity);

        cookingTimer = Config.cookingCooldown;
        colorState = OvenColorState.EMPTY;
    }

    public override void Touched(Player source)
    {
        if (source == null || source.hand == null) return;

        HoldableItem item = source.hand.holdingObject;
        if (!IsProccessedTray(item) && !(IsEmptyTray(item) && CanTakeOut())) return;

        CmdTouched(source);
    }

    [Command(requiresAuthority = false)]
    public void CmdTouched(Player source)
    {
        if (source == null || source.hand == null) return;
        OvenWorking(source);
    }

    [Server]
    public void OvenWorking(Player source)
    {
        HoldableItem item = source.hand.holdingObject;
        if (item == null) return;

        if (IsProccessedTray(item))
        {
            MoveDoughFromTray((Tray)item);
        }
        else if (IsEmptyTray(item) && CanTakeOut())
        {
            MoveDoughToTray((Tray)item);
        }
    }
}
