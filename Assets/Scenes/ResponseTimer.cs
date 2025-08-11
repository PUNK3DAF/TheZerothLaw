using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResponseTimer : MonoBehaviour
{
    public float timeLimit = 10f;
    private float timeLeft;
    private bool running;

    public Slider timerSlider; 
    public TextMeshProUGUI timerText;

    public DecisionHandler decisionHandler;
    public SituationManager situationManager;
    public RuleManager ruleManager;

    public int timeoutPenaltyMultiplier = 1;

    void Start()
    {
        if (timerSlider != null)
        {
            timerSlider.minValue = 0f;
            timerSlider.maxValue = 1f;
            timerSlider.value = 0f;
        }
        if (timerText != null) timerText.text = "";
        running = false;
    }

    void Update()
    {
        if (!running) return;

        timeLeft -= Time.deltaTime;
        if (timerSlider != null) timerSlider.value = Mathf.Clamp01(timeLeft / timeLimit);
        if (timerText != null) timerText.text = Mathf.CeilToInt(timeLeft).ToString();

        if (timeLeft <= 0f)
        {
            running = false;
            OnTimeout();
        }
    }

    public void StartTimer()
    {
        timeLeft = timeLimit;
        running = true;
        if (timerSlider != null) timerSlider.value = 1f;
        if (timerText != null) timerText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    public void StopTimer()
    {
        running = false;
        if (timerText != null) timerText.text = "";
        if (timerSlider != null) timerSlider.value = 0f;
    }

    void OnTimeout()
    {
        var level = situationManager.GetActiveLevel();
        int perRuleBase = level != null ? level.penaltyPerBrokenRule : 1;
        int penalty = -perRuleBase * timeoutPenaltyMultiplier;

        ruleManager.AddScore(penalty);

        situationManager.DecreaseLife(1);

        if (decisionHandler != null)
            decisionHandler.HandleTimeout(penalty);
    }
}
