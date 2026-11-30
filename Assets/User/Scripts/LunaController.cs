using UnityEngine;


public class LunaController : MonoBehaviour
{
    public float movespeed = 14;
    private Rigidbody2D rigidbody2d;


    private Animator animator;
    private Vector2 lookdirection = new Vector2(1, 0);

    private float moveScale;
    private Vector2 move;


    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.enterBattle) return; 

        if (!GameManager.Instance.canControlLuna) return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        move = new Vector2(horizontal, vertical);

        animator.SetFloat("MoveValue", 0);

        if (!Mathf.Approximately(move.x, 0) || !Mathf.Approximately(move.y, 0))
        {
            lookdirection.Set(move.x, move.y);
            lookdirection.Normalize();
/*            animator.SetFloat("MoveValue", 1);*/
        }

        animator.SetFloat("LookX",lookdirection.x);
        animator.SetFloat("LookY", lookdirection.y);
        moveScale = move.magnitude;
        if (move.magnitude > 0)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                moveScale = 2;
                movespeed = 3;
            }
            else
            {
                moveScale = 1;
                movespeed = 2;
            }
        }
        animator.SetFloat("MoveValue", moveScale);

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Talk();
        }

    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.enterBattle) return;

        Vector2 position = transform.position;
/*        position.x = position.x + movespeed * horizontal * Time.deltaTime;
        position.y = position.y + movespeed * vertical * Time.deltaTime;*/
        /*        transform.position = position;*/
        position = position +movespeed * move * Time.fixedDeltaTime;

        rigidbody2d.MovePosition(position);
    }

    public void Climb(bool start)
    {
        animator.SetBool("Climb", start);
    }

    public void Jump(bool start)
    {
        animator.SetBool("Jump", start);
        rigidbody2d.simulated = !start;
    }

    public void Talk()
    {
        Collider2D collider = Physics2D.OverlapCircle(rigidbody2d.position, 0.5f, LayerMask.GetMask("NPC"));

        if (collider != null)
        {
            if (collider.name == "Nala")
            {
                GameManager.Instance.canControlLuna = false;
                collider.GetComponent<NPCDialog>().DisPlayDialog();
            }
            if(collider.name == "Dog" && !GameManager.Instance.hasPetTheDog && GameManager.Instance.dialogInfoIndex == 2)
            {
                PetTheDog();
                GameManager.Instance.canControlLuna = false;
                collider.GetComponent<Dog>().BeHappy();
            }
        }
    }

    private void PetTheDog()
    {
        animator.CrossFade("pet dog", 0);
        transform.position = new Vector3(-1.1f, -7.8f, 0);
    }
}
