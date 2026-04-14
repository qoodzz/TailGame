using UnityEngine;
using TMPro; // TextMeshProを使うために必要

public class PlayerScore : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText; // InspectorでPointTextをドラッグ＆ドロップする

    void Start()
    {
        UpdateScoreUI();
    }

    // ポイントを加算するメソッド
    public void AddPoint(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    // UIの表示を更新する
    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }
}
