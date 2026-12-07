// using UnityEngine;
// using Photon.Pun;
// public class HoldableItem : Item
// {
//     private Collider2D col2d;
//     private PhotonTransformView ptv;
//     private PhotonView pv;
//     public bool isHeld = false;
//     void SetHold(bool value)
//     {
//         isHeld = value;
//     }

//     void SetCollider(bool value){
//         if (col2d==null) return;
//         col2d.enabled = value;
//     }
//     void SetPhotonTransform(bool value)
//     {
//         if (ptv==null) return;
//         ptv.enabled = value;
//     }
//     void RequestOwnership()
//     {
//         pv.RequestOwnership();
//     }
//     void Start()
//     {
//         col2d = GetComponentInChildren<Collider2D>();
//         ptv = GetComponent<PhotonTransformView>();
//         pv = GetComponent<PhotonView>();
//     }

//     public override void Touched(Player source)
//     {
        
//     }
//     public override void Picked(Player source)
//     {
//         if (isHeld) return;
        
//         RequestOwnership();
//         pv.RPC("RPC_Picked", RpcTarget.All, source.photonView.ViewID);

//     }
//     public override void Released(Player source, Vector3 position)
//     {
//         if (!isHeld) return;

//         PhotonNetwork.RemoveRPCs(pv.Owner);

//         pv.RPC(nameof(RPC_Released), RpcTarget.All, source.photonView.ViewID, position);
//     }

//     [PunRPC]
//     private void RPC_Picked(int playerViewID)
//     {
//         PhotonView playerView = PhotonView.Find(playerViewID);
//         Player player = playerView.GetComponent<Player>();

//         SetHold(true);
//         SetCollider(false);
//         SetPhotonTransform(false);

//         player.hand.Pick(this);
//     }

//     [PunRPC]
//     private void RPC_Released(int playerViewID, Vector3 position)
//     {
//         PhotonView playerView = PhotonView.Find(playerViewID);

//         if (playerView.TryGetComponent(out Player source))
//         {
//             source.hand.Drop();
//         }

//         transform.position = position;

//         SetHold(false);
//         SetCollider(true);
//         SetPhotonTransform(true);
//     }

// }