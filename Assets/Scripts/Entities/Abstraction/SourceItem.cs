using UnityEngine;
using Mirror;

public class SourceItem : Item
{
    [SerializeField] private HoldableItem givingItem;

    public override void Picked(IHolder holder)
    {
        if (holder == null || !holder.IsFree()) return;

        if (holder is NetworkBehaviour nb)
        {
            CmdPicked(nb.netIdentity);
        }
    }
    
    [Command(requiresAuthority = false)]
    private void CmdPicked(NetworkIdentity holderIdentity)
    {
        if (givingItem == null || holderIdentity == null) return;
        if (!holderIdentity.TryGetComponent(out IHolder holder) || !holder.IsFree()) return;

        HoldableItem spawnedItem = Instantiate(givingItem, holderIdentity.transform.position, Quaternion.identity);

        if (holderIdentity.connectionToClient != null)
        {
            NetworkServer.Spawn(spawnedItem.gameObject, holderIdentity.connectionToClient);
        }
        else
        {
            NetworkServer.Spawn(spawnedItem.gameObject);
        }

        spawnedItem.PickOnServer(holderIdentity);
    }
}
