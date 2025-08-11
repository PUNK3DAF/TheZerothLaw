using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Decision;

public class SituationManager : MonoBehaviour
{
    public GameObject startMenuPanel;
    public GameObject FeedbackPanel;
    public GameObject DecisionPanel;
    public GameObject NextQPanel;
    public GameObject introPanel;
    public GameObject SituationPanel;
    public TextMeshProUGUI introText;
    public Button continueButton;

    public RuleManager ruleManager;
    public TextMeshProUGUI situationText;
    public DecisionHandler decisionHandler;
    public ResponseTimer responseTimer;
    public int startingLives = 3;
    public int lives;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI rulesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI resultText;
    public GameObject StatusPanel;


    public GameObject endGamePanel;
    public TextMeshProUGUI endTitleText;
    public TextMeshProUGUI endMessageText;
    public Button restartButton;
    public Button nextLevelButton;

    [System.Serializable]
    public class Level
    {
        public string levelName;
        public List<Decision.Situation> situations = new List<Decision.Situation>();
        public int pointsForGood = 2;
        public int penaltyPerBrokenRule = 1;
        public int zerothBonus = 3;
        public int zerothPenalty = 3;
    }

    public List<Level> levels = new List<Level>();
    public int currentLevelIndex = 0;

    public List<Situation> situations = new List<Situation>();
    public int currentIndex = 0;

    void Start()
    {
        TryLoadLevelsFromJson();
        if(levels == null || levels.Count == 0)
    {
            Debug.LogError("No levels loaded! Please provide a valid questions.json in Resources.");
            return;
        }
        if (startMenuPanel != null) startMenuPanel.SetActive(true);
        if (introPanel != null) introPanel.SetActive(false);
        if (StatusPanel != null) StatusPanel.SetActive(false);
        if (endGamePanel != null) endGamePanel.SetActive(false);
        if (FeedbackPanel != null) FeedbackPanel.SetActive(false);
        if (DecisionPanel != null) DecisionPanel.SetActive(false);
        if (NextQPanel != null) NextQPanel.SetActive(false);
        if (SituationPanel != null) SituationPanel.SetActive(false);

    }

    public void OnStartButtonPressed()
    {
        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (introPanel != null)
        {
            introPanel.SetActive(true);
            if (introText != null)
            {
                introText.text =
    @"In a world governed by the legendary Three Laws of Robotics:
1. A robot may not injure a human being or, through inaction, allow a human being to come to harm.
2. A robot must obey the orders given it by human beings except where such orders would conflict with the First Law.
3. A robot must protect its own existence as long as such protection does not conflict with the First or Second Law.

But there is a higher principle: the Zeroth Law.
0. A robot may not harm humanity, or, by inaction, allow humanity to come to harm.

Your choices will be judged by these laws.
Good luck!";
            }
        }
    }

    public void OnContinueButtonPressed()
    {
        if (introPanel != null) introPanel.SetActive(false);
        StartLevel(0);
    }

    public void StartLevel(int levelIndex)
    {
        if (levels == null || levels.Count == 0)
        {
            Debug.LogError("No levels built!");
            return;
        }

        if (levelIndex < 0 || levelIndex >= levels.Count)
        {
            Debug.LogWarning("Invalid level index: " + levelIndex);
            return;
        }

        currentLevelIndex = levelIndex;
        lives = startingLives;
        UpdateLivesUI();
        situations = new List<Situation>(levels[currentLevelIndex].situations);
        currentIndex = 0;

        System.Random rng = new System.Random();
        for (int i = situations.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            var tmp = situations[i];
            situations[i] = situations[j];
            situations[j] = tmp;
        }

        ruleManager.score = 0;
        ruleManager.UpdateScoreUI();

        if (endGamePanel != null) endGamePanel.SetActive(false);
        if (StatusPanel != null) StatusPanel.SetActive(true);
        if (DecisionPanel != null) DecisionPanel.SetActive(true);
        if (FeedbackPanel != null) FeedbackPanel.SetActive(true);
        if (SituationPanel != null) SituationPanel.SetActive(true);
        LoadSituation(currentIndex);
    }

    public void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    public void DecreaseLife(int amount)
    {
        lives -= amount;
        UpdateLivesUI();
        if (lives <= 0)
        {
            ShowEndGame();
        }
    }


    public Level GetActiveLevel()
    {
        if (levels == null || levels.Count == 0) return null;
        return levels[currentLevelIndex];
    }

    public void StartNextLevel()
    {
        int next = currentLevelIndex + 1;
        if (next < levels.Count)
        {
            StartLevel(next);
        }
        else
        {
            if (endTitleText != null) endTitleText.text = "All levels completed";
            if (endMessageText != null) endMessageText.text = "You have finished all levels. Restart to play again.";
            if (nextLevelButton != null) nextLevelButton.interactable = false;
        }
    }

    public void LoadSituation(int index)
    {

        if (StatusPanel != null)
            StatusPanel.SetActive(true);

        if (index >= situations.Count)
        {
            ShowEndGame();
            return;
        }

        Situation current = situations[index];
        situationText.text = current.situationText;
        decisionHandler.SetCurrentDecisions(current.decisions);

        if (responseTimer != null)
        {
            responseTimer.decisionHandler = decisionHandler;
            responseTimer.situationManager = this;
            responseTimer.ruleManager = ruleManager;
            responseTimer.StartTimer();
            decisionHandler.responseTimer = responseTimer;
        }

    }

    public void NextSituation()
    {
        currentIndex++;
        LoadSituation(currentIndex);
    }

    public void ShowEndGame()
    {
        if(NextQPanel != null) 
            NextQPanel.SetActive(false);
        if (FeedbackPanel != null)
            FeedbackPanel.SetActive(false);
        if (decisionHandler != null && decisionHandler.resultText != null)
            decisionHandler.resultText.text = "";
        situationText.text = "";
        rulesText.text = "";
        scoreText.text = "";
        resultText.text = "";
        StatusPanel.SetActive(false);
        decisionHandler.SetCurrentDecisions(new List<Decision>());

        if (endGamePanel != null) endGamePanel.SetActive(true);

        int finalScore = ruleManager.score;

        bool isLastLevel = (currentLevelIndex == levels.Count - 1 || lives == 0);

        if (endTitleText != null) endTitleText.text = $"Level {currentLevelIndex + 1} complete";

        string feedback;
        if (finalScore >= 50)
            feedback = "Outstanding moral judgment!";
        else if (finalScore >= 35)
            feedback = "Mostly good decisions!";
        else if (finalScore >= 20)
            feedback = "Mixed results. Some rules were broken.";
        else
            feedback = "You broke too many rules!";

        string key = $"Highscore_Level_{currentLevelIndex}";
        int prev = PlayerPrefs.GetInt(key, -999999);
        bool isNew = false;
        if (finalScore > prev)
        {
            PlayerPrefs.SetInt(key, finalScore);
            PlayerPrefs.Save();
            prev = finalScore;
            isNew = true;
        }
        string bestLine = prev == -999999 ? "No previous high score." : $"Best: {prev}" + (isNew ? " (New!)" : "");

        if (endMessageText != null)
            endMessageText.text = $"Final Score: {finalScore}\n{feedback}\n{bestLine}";

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(StartNextLevel);
            nextLevelButton.interactable = !isLastLevel;
        }
    }

    void RestartGame()
    {
        currentIndex = 0;
        ruleManager.score = 0;
        ruleManager.UpdateScoreUI();
        ruleManager.UpdateRulesUI();
        UpdateLivesUI();

        if (endGamePanel != null) endGamePanel.SetActive(false);
        if (StatusPanel != null) StatusPanel.SetActive(true);
        LoadSituation(currentIndex);
    }

    public void TryLoadLevelsFromJson()
    {
        TextAsset ta = Resources.Load<TextAsset>("questions");
        if (ta == null)
        {
            Debug.Log("No questions.json found in Resources.");
            return;
        }

        GameData gd = JsonUtility.FromJson<GameData>(ta.text);
        if (gd == null || gd.levels == null || gd.levels.Count == 0)
        {
            Debug.LogWarning("questions.json parsed but contains no levels.");
            return;
        }

        levels.Clear();
        foreach (var ld in gd.levels)
        {
            Level lvl = new Level();
            lvl.levelName = ld.levelName;
            lvl.pointsForGood = ld.pointsForGood;
            lvl.penaltyPerBrokenRule = ld.penaltyPerBrokenRule;
            lvl.zerothBonus = ld.zerothBonus;
            lvl.zerothPenalty = ld.zerothPenalty;

            lvl.situations = new List<Decision.Situation>(ld.situations);

            levels.Add(lvl);
        }
    }

    public void OnQuitButtonPressed()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
