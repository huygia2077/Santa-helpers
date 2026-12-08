using UnityEngine;
using Mirror;

public class HoldableItem : Item
{
    private Collider2D col2d;
    private NetworkTransformUnreliable ntu;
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

    void Awake()
    {
        col2d = GetComponentInChildren<Collider2D>();
        ntu = GetComponent<NetworkTransformUnreliable>();
    }

    public override void Touched(Player source) { }

    public override void Picked(Player source)
    {
        if (isLocked || source == null) return;

        CmdPicked(source.netId);
    }

    public override void Released(Player source, Vector3 position)
    {
        if (!isLocked || source == null) return;

        CmdReleased(source.netId, position);
    }

    [Command(requiresAuthority = false)]
    private void CmdPicked(uint playerNetId)
    {
        if (isLocked) return;
        if (!NetworkServer.spawned.TryGetValue(playerNetId, out NetworkIdentity playerIdentity)) return;
        SetLock(true);

        netIdentity.RemoveClientAuthority();
        netIdentity.AssignClientAuthority(playerIdentity.connectionToClient);

        RpcPicked(playerNetId);
    }

    [Command(requiresAuthority = false)]
    private void CmdReleased(uint playerNetId, Vector3 position)
    {
        if (!isLocked) return;

        SetLock(false);

        netIdentity.RemoveClientAuthority();

        RpcReleased(playerNetId, position);
    }

    [ClientRpc]
    private void RpcPicked(uint playerNetId)
    {
        if (!NetworkClient.spawned.TryGetValue(playerNetId, out NetworkIdentity playerIdentity)) return;
        if (!playerIdentity.TryGetComponent(out Player player)) return;

        SetLock(true);
        SetCollider(false);
        SetNetworkTransform(false);

        player.hand.Pick(this);
    }

    [ClientRpc]
    private void RpcReleased(uint playerNetId, Vector3 position)
    {
        if (NetworkClient.spawned.TryGetValue(playerNetId, out NetworkIdentity playerIdentity))
        {
            if (playerIdentity.TryGetComponent(out Player source))
            {
                source.hand.Drop();
            }
        }

        transform.position = position;

        SetLock(false);
        SetCollider(true);
        SetNetworkTransform(true);
    }
}
