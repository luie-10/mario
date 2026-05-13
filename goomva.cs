using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class goomva : MonoBehaviour
{
    public bool Right;
    public SpriteRenderer spriteRenderer;
    public float EnemySpeed;
    Animator anim;
    public GameObject goomba;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.CompareTag("Wall"))
        {
            spriteRenderer.flipX = true;
            if (Right == false)
            {
                Right = true;
            }
            else
            {
                Right = false;
            }
        }
        if (collision.collider.gameObject.CompareTag("Player_Kill_enemy"))
        {
            anim.SetBool("Death", true);
            StopCoroutine("Death");
        }
    }
    void Update()
    {
        if (!Right)
        {
            this.transform.position = new Vector3(this.transform.position.x + EnemySpeed, transform.position.y, this.transform.position.z);
        }
        else if (Right)
        {
            this.transform.position = new Vector3(this.transform.position.x - EnemySpeed, transform.position.y, this.transform.position.z);
        }
    }
    public IEnumerator Death()
    {
        Destroy(goomba);
        yield return new WaitForSeconds(0.2f);
        
    }
}
