using UnityEngine;

public class FinishGame : MonoBehaviour {

    public GameManager gameManager;

    void OnTriggerEnter() {
        gameManager.CompleteLevel();
    }
}
