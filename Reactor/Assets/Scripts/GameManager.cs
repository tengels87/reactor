using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour {
    [SerializeField] Transform gameContainer;
    [SerializeField] PlayerButton playerButton1;
    [SerializeField] PlayerButton playerButton2;
    [SerializeField] TextMeshProUGUI textScorePlayer1;
    [SerializeField] TextMeshProUGUI textScorePlayer2;
    [SerializeField] GameObject ui_player1wins;
    [SerializeField] GameObject ui_player2wins;
    [SerializeField] GameObject ui_draw;

    [SerializeField] List<MiniGameBase> miniGamePrefabs = new List<MiniGameBase>();
    [SerializeField] float roundTime = 20f;
    [SerializeField] float timerUntilNextRound = 3f;
    [SerializeField] int singleGameLoopCount = 4;

    private MiniGameBase currentGame;
    private float timer;
    private int remainingRepeats;

    private int scorePlayer1 = 0;
    private int scorePlayer2 = 0;

    void OnEnable() {
        PlayerInput.OnPlayerPressed += HandlePlayerPress;
        GameEvents.PlayerWon += EndRoundWin;
        GameEvents.PlayerLost += EndRoundLoose;
        GameEvents.RoundDraw += EndRoundDraw;
    }

    void Start() {
        StartNextRound();
    }

    void Update() {
        if (currentGame == null) return;

        if (timer <= 0) {
            currentGame.OnTimeExpired();
        } else {
            timer -= Time.deltaTime;
        }
    }
    
    private void StartNextRound() {

        // UI
        ui_player1wins.SetActive(false);
        ui_player2wins.SetActive(false);
        ui_draw.SetActive(false);
        playerButton1.reset();
        playerButton2.reset();

        timer = roundTime;

        // game
        if (remainingRepeats == 0) {

            // remoe current game
            if (currentGame != null)
                Destroy(currentGame.gameObject);

            // instantiate new
            currentGame = Instantiate(
                miniGamePrefabs[Random.Range(0, miniGamePrefabs.Count)],
                gameContainer
            );

            currentGame.InitGame();

            remainingRepeats = singleGameLoopCount - 1;
        } else {
            currentGame.StartGame();

            remainingRepeats--;
        }
    }

    void HandlePlayerPress(int playerId) {
        if (currentGame != null)
            currentGame.OnPlayerPressed(playerId);
    }

    private void EndRoundWin(int winnerId) {
        currentGame.EndGame();

        if (winnerId == 0) {
            ui_player1wins.SetActive(true);
            playerButton1.setGreen();
            changeScore(0, 1);
        } else if (winnerId == 1) {
            ui_player2wins.SetActive(true);
            playerButton2.setGreen();
            changeScore(1, 1);
        }

        Invoke(nameof(StartNextRound), timerUntilNextRound);
    }

    private void EndRoundLoose(int looserId) {
        currentGame.EndGame();

        if (looserId == 0) {
            ui_player2wins.SetActive(true);
            playerButton1.setRed();
            changeScore(1, 1);
        } else if (looserId == 1) {
            ui_player1wins.SetActive(true);
            playerButton2.setRed();
            changeScore(0, 1);
        }

        Invoke(nameof(StartNextRound), timerUntilNextRound);
    }

    private void changeScore(int playerId, int chgVal) {
        if (playerId == 0) {
            scorePlayer1 += chgVal;
            if (scorePlayer1 < 0) scorePlayer1 = 0;

            textScorePlayer1.text = "" + scorePlayer1;
        } else if (playerId == 1) {
            scorePlayer2 += chgVal;
            if (scorePlayer2 < 0) scorePlayer2 = 0;

            textScorePlayer2.text = "" + scorePlayer2;
        }
    }
    
    private void EndRoundDraw() {
        currentGame.EndGame();

        ui_draw.SetActive(true);

        Invoke(nameof(StartNextRound), timerUntilNextRound);
    }
}