using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerMovement movement;
    public float restartDelay = 0.5f;
    public GameObject completeLevelUI;

    public void EndGame(){
        Debug.Log("Game Over");
        Invoke("Restart", restartDelay);
    }

    void Restart(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void CompleteLevel(){
        movement.enabled = false;
        completeLevelUI.SetActive(true);
    }
}
