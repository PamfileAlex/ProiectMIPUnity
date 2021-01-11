using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAnimation : MonoBehaviour
{
    public float maxY = 0.5f;
    public float minY = -0.5f;
    public float pos = 0.01f;

    void Update()
    {
        if(gameObject.transform.position.y > maxY || gameObject.transform.position.y < minY){
            pos = -pos;
        }
        transform.Translate(0, pos, 0);
    }
}
