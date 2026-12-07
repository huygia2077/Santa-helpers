// using UnityEngine;

// public class PlayerHand : MonoBehaviour
// {
//     public HoldableItem holdingObject {get; private set;}

//     public bool IsFree()
//     {
//         return holdingObject == null;
//     }
//     public void Drop()
//     {
//         holdingObject.transform.parent = null;
//         holdingObject = null;
//     }
//     public void Pick(HoldableItem holdableItem)
//     {
//         holdingObject = holdableItem;
//         holdingObject.transform.SetParent(transform);
//         holdingObject.transform.localPosition = Vector3.zero;
//     }
// }
