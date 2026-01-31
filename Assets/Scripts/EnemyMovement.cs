using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed = 3f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < -10f) {
            Destroy(gameObject);
        }
        transform.Translate(Vector3.left * Time.deltaTime * speed);

    }
}
