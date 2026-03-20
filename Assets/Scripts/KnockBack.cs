using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class KnockBack : MonoBehaviour
{
    public float power;
    public float time;
    public float damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("enemy") || collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("boss"))
        {
            Rigidbody2D hit = collision.GetComponent<Rigidbody2D>();
            if (hit != null)
            {
                Vector3 diff = hit.transform.position - transform.position;
                diff = diff.normalized * power;
                //hit.AddForce(diff, ForceMode2D.Impulse); | DOMove faz um trabalho melhor!
                hit.DOMove(hit.transform.position + diff, time);
                if (collision.gameObject.CompareTag("enemy") && collision.isTrigger)
                {
                    hit.GetComponent<Enemy>().currentState = EnemyState.stagger;
                    collision.GetComponent<Enemy>().knock(hit, time, damage);
                    collision.GetComponent<NormalEnemy>().gothit=true;
                }
                if (collision.gameObject.CompareTag("boss") && collision.isTrigger)
                {
                    hit.GetComponent<Enemy>().currentState = EnemyState.stagger;
                    collision.GetComponent<Enemy>().knock(hit, time, damage);
                    collision.GetComponent<MeleeEnemy>().gothit = true;
                }
                if (collision.gameObject.CompareTag("Player") && collision.isTrigger)
                {
                    if (collision.GetComponent<CharMov>().currentState != PlayerState.stagger && collision.GetComponent<CharMov>().currentState != PlayerState.dash)
                    {
                        hit.GetComponent<CharMov>().currentState = PlayerState.stagger;
                        collision.GetComponent<CharMov>().Knock(time, damage);
                    }
                }

            }
        }
    }


}
