using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Decision
{
    public string decisionText;
    public List<string> breaksRules = new List<string>();
    public List<string> brokenRuleReasons = new List<string>();

    public bool appliesZerothLaw = false;
    public bool isZerothChoiceCorrect = false;
    public int difficulty = 1;


    [System.Serializable]
    public class Situation
    {
        public string situationText;
        public List<Decision> decisions = new List<Decision>();
    }
}
