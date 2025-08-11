using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public string levelName;
    public List<Decision.Situation> situations;
    public int pointsForGood;
    public int penaltyPerBrokenRule;
    public int zerothBonus;
    public int zerothPenalty;
}

[System.Serializable]
public class GameData
{
    public List<LevelData> levels;
}
