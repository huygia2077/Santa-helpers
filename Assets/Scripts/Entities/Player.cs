using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;
using TMPro;
using System;

public class Player : NetworkBehaviour, IHolder
{
    private Rigidbody2D rb;
    [Header("Movement")]
    public float speed = 5f;
    [Header("Nickname")]
    public TMP_Text nicknameText;
    [Header("Player Hand")]
    public HoldableItem holdingObject { get; set; }
    [field:SerializeField]public Transform holdTransform {get; set;}
    public IHolder hand => this;

    [field: SerializeField] public float interactRange {get; private set;}

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        GetComponents();
        SetNickname();
    }

    void SetNickname()
    {
        if (isOwned)
        {
            CmdSetNickname(Prefs.GetString(PKey.NICKNAME));
        }
    }

    [Command]
    void CmdSetNickname(string newName)
    {
        RpcSetNickname(newName);
    }

    [ClientRpc]
    void RpcSetNickname(string newName)
    {
        nicknameText.text = newName;
    }

    void GetComponents()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Movement();
        Controll();
    }

    void Movement()
    {
        if (!isOwned)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            return;
        }

        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current.wKey.isPressed)
        {
            moveY = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            moveY = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            moveX = 1f;
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            moveX = -1f;
        }

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;

        rb.linearVelocity = moveDirection * speed;
    }

    void Controll()
    {
        if (isOwned == false)
        {
            return;
        }

        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            InteractItem();
        }
    }

    void InteractItem()
    {
        if(ObjectDetector.instance == null) return;

        Vector3 mousePos = Calculator.GetMousePos();

        Item item = ObjectDetector.instance.GetObject(this, mousePos);

        if(hand.IsFree() && item != null)
        {
            item.Picked(this);
            return;
        }

        if(!hand.IsFree())
        {
            if(item!= null)
            {
                item.Touched(this);
            }
            else
            {
                if(!Calculator.IsInsideCircle(transform.position, interactRange, mousePos)) return;
                if(!GridManager.instance.IsOnTable(mousePos)) return;
                if(GridManager.instance.HasItemOnTable(mousePos)) return;
                
                hand.holdingObject.Released(this, GridManager.instance.GetTableCenterWorld(mousePos));
            }
        }
    }
}
