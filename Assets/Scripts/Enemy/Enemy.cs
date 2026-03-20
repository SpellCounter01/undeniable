using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    idle,
    walk,
    attack,
    stagger
}

public class Enemy : MonoBehaviour
{
    public FloatValue maxHealth;
    public EnemyState currentState;
    public float health;
    public float moveSpeed;
    public GameObject drop;
    public bool HasDrop;
    public GameObject deathAnim;
    private void Awake()
    {
        health = maxHealth.initialValue;
    }

    private void TakeDmg(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            DeathAnim();
            gameObject.SetActive(false);
            if (HasDrop == true)
            {
                GameObject drope = Instantiate(drop, transform.position, Quaternion.identity);
            }
        }
    }

    private void DeathAnim()
    {
        if(deathAnim!=null)
        {
            GameObject effect = Instantiate(deathAnim, transform.position, Quaternion.identity);
            Destroy(effect, 1f);
        }
    }

    public void knock(Rigidbody2D myrigidbody2D, float time, float damage)
    {
        StartCoroutine(KbCo(myrigidbody2D, time));
        TakeDmg(damage);
    }
    private IEnumerator KbCo(Rigidbody2D myrigidbody2D, float time)
    {
        if (myrigidbody2D != null)
        {
            yield return new WaitForSeconds(time);
            myrigidbody2D.velocity = Vector2.zero;
            currentState = EnemyState.idle;
            myrigidbody2D.velocity = Vector2.zero;
        }
    }
}
