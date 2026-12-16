using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

[RequireComponent(typeof(NetworkIdentity))]
public class SantaSleigh : NetworkBehaviour
{
    public static SantaSleigh instance { get; private set; }

    [Header("Detection Settings")]
    [SerializeField] private Collider2D scanZone;
    [SerializeField] private float scanInterval = 2f;
    [SerializeField] private LayerMask giftBoxLayer = ~0; // Mặc định quét tất cả layer

    private readonly List<Collider2D> hitBuffer = new List<Collider2D>();
    private readonly List<GiftBox> detectedBoxes = new List<GiftBox>();
    private ContactFilter2D contactFilter;
    private bool isDelivering = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        if (scanZone == null)
        {
            scanZone = GetComponentInChildren<Collider2D>();
        }

        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(giftBoxLayer);
        contactFilter.useTriggers = true;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        StartCoroutine(ScanRoutine());
    }

    [Server]
    private IEnumerator ScanRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(scanInterval);

        while (true)
        {
            yield return wait;

            if (isDelivering) continue;
            if (scanZone == null || LetterManager.instance == null) continue;

            int requiredCount = LetterManager.instance.activeLetters.Count;
            if (requiredCount <= 0) continue;

            ScanGiftBoxesInZone();

            if (detectedBoxes.Count == requiredCount)
            {
                StartDelivery();
            }
        }
    }

    [Server]
    private void ScanGiftBoxesInZone()
    {
        hitBuffer.Clear();
        detectedBoxes.Clear();

        scanZone.Overlap(contactFilter, hitBuffer);

        foreach (Collider2D col in hitBuffer)
        {
            if (col == null) continue;

            GiftBox box = col.GetComponentInParent<GiftBox>();
            if (box != null && box.IsPackaged() && !detectedBoxes.Contains(box))
            {
                detectedBoxes.Add(box);
            }
        }
    }

    [Server]
    private void StartDelivery()
    {
        isDelivering = true;

        int correctCount = 0;
        int wrongCount = 0;

        foreach (GiftBox box in detectedBoxes)
        {
            if (box == null) continue;

            bool isMatched = LetterManager.instance.TryDeliverGiftBox(box);
            if (isMatched)
            {
                correctCount++;
            }
            else
            {
                wrongCount++;
            }

            // Hủy hộp quà trên mạng sau khi đã kiểm tra giao hàng
            NetworkServer.Destroy(box.gameObject);
        }

        detectedBoxes.Clear();

        // Gửi kết quả thống kê sang tất cả Client để bật bảng GameplayStatistic
        RpcShowStatistic(correctCount, wrongCount);

        isDelivering = false;
    }

    [ClientRpc]
    private void RpcShowStatistic(int correctCount, int wrongCount)
    {
        if (LocalUIManager.instance != null)
        {
            LocalUIManager.instance.ShowStatistic(correctCount, wrongCount);
        }
    }
}
