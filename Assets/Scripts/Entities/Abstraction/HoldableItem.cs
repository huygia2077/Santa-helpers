using UnityEngine;
using Mirror;

public class HoldableItem : Item
{
    private Collider2D col2d;
    private NetworkTransformUnreliable ntu;
    private SpriteRenderer sr;
    public bool isLocked = false;

    void SetLock(bool value)
    {
        isLocked = value;
    }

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
    void Awake()
    {
        col2d = GetComponentInChildren<Collider2D>();
        ntu = GetComponent<NetworkTransformUnreliable>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    public override void Picked(Player source)
    {
        if (isLocked || source == null) return;

        CmdPicked(source);
    }

    public override void Released(Player source, Vector3 position)
    {
        if (!isLocked || source == null) return;

        CmdReleased(source, position);
    }

    [Command(requiresAuthority = false)]
    private void CmdPicked(Player player)
    {
        if (isLocked || player == null) return;
        SetLock(true);

        netIdentity.RemoveClientAuthority();
        netIdentity.AssignClientAuthority(player.connectionToClient);

        RpcPicked(player);
    }

    [Command(requiresAuthority = false)]
    private void CmdReleased(Player player, Vector3 position)
    {
        if (!isLocked) return;

        SetLock(false);

        netIdentity.RemoveClientAuthority();

        RpcReleased(player, position);
    }

    [ClientRpc]
    private void RpcPicked(Player player)
    {
        if (player == null) return;

        SetLock(true);
        SetCollider(false);
        SetNetworkTransform(false);

        player.hand.Pick(this);
    }

    [ClientRpc]
    private void RpcReleased(Player player, Vector3 position)
    {
        if (player != null)
        {
            player.hand.Drop();
        }

        transform.position = position;

        SetLock(false);
        SetCollider(true);
        SetNetworkTransform(true);
    }

    [Server]
    public void PickOnServer(Player player)
    {
        if (isLocked || player == null) return;
        SetLock(true);
        RpcPicked(player);
    }
    [Server]
    public void ReleaseOnServer(Player player, Vector3 position)
    {
        if (!isLocked || player==null) return;
        SetLock(false);
        RpcReleased(player, position);

    }
}
