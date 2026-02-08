using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Text scoreText;
    public Text levelText;
    public Text linesText;

    public void UpdateStats(int score, int level, int lines)
    {
        if (scoreText != null) scoreText.text = $"SCORE\n{score}";
        if (levelText != null) levelText.text = $"LEVEL\n{level}";
        if (linesText != null) linesText.text = $"LINES\n{lines}";
    }
}
