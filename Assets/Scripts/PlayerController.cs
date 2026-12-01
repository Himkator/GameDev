using UnityEngine;
using UnityEngine.InputSystem;  

public class PlayerController : MonoBehaviour
{
    public PlayerStats playerStats;
    private float speed;
    private float jumpForce;

    Rigidbody2D rb; Animator animator; SpriteRenderer sr;
    Vector2 move;

    bool onGround=false;
    private bool hasJumped = false;

    void Awake()
    {
        speed = playerStats.speed;
        jumpForce = playerStats.jumpForce;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void OnMove(InputValue value) { move = value.Get<Vector2>(); }

    public void OnJump()
    {
        if (onGround) rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        onGround = false;
        hasJumped = true;
        animator.SetBool("IsJump", true);
        MusicManager.Instance.PlayJump();
    }

    public void OnFire() { 
        if (GetComponent<Shooter>() != null)
            GetComponent<Shooter>().Shoot(); 
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(move.x * speed, rb.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(move.x));
        if (move.x != 0) sr.flipX = move.x < 0;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground")){
            animator.SetBool("IsJump", false);
            onGround = true;
            if (hasJumped) {
                JuiceManager.Land(other.GetContact(0).point);
                MusicManager.Instance.PlayLand();
                hasJumped = false;
            }   
        }
    }
}
