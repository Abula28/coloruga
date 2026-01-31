using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public Rigidbody2D rb;
    public MaskType bulletType;

    void Start()
    {
        if (transform.position.x <= -10f)
        {
            Destroy(gameObject);
        }
        rb.velocity = -transform.right * speed;
    }


}
