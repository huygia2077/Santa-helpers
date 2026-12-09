using UnityEngine;
using Mirror;

public class SourceItem : Item
{
    [SerializeField] private HoldableItem givingItem;

    public override void Picked(Player source)
    {
        if (source == null || !source.hand.IsFree()) return;

        CmdPicked(source);
    }
    
    [Command(requiresAuthority = false)]
    private void CmdPicked(Player player)
    {
        if (givingItem == null || player == null) return;
        if (!player.hand.IsFree()) return;

        HoldableItem spawnedItem = Instantiate(givingItem, player.transform.position, Quaternion.identity);

        NetworkServer.Spawn(spawnedItem.gameObject, player.connectionToClient);

        spawnedItem.PickOnServer(player);
    }
}
