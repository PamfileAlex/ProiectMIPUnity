using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerMovement movement;
    public float restartDelay = 0.5f;
    public GameObject completeLevelUI;

    private Text GameOverText;

    public void EndGame() {
        Debug.Log("Game Over");
        GameOverText.enabled = true;
        //GameOverText.CrossFadeAlpha(0.0f, 0.5f, false);
        Invoke("Restart", restartDelay);
    }

    public void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void CompleteLevel() {
        movement.enabled = false;
        completeLevelUI.SetActive(true);
        //Cursor.visible = true;
        Invoke("Restart", restartDelay);
    }

    void Awake() {
        GameOverText = GameObject.Find("GameOverText").GetComponent<UnityEngine.UI.Text>();
        GameOverText.enabled = false;
    }
}
