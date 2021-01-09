using UnityEngine;

public class Target : MonoBehaviour {
    
    public float health = 100f;

    public void TakeDamage(float amount) {
        health -= amount;
        if(health <= 0f){
            Die();
        }
    }

    void Die() {
        if(gameObject.tag == "1HealthObject")
        {
           var objectsToBeMoved = GameObject.FindGameObjectsWithTag("ObjectToBeMoved");
            foreach (var objectToBeMoved in objectsToBeMoved)
            {
              objectToBeMoved.transform.Translate(0, 4.4f, 0);
            }
        }
        Destroy(gameObject);
    }

}
