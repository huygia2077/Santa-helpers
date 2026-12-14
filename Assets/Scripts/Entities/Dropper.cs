using System.Collections;
using Mirror;
using UnityEngine;
using System;

public class Dropper : NetworkBehaviour
{
    public static Dropper instance { get; private set; }

    [SyncVar]
    public string dropChain = "";

    [Header("Prefabs")]
    [SerializeField] private HoldableItem screwPrefab;
    [SerializeField] private HoldableItem nutPrefab;

    [Header("Drop Settings")]
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float dropSpeed = 5f;
    [SerializeField] private float fanAngle = 60f;
    [SerializeField] private float dropGapTime = 0.25f;

    public event Action OnDropFinished;

    public bool CanDrop()
    {
        return dropCoroutine == null && !string.IsNullOrEmpty(dropChain);
    }


    private Coroutine dropCoroutine;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
    }

    [Server]
    public void PushDropChain(string dropChain)
    {
        this.dropChain = dropChain ?? "";
    }

    [Server]
    public void AddDropChain(string extraChain)
    {
        if (string.IsNullOrEmpty(extraChain)) return;
        dropChain += extraChain;
    }

    [Server]
    public bool StartDrop()
    {
        if (!CanDrop()) return false;
        dropCoroutine = StartCoroutine(DropRoutine());
        return true;
    }

    [Server]
    private IEnumerator DropRoutine()
    {
        while (!string.IsNullOrEmpty(dropChain))
        {
            char symbol = dropChain[0];
            dropChain = dropChain.Substring(1);

            SpawnAndLaunch(symbol);

            if (!string.IsNullOrEmpty(dropChain) && dropGapTime > 0f)
            {
                yield return new WaitForSeconds(dropGapTime);
            }
        }

        dropCoroutine = null;
        OnDropFinished?.Invoke();
    }


    [Server]
    private void SpawnAndLaunch(char symbol)
    {
        HoldableItem prefab = GetPrefab(symbol);
        if (prefab == null) return;

        Vector3 spawnPos = dropPoint != null ? dropPoint.position : transform.position;
        HoldableItem piece = Instantiate(prefab, spawnPos, Quaternion.identity);
        NetworkServer.Spawn(piece.gameObject);

        Vector2 direction = GetRandomDownFanDirection();
        if (piece.TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = direction * dropSpeed;
        }
    }

    private HoldableItem GetPrefab(char symbol)
    {
        char lower = char.ToLowerInvariant(symbol);
        if (lower == 's') return screwPrefab;
        if (lower == 'n') return nutPrefab;
        return null;
    }

    private Vector2 GetRandomDownFanDirection()
    {
        float halfAngle = fanAngle * 0.5f;
        float angle = UnityEngine.Random.Range(-halfAngle, halfAngle);
        return Quaternion.Euler(0f, 0f, angle) * Vector2.down;
    }
}
