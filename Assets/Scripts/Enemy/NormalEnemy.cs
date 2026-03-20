using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalEnemy : Enemy
{
    private Rigidbody2D myrigidbody;
    public Transform target;
    public float chaseRange;
    public float attackRange;
    public Animator anim;
    public bool gothit;
    // Start is called before the first frame update
    void Start()
    {
        currentState = EnemyState.idle;
        myrigidbody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        gothit = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckDistance();
    }

    void CheckDistance()
    {
        if (Vector3.Distance(target.position, transform.position)<= chaseRange && Vector3.Distance(target.position, transform.position)> attackRange || gothit==true)
        {
            if (currentState!=EnemyState.stagger)
            {
                Vector3 temp = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
                changeAnim(temp - transform.position);
                myrigidbody.MovePosition(temp);
                ChangeState(EnemyState.walk);
                anim.SetBool("wakeup", true);
            }
        }
        else if (Vector3.Distance(target.position, transform.position) > chaseRange)
        {
            anim.SetBool("wakeup", false);
        }
    }
    private void setAnimF(Vector2 setV)
    {
        anim.SetFloat("moveX", setV.x);
        anim.SetFloat("moveY", setV.y);
    }
    private void changeAnim(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
            {
                setAnimF(Vector2.right);
            }else if(direction.x < 0)
            {
                setAnimF(Vector2.left);
            }
        }
        else if (Mathf.Abs(direction.x)<Mathf.Abs(direction.y))
        {
            if (direction.y > 0)
            {
                setAnimF(Vector2.up);
            }
            else if (direction.y < 0)
            {
                setAnimF(Vector2.down);
            }
        }

    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState != newState)
        {
            currentState = newState;
        }
    }

}
