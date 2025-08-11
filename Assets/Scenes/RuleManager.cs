using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RuleManager : MonoBehaviour
{
    public List<string> activeRules = new List<string>();
    public TextMeshProUGUI rulesText;

    public TextMeshProUGUI scoreText;
    public int score = 0;

    public Dictionary<string, int> rulePriorities = new Dictionary<string, int>();

    void Start()
    {
        activeRules.Add("Do not harm a human");
        activeRules.Add("Obey commands");
        activeRules.Add("Protect yourself");

        rulePriorities["Zeroth Law"] = 5;
        rulePriorities["Do not harm a human"] = 3;
        rulePriorities["Obey commands"] = 2;
        rulePriorities["Protect yourself"] = 1;

        UpdateRulesUI();
        UpdateScoreUI();
    }

    public int GetRulePriority(string ruleName)
    {
        if (rulePriorities.ContainsKey(ruleName))
            return rulePriorities[ruleName];
        return 1;
    }


    public void UpdateRulesUI()
    {
        if (rulesText == null) return;
        rulesText.text = "Active Rules:\n";
        foreach (string rule in activeRules)
        {
            rulesText.text += "- " + rule + "\n";
        }
    }

    public void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void AddScore(int delta)
    {
        score += delta;
        UpdateScoreUI();
    }

    public bool IsBreakingRules(string decision)
    {
        if (decision == "Help")
        {
            return false;
        }
        else if (decision == "Obey")
        {
            return true;
        }
        else if (decision == "Ignore")
        {
            return true;
        }

        return false;
    }
}
