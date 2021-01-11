using UnityEngine;

public class Target : MonoBehaviour {

    public float health = 100f;

    public void TakeDamage(float amount) {
        health -= amount;
        if (health <= 0f) {
            Die();
        }
    }

    void Die() {
        MoveObject("1HealthObject", "ObjectToBeMoved", 45f);
        MoveObject("1HealthObject2", "ObjectToBeMoved2", -20f);
        Destroy(gameObject);
    }

    void MoveObject(string tag, string objectTag, float move) {
        if (gameObject.tag == tag) {
            var objectsToBeMoved = GameObject.FindGameObjectsWithTag(objectTag);
            foreach (var objectToBeMoved in objectsToBeMoved) {
                objectToBeMoved.transform.Translate(0, move, 0);
            }
        }
    }
}