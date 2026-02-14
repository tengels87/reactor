using UnityEngine;
using UnityEngine.UI;
using System;

public class PlayerInput : MonoBehaviour {
    public static event Action<int> OnPlayerPressed;

    [Header("UI Buttons")]
    [SerializeField] private Button player1Button;
    [SerializeField] private Button player2Button;

    void Awake() {
        if (player1Button != null)
            player1Button.onClick.AddListener(() => HandleButtonPress(0));

        if (player2Button != null)
            player2Button.onClick.AddListener(() => HandleButtonPress(1));
    }

    void OnDestroy() {
        if (player1Button != null)
            player1Button.onClick.RemoveAllListeners();

        if (player2Button != null)
            player2Button.onClick.RemoveAllListeners();
    }

    private void HandleButtonPress(int playerId) {
        OnPlayerPressed?.Invoke(playerId);
    }
}