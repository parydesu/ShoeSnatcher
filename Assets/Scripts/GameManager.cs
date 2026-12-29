using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum GameState { Menu, Countdown, Playing, Interrupted, GameOver }

public class GameManager : MonoBehaviour {
    public GameConfig gameConfig;
    public SpawnManager spawnManager;
    public ScoreManager scoreManager;
    public PushDragController pushDragController;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI announceText;

    public GameState currentState = GameState.Menu;
    public readonly List<Kid> eliminationOrder = new List<Kid>();
    private float currentTime;

    void Start() {
        currentTime = gameConfig.matchDuration;
        ShowTime();
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown() {
        currentState = GameState.Countdown;
        AudioManager.Play(Sfx.Count); // کل فایل شمارش، فقط یه بار
        for (int i = 3; i > 0; i--) {
            Announce(i.ToString());
            yield return new WaitForSeconds(1f);
        }
        Announce("");
        currentState = GameState.Playing;
    }

    void Update() {
        if (currentState != GameState.Playing) return;

        currentTime = Mathf.Max(0f, currentTime - Time.deltaTime);
        ShowTime();
        if (currentTime <= 0f) EndGame();
    }

    void ShowTime() {
        int seconds = Mathf.CeilToInt(currentTime);
        timerText.text = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
    }

    void Announce(string message) {
        announceText.text = message;
        announceText.gameObject.SetActive(message != "");
    }

    public void HandleElimination(Kid loser) {
        eliminationOrder.Add(loser);
        AudioManager.Play(Sfx.Out);
        pushDragController.Cancel();
        StartCoroutine(Interruption(loser));
    }

    IEnumerator Interruption(Kid loser) {
        currentState = GameState.Interrupted;
        Announce(loser.DisplayName + " OUT!");
        yield return new WaitForSeconds(2f);

        spawnManager.RebuildCircle();
        if (spawnManager.activeKids.Count <= 1) {
            EndGame();
            yield break;
        }
        yield return Countdown();
    }

    void EndGame() {
        currentState = GameState.GameOver;
        pushDragController.Cancel();
        Announce("");
        AudioManager.Play(Sfx.Win);
        scoreManager.ShowFinalRankings();
    }
}