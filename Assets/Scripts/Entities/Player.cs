// using UnityEngine;
// using UnityEngine.InputSystem;
// using Photon.Pun;
// using TMPro;

// public class Player : MonoBehaviourPun
// {
//     private Rigidbody2D rb;
//     [Header("Movement")]
//     public float speed = 5f;
//     [Header("Nickname")]
//     public TMP_Text nicknameText;
//     [Header("Handle")]
//     public PlayerHand hand;
//     [field: SerializeField] public float interactRange {get; private set;}

//     void Start()
//     {
//         DontDestroyOnLoad(gameObject);
//         GetComponents();
//         AssignName();
//     }

//     void GetComponents()
//     {
//         rb = GetComponent<Rigidbody2D>();
//     }
//     void AssignName()
//     {
//         nicknameText.text = photonView.Owner.NickName;
//     }

//     void Update()
//     {
//         Movement();
//         Controll();
//     }

//     void Movement()
//     {
//         if (photonView.IsMine == false)
//         {
//             return;
//         }

//         float moveX = 0f;
//         float moveY = 0f;

//         if (Keyboard.current.wKey.isPressed)
//         {
//             moveY = 1f;
//         }
//         else if (Keyboard.current.sKey.isPressed)
//         {
//             moveY = -1f;
//         }

//         if (Keyboard.current.dKey.isPressed)
//         {
//             moveX = 1f;
//         }
//         else if (Keyboard.current.aKey.isPressed)
//         {
//             moveX = -1f;
//         }

//         Vector2 moveDirection = new Vector2(moveX, moveY).normalized;

//         rb.linearVelocity = moveDirection * speed;
//     }

//     void Controll()
//     {
//         if(Mouse.current.leftButton.wasPressedThisFrame)
//         {
//             InteractItem();
//         }
//     }

//     void InteractItem()
//     {
//         if(ObjectDetector.instance == null) return;

//         Vector3 mousePos = Calculator.GetMousePos();

//         Item item = ObjectDetector.instance.GetObject(this, mousePos);

//         if(hand.IsFree() && item != null)
//         {
//             item.Picked(this);
//             return;
//         }

//         if(!hand.IsFree())
//         {
//             if(item!= null)
//             {
//                 item.Touched(this);
//             }
//             else
//             {
//                 if(!Calculator.IsInsideCircle(transform.position, interactRange, mousePos)) return;
//                 if(GridManager.instance.HasItemOnTable(mousePos)) return;
                
//                 hand.holdingObject.Released(this, GridManager.instance.GetTableCenterWorld(mousePos));
//             }
//         }
//     }
// }
