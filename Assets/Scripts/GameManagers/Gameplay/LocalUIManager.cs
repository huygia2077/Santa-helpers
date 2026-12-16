using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class LocalUIManager : MonoBehaviour
{
    public static LocalUIManager instance { get; private set; }

    [Header("Letters UI")]
    public Animator letterPanelAnim;
    public bool isSlideIn = false;
    public Transform letterContentTransform;
    public List<GameObject> letterUI = new List<GameObject>();

    [Header("Statistic UI")]
    public GameplayStatistic statisticUI;

    [Header("Timer UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image filledTimerText;

    public void UpdateTimer(string timerFormatted, float ratio)
    {
        if (timerText != null)
        {
            timerText.text = timerFormatted;
        }

        if(ratio > 0)
        {
            filledTimerText.fillAmount = ratio;
        }
    }

    public void ShowStatistic(int correctCount, int wrongCount)
    {
        if (statisticUI == null) return;

        statisticUI.Init(correctCount, wrongCount);
        statisticUI.gameObject.SetActive(true);
    }


    private void Awake()
    {
        if (instance != null) return;
        instance = this;
    }

    private void Start()
    {
        letterUI.AddRange(Resources.LoadAll<GameObject>("UI/LetterUI"));
    }

    public void LetterPanelSlider()
    {
        if (letterPanelAnim == null) return;

        if (!isSlideIn)
            letterPanelAnim.Play("LetterSlideIn");
        else
            letterPanelAnim.Play("LetterSlideOut");

        isSlideIn = !isSlideIn;
    }

    // Trả về Transform đích (ưu tiên letterContentTransform của ScrollView nếu có)
    public Transform GetLetterParent()
    {
        if (letterContentTransform != null) return letterContentTransform;
        return null;
    }

    public GameObject GetRandomLetterPrefab()
    {
        if (letterUI == null || letterUI.Count == 0) return null;
        return letterUI[Random.Range(0, letterUI.Count)];
    }
}
