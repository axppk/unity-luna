using UnityEngine;

public class Mtest : MonoBehaviour
{
    //轴向
    public bool vertical;
    public bool horizontal;
    //方向
    private int direction = 1;
    //速度
    public float speed = 5;
    //时间间隔
    public float changeTime = 5;
    private float timer;

    private Rigidbody2D rigidBody2d;
    private Animator animator;

    void Start()
    {
        rigidBody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        timer = changeTime;
    }

    private void Update()
    {
        if (GameManager.Instance.enterBattle) return;

        timer -= Time.deltaTime;

        if (timer < 0)
        {
            direction = -direction;
            timer = changeTime;
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.enterBattle) return;

        Vector3 endPos = transform.position;
        Vector3 pos = rigidBody2d.position;
        if (vertical)
        {
            animator.SetFloat("LookX", 0);
            animator.SetFloat("LookY", direction);
            Vector3 newPos = pos;
            newPos.y =  pos.y + speed * direction * Time.fixedDeltaTime;
            endPos =  MonMove(pos, newPos);
        }
        else
        {
            animator.SetFloat("LookX", direction);
            animator.SetFloat("LookY", 0);
            Vector3 newPos = pos;
            newPos.x = pos.x + speed * direction * Time.fixedDeltaTime;
            endPos = MonMove(pos, newPos);
        }

        rigidBody2d.MovePosition(endPos);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Luna"))
        {
            GameManager.Instance.EnterOrExitBattle();
            GameManager.Instance.SetMonster(gameObject);
        }
    }

    public Vector3 MonMove(Vector3 oldPos,Vector3 newPos)
    {
        Vector3 endPos = Vector3.Lerp(oldPos, newPos, Time.fixedTime * speed);
        return endPos;
    }
}
