using DG.Tweening;
using System.Collections;
using UnityEngine;

public enum PlayerState
{
    walk,
    attack,
    interact,
    stagger,
    idle,
    dash
}

public class CharMov : MonoBehaviour
{
    public GameOverScreen GameOverScreen;
    public PlayerState currentState;
    public float speed;
    private Rigidbody2D myRigidbody;
    private Vector3 change;
    private Animator animator;
    public GameObject projectile;
    public FloatValue currentHealth;
    public SignalS SignalPHp;
    public GameObject dash;
    public float dashduration;
    public float dashcd;
    private float cdascd=0;

    // Start is called before the first frame update
    void Start()
    {
        DOTween.Clear(true);
        dashduration = 0.5f;
        currentState = PlayerState.idle;
        currentHealth.RuntimeV = currentHealth.initialValue;
        animator = GetComponent<Animator>();
        myRigidbody = GetComponent<Rigidbody2D>();
        animator.SetFloat("moveX", 0);
        animator.SetFloat("moveY", -1);
        change = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        change = Vector3.zero;
        change.x = Input.GetAxisRaw("Horizontal");
        change.y = Input.GetAxisRaw("Vertical");
        if (Input.GetButtonDown("attack") && currentState != PlayerState.attack && currentState != PlayerState.stagger && currentState!=PlayerState.dash)
        {
            StartCoroutine(AttackCo());
        }
        else if (currentState == PlayerState.walk || currentState == PlayerState.idle || currentState == PlayerState.dash)
        {
            UpAnimnMove();
        }
        if(cdascd!=0)
        {
            cdascd -= 1;
        }
        Dash();
    }
    public void Gameover()
    {
        GameOverScreen.Setup();
    }
    private IEnumerator AttackCo()
    {
        animator.SetBool("attacking", true);
        currentState = PlayerState.attack;
        yield return new WaitForSeconds(.2f);
        MakeArrow();
        animator.SetBool("attacking", false);
        yield return new WaitForSeconds(.4f);
        currentState = PlayerState.walk;
    }

    private void MakeArrow()
    {
        Vector2 temp = new Vector2(animator.GetFloat("moveX"), animator.GetFloat("moveY"));
        Arrow arrow = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Arrow>();
        arrow.Setup(temp, ChooseArrowDirection());
    }

    Vector3 ChooseArrowDirection()
    {
        float temp = Mathf.Atan2(animator.GetFloat("moveY"), animator.GetFloat("moveX")) * Mathf.Rad2Deg;
        return new Vector3(0, 0, temp);
    }
    void UpAnimnMove()
    {
        if (change != Vector3.zero)
        {
            MoveCharacter();
            animator.SetFloat("moveX", change.x);
            animator.SetFloat("moveY", change.y);
            animator.SetBool("moving", true);
        }
        else
        {
            animator.SetBool("moving", false);
        }
    }
    void MoveCharacter()
    {
        change.Normalize();
        myRigidbody.MovePosition(
            transform.position + change * speed * Time.deltaTime);
    }
    public void Knock(float time, float damage)
    {
        currentHealth.RuntimeV -= damage;
        if (currentHealth.RuntimeV > 0)
        {
            SignalPHp.Raise();
            StartCoroutine(KbCo(time));
        }
        else
        {
            gameObject.SetActive(false);
            SignalPHp.Raise();
            SignalPHp.Raise();
            SignalPHp.Raise();
            Gameover();
        }

    }
    private IEnumerator KbCo(float time)
    {
        if (myRigidbody != null)
        {
            yield return new WaitForSeconds(time);
            myRigidbody.velocity = Vector2.zero;
            currentState = PlayerState.idle;
            myRigidbody.velocity = Vector2.zero;
        }
    }

    private void Dash()
    {
        if (cdascd == 0 && currentState!=PlayerState.attack)
        {
        if (Input.GetKeyDown(KeyCode.LeftShift) && change != Vector3.zero)
            {
                currentState = PlayerState.dash;
                float dashDistance = 4f;
                Vector3 dashv = myRigidbody.transform.position + change.normalized * dashDistance;
                myRigidbody.DOMove(dashv, dashduration);
                GameObject effect = Instantiate(dash, transform.position, Quaternion.identity);
                Destroy(effect, .8f);
                StartCoroutine(DashCo());
                cdascd = dashcd;
            }
        }
    }

    private IEnumerator DashCo()
    {
        yield return new WaitForSeconds(.4f);
        currentState = PlayerState.walk;
    }
}
