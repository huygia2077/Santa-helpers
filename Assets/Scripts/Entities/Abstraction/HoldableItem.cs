using Mirror;
using UnityEngine;

public class HoldableItem : Item
{
    private Collider2D col2d;
    private NetworkTransformUnreliable ntu;
    protected SpriteRenderer sr;
    protected Rigidbody2D rb;
    protected bool isSettled = false;

    [SyncVar(hook = nameof(OnLockChanged))]
    public bool isLocked = false;

    [SyncVar(hook = nameof(OnHolderChanged))]
    private NetworkIdentity currentHolder;

    [SyncVar(hook = nameof(OnDropPositionChanged))]
    private Vector3 dropPosition;

    void SetLock(bool value) => isLocked = value;

    void SetCollider(bool value)
    {
        if (col2d == null) return;
        col2d.enabled = value;
    }

    void SetNetworkTransform(bool value)
    {
        if (ntu == null) return;
        ntu.enabled = value;
    }

    public SpriteRenderer GetSr() => sr;

    protected virtual void Awake()
    {
        col2d = GetComponentInChildren<Collider2D>();
        ntu = GetComponent<NetworkTransformUnreliable>();
        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        ApplyLockState(isLocked);
        if (currentHolder != null && currentHolder.TryGetComponent(out IHolder holder))
        {
            holder.Pick(this);
        }
    }

    public override void Picked(IHolder holder)
    {
        if (isLocked || holder == null) return;
        if (holder is NetworkBehaviour nb)
        {
            CmdPicked(nb.netIdentity);
        }
    }

    public override void Released(IHolder holder, Vector3 position)
    {
        if (!isLocked || holder == null) return;
        if (holder is NetworkBehaviour nb)
        {
            CmdReleased(nb.netIdentity, position);
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdPicked(NetworkIdentity holderIdentity)
    {
        PickOnServer(holderIdentity);
    }

    [Command(requiresAuthority = false)]
    private void CmdReleased(NetworkIdentity holderIdentity, Vector3 position)
    {
        ReleaseOnServer(holderIdentity, position);
    }

    [Server]
    public void PickOnServer(NetworkIdentity holderIdentity)
    {
        if (isLocked || holderIdentity == null) return;

        SetLock(true);

        netIdentity.RemoveClientAuthority();
        if (holderIdentity.connectionToClient != null)
        {
            netIdentity.AssignClientAuthority(holderIdentity.connectionToClient);
        }

        currentHolder = holderIdentity;
        if (holderIdentity.TryGetComponent(out IHolder holder))
        {
            holder.Pick(this);
        }
    }

    [Server]
    public void ReleaseOnServer(NetworkIdentity holderIdentity, Vector3 position)
    {
        if (!isLocked) return;

        SetLock(false);
        netIdentity.RemoveClientAuthority();

        dropPosition = position;
        transform.position = position;

        if (currentHolder != null && currentHolder.TryGetComponent(out IHolder holder))
        {
            holder.Drop();
        }
        else if (holderIdentity != null && holderIdentity.TryGetComponent(out IHolder fallbackHolder))
        {
            fallbackHolder.Drop();
        }

        currentHolder = null;
    }

    [Server]
    public void ConsumeOnServer(NetworkIdentity holderIdentity)
    {
        if (!isLocked) return;

        SetLock(false);

        if (currentHolder != null && currentHolder.TryGetComponent(out IHolder holder))
        {
            holder.Drop();
        }
        else if (holderIdentity != null && holderIdentity.TryGetComponent(out IHolder fallbackHolder))
        {
            fallbackHolder.Drop();
        }

        currentHolder = null;
    }

    private void OnLockChanged(bool oldValue, bool newValue)
    {
        ApplyLockState(newValue);
    }

    private void OnHolderChanged(NetworkIdentity oldHolder, NetworkIdentity newHolder)
    {
        if (oldHolder != null && oldHolder.TryGetComponent(out IHolder prevHolder))
        {
            prevHolder.Drop();
        }

        if (newHolder != null && newHolder.TryGetComponent(out IHolder nextHolder))
        {
            nextHolder.Pick(this);
        }
    }

    private void OnDropPositionChanged(Vector3 oldPos, Vector3 newPos)
    {
        if (!isLocked)
        {
            transform.position = newPos;
        }
    }

    protected void ApplyLockState(bool locked)
    {
        SetCollider(!locked);
        SetNetworkTransform(!locked && !isSettled);
        if (rb != null)
        {
            rb.simulated = !locked;
            if (locked && rb.bodyType == RigidbodyType2D.Dynamic)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}
