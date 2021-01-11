using UnityEngine;
using UnityEngine.UI;

public class PlayerCollision : MonoBehaviour {
    
    public PlayerMovement movement;
    public MouseLook mouseLook;
    public Gun gunObject;
    public float updatedDamage = 15f;

    private Text PowerUpText;
    private float timeToAppear = 2f;
    private float timeWhenDisappear;

    void Awake() {
        PowerUpText = GameObject.Find("PowerUpText").GetComponent<UnityEngine.UI.Text>();
    }

    void Update() {
        if (PowerUpText.enabled && (Time.time >= timeWhenDisappear)) {
            PowerUpText.enabled = false;
            PowerUpText.CrossFadeAlpha(1f, 0f, false);
         }

    }

    void OnCollisionEnter(Collision collisionInfo) {
        if (collisionInfo.gameObject.tag == "JumpPowerUp") {
            movement.doubleJump = true;
            PowerUpText.text = "DOUBLE JUMP";
            EnablePowerUpText();
            Destroy(collisionInfo.gameObject);
        }
        else if (collisionInfo.gameObject.tag == "SpeedPowerUp") {
            movement.doubleSpeed = true;
            PowerUpText.text = "DOUBLE SPEED";
            EnablePowerUpText();
            Destroy(collisionInfo.gameObject);
        }
        else if (collisionInfo.gameObject.tag == "GunPowerUp") {
            gunObject.UpdateDamage(updatedDamage);
            PowerUpText.text = "ONE SHOT KILL";
            EnablePowerUpText();
            Destroy(collisionInfo.gameObject);
        }
        if (collisionInfo.collider.name == "Plane") {
            movement.enabled = false;
            mouseLook.enabled = false;
            FindObjectOfType<GameManager>().EndGame();
        }
    }

    public void EnablePowerUpText() {
        PowerUpText.enabled = true;
        timeWhenDisappear = Time.time + timeToAppear;
        PowerUpText.CrossFadeAlpha(0.0f, 2f, false);
    }
}
