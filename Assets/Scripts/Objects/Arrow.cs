using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float speed;
    public Rigidbody2D myrigidbody2D;
    public GameObject explosion;
    public bool isexplosive;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    
    public void Setup(Vector2 velocity, Vector3 direction)
    {
        myrigidbody2D.velocity = velocity.normalized * speed;
        transform.rotation = Quaternion.Euler(direction);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            if (isexplosive == true)
            {
                GameObject kaboomexplosion = Instantiate(explosion, transform.position, Quaternion.identity);
                Destroy(kaboomexplosion, .7f);
            }
            Destroy(this.gameObject);
            if (collision.gameObject.CompareTag("enemy"))
            {
                collision.GetComponent<NormalEnemy>().anim.SetBool("wakeup", true);
            }
        }
    }
}
