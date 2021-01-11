using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {

    public PlayerMovement movement;
    public MouseLook mouseLook;
    public float restartDelay = 0.5f;
    public GameObject completeLevelUI;

    private Text GameOverText;

    public void EndGame() {
        Debug.Log("Game Over");
        GameOverText.enabled = true;
        Invoke("Restart", restartDelay);
    }

    public void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void CompleteLevel() {
        movement.enabled = false;
        mouseLook.enabled = false;
        completeLevelUI.SetActive(true);
        Invoke("Menu", restartDelay);
    }

    void Menu() {
        SceneManager.LoadScene("Menu");
    }

    void Awake() {
        GameOverText = GameObject.Find("GameOverText").GetComponent<UnityEngine.UI.Text>();
        GameOverText.enabled = false;
    }
}
