using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class ResultManager : MonoBehaviour
{
    // 各順位のUIをまとめるためのクラス
    [System.Serializable]
    public class RankUIElements
    {
        public TextMeshProUGUI scoreText;
        public Image avatarImage;
    }

    [Header("UIの紐付け")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private RankUIElements rank1st;
    [SerializeField] private RankUIElements rank2nd;
    [SerializeField] private RankUIElements rank3rd;

    [Header("制御対象のオブジェクト")]
    [SerializeField] private GameObject gamePlayUI;


    void Start()
    {
        // 最初は非表示にしておく
        resultPanel.SetActive(false);
    }

    // ゲーム終了時にこれを呼ぶ
    public void ShowResult(int playerScore, int npc1Score, int npc2Score)
    {
        resultPanel.SetActive(true);

        // 1. ゲーム中のUIを非表示にする
        if (gamePlayUI != null) gamePlayUI.SetActive(false);

        // 2. プレイヤーの動きを止める
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.SetActive(false);

        // スコアをリスト化して大きい順に並び替え
        List<int> scores = new List<int> { playerScore, npc1Score, npc2Score };
        scores.Sort();
        scores.Reverse(); // [最大値, 中間値, 最小値] の順になる

        // UIに反映
        rank1st.scoreText.text = $"{scores[0]}pt";
        rank2nd.scoreText.text = $"{scores[1]}pt";
        rank3rd.scoreText.text = $"{scores[2]}pt";
    }

    public void OnClickTitle()
    {
        // タイトルシーンを読み込む
        SceneManager.LoadScene("TitleScene");
    }

    public void OnClickRetry()
    {
        // 現在のシーンを最初から読み直す
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
