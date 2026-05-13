using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    public float jumpPower;
    public float moveSpeed; // 이동 속도
    public bool isJumping;

    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    Animator anim;

    public AudioSource jumpSound;

    void Awake()
    {
        
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        rigid.freezeRotation = true;
    }

    void Update()
    {
        // 1. 점프 로직
        if (Input.GetButtonDown("Jump") && !isJumping)
        {
            rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            isJumping = true;
            jumpSound.Play();
           
            anim.SetBool("IsJumping", true);
        }

      
      
        float h = Input.GetAxisRaw("Horizontal");
       
        rigid.velocity = new Vector2(h * moveSpeed, rigid.velocity.y);
        

            // 3. 애니메이션 및 방향 전환
            if (h != 0)
            {
                anim.SetBool("Walk", true);
                // 이동 방향에 따라 캐릭터 좌우 반전
                spriteRenderer.flipX = h < 0;
            }
            else if (h == 0)
            {
                anim.SetBool("Walk", false);
            }
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            isJumping = false;
           
            anim.SetBool("IsJumping", false);
        }
    }
}