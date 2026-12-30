using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class GiftBox : HoldableItem, IStorager
{
    [SyncVar(hook = nameof(OnStateChanged))]
    public GBState giftBoxState = GBState.FREE;

    public readonly SyncList<uint> storedNetIds = new SyncList<uint>();

    [Header("Visual")]
    [SerializeField] private Sprite freeBoxSprite;
    [SerializeField] private Sprite packagedBoxSprite;

    public override void OnStartClient()
    {
        base.OnStartClient();
        SetSprite();
    }

    private void OnStateChanged(GBState oldState, GBState newState)
    {
        SetSprite();
    }

    private void SetSprite()
    {
        SpriteRenderer renderer = GetSr();
        if (renderer == null) return;

        Sprite target = (giftBoxState == GBState.PACKAGED) ? packagedBoxSprite : freeBoxSprite;
        if (target != null)
        {
            renderer.sprite = target;
        }
    }

    // --- API trạng thái riêng của GiftBox ---
    public bool IsFreeState() => giftBoxState == GBState.FREE;
    public bool IsPackaged() => giftBoxState == GBState.PACKAGED;

    [Server]
    public void SetGiftBoxState(GBState newState)
    {
        giftBoxState = newState;
    }

    // --- Triển khai IStorager ---
    public bool IsStorageEmpty() => storedNetIds.Count == 0;
    public int GetStoredCount() => storedNetIds.Count;

    public List<HoldableItem> GetStoredItems()
    {
        List<HoldableItem> items = new List<HoldableItem>();
        var spawnedDict = NetworkServer.active ? NetworkServer.spawned : NetworkClient.spawned;

        foreach (uint netId in storedNetIds)
        {
            if (spawnedDict.TryGetValue(netId, out NetworkIdentity identity))
            {
                if (identity != null && identity.TryGetComponent(out HoldableItem item))
                {
                    items.Add(item);
                }
            }
        }

        return items;
    }

    public bool CanCollectFrom(HoldableItem target)
    {
        if (target == null || target == this || !IsFreeState()) return false;

        // 1. Lấy Cookie từ trên Tray
        if (target is Tray tray && tray.HasDough())
        {
            Dough trayDough = (Dough)tray.holdingObject;
            return trayDough.IsCooked() && !trayDough.IsOvercooked();
        }

        // 2. Lấy Cookie (Dough) đơn lẻ nằm trực tiếp trên bàn
        if (target is Dough standaloneDough)
        {
            return !standaloneDough.isLocked && standaloneDough.IsCooked() && !standaloneDough.IsOvercooked();
        }

        // 3. Lấy CraftPiece đã ghép (>= 2 ký tự) nằm trên bàn
        if (target is CraftPiece piece)
        {
            return !piece.isLocked && !string.IsNullOrEmpty(piece.craftCode) && piece.craftCode.Length >= 2;
        }

        return false;
    }

    public void RequestCollect(Player source, HoldableItem target)
    {
        if (source == null || !CanCollectFrom(target)) return;
        CmdCollectItem(target.netIdentity);
    }

    public void RequestPop(IHolder holder, Vector3 dropPosition)
    {
        if (!isLocked || !IsFreeState() || IsStorageEmpty()) return;
        if (holder is NetworkBehaviour)
        {
            CmdPopItem(dropPosition);
        }
    }

    // --- Thả ra mặt bàn (FILO nếu có đồ, đặt hộp nếu rỗng) ---
    public override void Released(IHolder holder, Vector3 position)
    {
        if (!isLocked || holder == null) return;

        if (IsStorageEmpty() || IsPackaged())
        {
            base.Released(holder, position);
            return;
        }

        RequestPop(holder, position);
    }

    [Command(requiresAuthority = false)]
    private void CmdCollectItem(NetworkIdentity targetIdentity)
    {
        if (targetIdentity == null || !IsFreeState()) return;
        if (!targetIdentity.TryGetComponent(out HoldableItem target)) return;
        if (!CanCollectFrom(target)) return;

        CollectOnServer(target);
    }

    [Command(requiresAuthority = false)]
    private void CmdPopItem(Vector3 dropPosition)
    {
        if (!isLocked || !IsFreeState() || IsStorageEmpty()) return;
        PopItemOnServer(dropPosition);
    }

    [Server]
    private void CollectOnServer(HoldableItem target)
    {
        HoldableItem itemToStore = null;

        if (target is Tray tray)
        {
            Dough trayDough = (Dough)tray.holdingObject;
            if (tray.TransferDoughTo(this.netIdentity, transform.position))
            {
                itemToStore = trayDough;
            }
        }
        else if (target is Dough standaloneDough)
        {
            standaloneDough.PickOnServer(this.netIdentity);
            itemToStore = standaloneDough;
        }
        else if (target is CraftPiece piece)
        {
            piece.PickOnServer(this.netIdentity);
            itemToStore = piece;
        }

        if (itemToStore != null)
        {
            storedNetIds.Add(itemToStore.netId);
            RpcSetItemVisibility(itemToStore.netIdentity, false);
        }
    }

    [Server]
    private void PopItemOnServer(Vector3 dropPosition)
    {
        if (storedNetIds.Count == 0) return;

        int lastIndex = storedNetIds.Count - 1;
        uint topNetId = storedNetIds[lastIndex];
        storedNetIds.RemoveAt(lastIndex);

        if (NetworkServer.spawned.TryGetValue(topNetId, out NetworkIdentity itemIdentity))
        {
            if (itemIdentity.TryGetComponent(out HoldableItem item))
            {
                RpcSetItemVisibility(itemIdentity, true);
                item.ReleaseOnServer(this.netIdentity, dropPosition);
            }
        }
    }

    [ClientRpc]
    private void RpcSetItemVisibility(NetworkIdentity itemIdentity, bool isVisible)
    {
        if (itemIdentity == null) return;
        if (itemIdentity.TryGetComponent(out HoldableItem item))
        {
            SpriteRenderer sr = item.GetSr();
            if (sr != null) sr.enabled = isVisible;
        }
    }
}
