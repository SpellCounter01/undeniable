using UnityEngine;


public class MeleeEnemy : Enemy
{
    private Rigidbody2D myrigidbody;
    public Transform target;
    public float chaseRange;
    public float attackRange;
    public Transform homePos;
    public Animator anim;
    public float attackcd;
    private float cattackcd;
    public bool gothit;

    // Start is called before the first frame update
    void Start()
    {
        currentState = EnemyState.idle;
        myrigidbody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        cattackcd = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckDistance();
        if (cattackcd != 0)
        {
            cattackcd -= 1;
        }
    }

    void CheckDistance()
    {
        if (Vector3.Distance(target.position, transform.position) <= chaseRange || gothit == true)
        {
            
            if (Vector3.Distance(target.position, transform.position) <= attackRange && cattackcd==0)
            {
                ChangeState(EnemyState.attack);
                anim.SetBool("inRange", true);
                currentState = EnemyState.attack;
                cattackcd = attackcd;
            }
            else if (currentState != EnemyState.stagger)
            {
                anim.SetBool("inRange", false);
                Vector3 temp = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
                changeAnim(temp - transform.position);
                myrigidbody.MovePosition(temp);
                ChangeState(EnemyState.walk);
                currentState = EnemyState.walk;
                anim.SetBool("wakeup", true);
            }
        }

       /* else if (Vector3.Distance(target.position, transform.position) >= attackRange)
        {
            anim.SetBool("inRange", false);
            ChangeState(EnemyState.walk);
            currentState = EnemyState.walk;
        }
        Completamente inutil, não replicar!!!
        */
        else if (Vector3.Distance(target.position, transform.position) > chaseRange)
        {
            anim.SetBool("wakeup", false);
            anim.SetBool("inRange", false);
            ChangeState(EnemyState.idle);
            currentState = EnemyState.idle;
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
            }
            else if (direction.x < 0)
            {
                setAnimF(Vector2.left);
            }
        }
        else if (Mathf.Abs(direction.x) < Mathf.Abs(direction.y))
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
