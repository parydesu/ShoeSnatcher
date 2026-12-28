using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public GameManager gameManager;
    public SpawnManager spawnManager;
    public GameObject gameOverPanel;
    public TextMeshProUGUI firstText;
    public TextMeshProUGUI secondText;
    public TextMeshProUGUI thirdText;

    void Start() => gameOverPanel.SetActive(false);

    public void ShowFinalRankings()
    {
        // اول بازمانده‌ها (طلایی، بعد معمولی)، بعد حذف‌شده‌ها از آخر به اول
        List<Kid> survivors = spawnManager.allKids.Where(k => !k.isEliminated)
            .OrderByDescending(k => k.goldenShoesOwned)
            .ThenByDescending(k => k.normalShoesOwned)
            .ToList();
        List<Kid> ranking = survivors.Concat(Enumerable.Reverse(gameManager.eliminationOrder)).ToList();

        TextMeshProUGUI[] texts = { firstText, secondText, thirdText };
        int rank = 1;
        for (int i = 0; i < texts.Length; i++)
        {
            if (i >= ranking.Count) { texts[i].text = ""; continue; }

            bool tie = i > 0 && i < survivors.Count
                && ranking[i].goldenShoesOwned == ranking[i - 1].goldenShoesOwned
                && ranking[i].normalShoesOwned == ranking[i - 1].normalShoesOwned;
            if (!tie) rank = i + 1;
            texts[i].text = rank + ". " + ranking[i].DisplayName;
        }
        gameOverPanel.SetActive(true);
    }

    // به OnClick دکمه‌ی PLAY AGAIN
    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
