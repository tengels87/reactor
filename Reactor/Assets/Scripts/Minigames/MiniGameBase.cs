using UnityEngine;
using TMPro;

public abstract class MiniGameBase : MonoBehaviour {
    [SerializeField] protected string gameTaskStr;
    [SerializeField] private GameObject panelTask;
    [SerializeField] private TextMeshProUGUI textTask;

    protected bool isActive;

    public virtual void InitGame() {
        panelTask.SetActive(true);
        textTask.text = gameTaskStr;
    }

    public virtual void StartGame() {
        panelTask.SetActive(false);
        isActive = true;
    }

    public virtual void EndGame() {
        isActive = false;
    }

    // called by GameManager when a player presses the button
    public abstract void OnPlayerPressed(int playerId);

    // optional timeout logic
    public virtual void OnTimeExpired() {
        GameEvents.RoundDraw();
    }
}