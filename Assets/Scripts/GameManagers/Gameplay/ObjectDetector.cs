// using UnityEngine;
// using Photon.Pun;
// using System;

// public class ObjectDetector : MonoBehaviourPun
// {
//     public static ObjectDetector instance { get; private set; }
//     [field:SerializeField] public LayerMask itemLayer {get; private set;}

//     private void Awake()
//     {
//         instance = this;
//     }

//     public Item GetObject(Player source, Vector3 position)
//     {
//         if (source == null) return null;

//         if (Vector2.Distance(source.transform.position, position) > source.interactRange)
//         {
//             return null;
//         }

//         Collider2D hit = Physics2D.OverlapPoint(position, itemLayer);

//         if (hit == null) return null;

//         return hit.TryGetComponent(out Item item) ? item : hit.GetComponentInParent<Item>();
//     }

// }
