using TMPro;
using UnityEngine;

public class GameplayStatistic : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI accuracyText;
    [SerializeField] private TextMeshProUGUI pointText;

    private float accuracy;
    private int point;

    // Gọi hàm này trước khi SetActive(true) từ LocalUIManager
    public void Init(int correctCount, int wrongCount)
    {
        int total = correctCount + wrongCount;
        accuracy = total > 0 ? (float)correctCount / total : 0f;
        point = Mathf.RoundToInt(Config.maxPoint * accuracy);
    }

    private void OnEnable()
    {
        if (accuracyText != null)
        {
            accuracyText.text = $"{accuracy * 100f:0.#}%";
        }

        if (pointText != null)
        {
            pointText.text = "+" + point.ToString();
        }
    }
}
