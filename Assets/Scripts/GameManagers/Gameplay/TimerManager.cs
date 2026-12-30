using System.Collections;
using Mirror;
using UnityEngine;

[RequireComponent(typeof(NetworkIdentity))]
public class TimerManager : NetworkBehaviour
{
    public static TimerManager instance { get; private set; }

    [SyncVar(hook = nameof(OnTimeChanged))]
    private float currentTime;
    private float maxTime;

    private Coroutine timerCoroutine;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        // Cập nhật UI ngay khi client kết nối hoặc vừa vào phòng
        UpdateTimerUI(currentTime);
    }

    // Đặt thời gian chỉ định (trên Server)
    [Server]
    public void SetTimer(float seconds)
    {
        currentTime = Mathf.Max(0f, seconds);
        maxTime = currentTime;
    }

    // Tự tính thời gian dựa trên số lượng Player hiện tại (trên Server)
    [Server]
    public void SetTimer()
    {
        int playerCount = NetworkManager.singleton != null
            ? Mathf.Max(1, NetworkManager.singleton.numPlayers)
            : 1;

        float calculatedTime = Config.timePerLetter * playerCount
                             - Config.timePerLetterReducingPerPlayer * (playerCount - 1);

        SetTimer(calculatedTime);
    }

    // Bắt đầu đếm lùi mỗi 1 giây/lần
    [Server]
    public void StartTimer()
    {
        StopTimer();
        timerCoroutine = StartCoroutine(CountdownRoutine());
    }

    // Dừng đếm thời gian
    [Server]
    public void StopTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    // Cộng thêm thời gian
    [Server]
    public void AddTimer(float extraSeconds)
    {
        currentTime = Mathf.Max(0f, currentTime + extraSeconds);
    }

    [Server]
    private IEnumerator CountdownRoutine()
    {
        WaitForSeconds waitOneSecond = new WaitForSeconds(1f);

        while (currentTime > 0f)
        {
            yield return waitOneSecond;
            currentTime = Mathf.Max(0f, currentTime - 1f);
        }

        timerCoroutine = null;
        OnTimerFinished();
    }

    [Server]
    private void OnTimerFinished()
    {
        // Xử lý khi hết giờ (ví dụ: kết thúc lượt giao quà / hiện bảng thống kê)
    }

    // Tự động kích hoạt trên toàn bộ Client (và Host) mỗi khi currentTime thay đổi
    private void OnTimeChanged(float oldTime, float newTime)
    {
        UpdateTimerUI(newTime);
    }

    private void UpdateTimerUI(float timeValue)
    {
        if (LocalUIManager.instance == null) return;

        string formatted = Formatter.FloatToTimer(timeValue);
        LocalUIManager.instance.UpdateTimer(formatted, (maxTime!=0)?timeValue/maxTime:0);
    }
}
