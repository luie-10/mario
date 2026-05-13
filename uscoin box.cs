using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class  Uscoinbox : MonoBehaviour
{
    public Sprite Chagebox;

    public GameObject coin;
    public float Num;
    public SpriteRenderer Box;
    public int number = 0;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (number == 0)
        {
            if (collision.collider.gameObject.CompareTag("Player_Coin_Box"))
            {

                Box.sprite = Chagebox;

                for (int i = 0; i < 10; i++)
                {
                   this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(this.transform.position.x, this.transform.position.y + Num, this.transform.position.z), 0.05f);
                  
                   Debug.Log("올라간다.");

                }
                for (int i = 0; i < 10; i++)
                {
                    this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(this.transform.position.x, this.transform.position.y - Num, this.transform.position.z), 0.05f);
                    number += 1;
                }
            }
        }
        
    }
    


} 

    

