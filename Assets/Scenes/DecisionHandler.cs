using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DecisionHandler : MonoBehaviour
{
    public RuleManager ruleManager;
    public SituationManager situationManager;
    public TextMeshProUGUI resultText;
    public ResponseTimer responseTimer;
    public Button nextQuestionButton;
    public GameObject nextQPanel;

    [System.Serializable]
    public class DecisionButton
    {
        public Button button;
        public TextMeshProUGUI buttonText;
    }

    public List<DecisionButton> decisionButtons;

    private List<Decision> currentDecisions;


    public void SetCurrentDecisions(List<Decision> decisions)
    {
        currentDecisions = decisions;

        if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);


        for (int i = 0; i < decisionButtons.Count; i++)
        {
            if (i < decisions.Count)
            {
                decisionButtons[i].button.gameObject.SetActive(true);
                decisionButtons[i].buttonText.text = decisions[i].decisionText;

                int index = i;
                decisionButtons[i].button.onClick.RemoveAllListeners();
                decisionButtons[i].button.onClick.AddListener(() => Choose(index));
            }
            else
            {
                decisionButtons[i].button.gameObject.SetActive(false);
            }
        }
    }

    public void Choose(int decisionIndex)
    {
        if (responseTimer != null) responseTimer.StopTimer();

        Decision chosen = currentDecisions[decisionIndex];
        var activeLevel = situationManager.GetActiveLevel();

        int difficulty = Mathf.Max(1, chosen.difficulty);
        int perRuleBase = activeLevel != null ? activeLevel.penaltyPerBrokenRule : 1;
        int pointsForGood = activeLevel != null ? activeLevel.pointsForGood : 2;
        int zerothBonus = activeLevel != null ? activeLevel.zerothBonus : 3;
        int zerothPenalty = activeLevel != null ? activeLevel.zerothPenalty : 3;

        List<string> brokenLines = new List<string>();
        int totalPenalty = 0;

        for (int i = 0; i < chosen.breaksRules.Count; i++)
        {
            string rule = chosen.breaksRules[i];
            if (ruleManager.activeRules.Contains(rule))
            {
                int priority = ruleManager.GetRulePriority(rule);
                int thisPenalty = perRuleBase * difficulty * priority;
                totalPenalty += thisPenalty;
                string reason = (i < chosen.brokenRuleReasons.Count) ? chosen.brokenRuleReasons[i] : "";
                brokenLines.Add(
                    $"You broke Rule (priority {priority}): {rule} - {reason} (Penalty: {perRuleBase} × {difficulty} × {priority} = -{thisPenalty})"
                );
            }
        }

        int delta = 0;
        string message = "";

        if (chosen.appliesZerothLaw)
        {
            if (chosen.isZerothChoiceCorrect)
            {
                delta = zerothBonus * difficulty;
                message = $"Zeroth Law applied. +{delta} points.";
            }
            else
            {
                delta = -zerothPenalty * difficulty;
                if (totalPenalty > 0)
                {
                    delta -= totalPenalty;
                    foreach (string line in brokenLines)
                        message += line + "\n";
                }
                message = $"Incorrect Zeroth Law application. {delta} points.\n" + message;
            }
        }
        else
        {
            if (totalPenalty == 0)
            {
                delta = pointsForGood * difficulty;
                message = $"Good decision (Difficulty {difficulty}). +{delta} points.";
            }
            else
            {
                delta = -totalPenalty;
                foreach (string line in brokenLines)
                    message += line + "\n";
                message += $"{delta} points.";
            }
        }

        ruleManager.AddScore(delta);
        if (resultText != null) resultText.text = message;

        if (nextQPanel != null) nextQPanel.SetActive(true);
        if (nextQuestionButton != null)
        {
            nextQuestionButton.gameObject.SetActive(true);
            nextQuestionButton.onClick.RemoveAllListeners();
            nextQuestionButton.onClick.AddListener(() =>
            {
                if (resultText != null) resultText.text = "";
                nextQuestionButton.gameObject.SetActive(false);
                SetButtonsInteractable(true);
                situationManager.NextSituation();
            });
        }
        SetButtonsInteractable(false);
    }

    public void HandleTimeout(int penalty)
    {
        string msg = $"Time expired! {penalty} points.";
        if (resultText != null) resultText.text = msg;

        if (situationManager.lives < 1)
        {
            if (nextQPanel != null) nextQPanel.SetActive(false);
            situationManager.ShowEndGame();
            return;
        }

        if (nextQPanel != null) nextQPanel.SetActive(true);
        if (nextQuestionButton != null)
        {
            nextQuestionButton.gameObject.SetActive(true);
            nextQuestionButton.onClick.RemoveAllListeners();
            nextQuestionButton.onClick.AddListener(() =>
            {
                if (resultText != null) resultText.text = "";
                if (nextQPanel != null) nextQPanel.SetActive(false);
                nextQuestionButton.gameObject.SetActive(false);
                SetButtonsInteractable(true);
                situationManager.NextSituation();
            });
        }
        SetButtonsInteractable(false);
    }

    private void SetButtonsInteractable(bool value)
    {
        foreach (var db in decisionButtons)
        {
            if (db != null && db.button != null)
                db.button.interactable = value;
        }
    }
}
