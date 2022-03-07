using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public float runSpeed = 2;
    public float jumpSpeed = 5;
    Rigidbody2D r2d;
    public GameObject mainCh;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public bool betterJump = false;

    public float fallMultiplier = 0.5f;

    public float lowJumpMultiplier = 1f;
    // Start is called before the first frame update
    public GameManager gameManager;
    void Start()
    {
        r2d = GetComponent<Rigidbody2D>(); 
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        
    }

    void FixedUpdate()
    {

        if(Input.GetKey("d"))
        {
            spriteRenderer.flipX = false;
            r2d.velocity = new Vector2(runSpeed, r2d.velocity.y );
            animator.SetBool("Run",true);
            
        }
        else if(Input.GetKey("a"))
        {
            spriteRenderer.flipX = true;
            r2d.velocity = new Vector2(-runSpeed, r2d.velocity.y);
            animator.SetBool("Run",true);
        }     
        else 
        {
            r2d.velocity = new Vector2(0,r2d.velocity.y); 
            animator.SetBool("Run",false);
        }
        if(Input.GetKey("space") && CheckGround.isOnGround)
        {
            r2d.velocity = new Vector2(r2d.velocity.x, jumpSpeed);
            CheckGround.isOnGround = false;
            
        }  
        if (CheckGround.isOnGround == false)
        {
            animator.SetBool("Jump",true);
            animator.SetBool("Run",false);
        }
        if (CheckGround.isOnGround == true)
        {
            animator.SetBool("Jump",false);
            animator.SetBool("Run",true);
        }
        

        if(betterJump)
        {
        
            if(r2d.velocity.y<0){
                r2d.velocity += Vector2.up*Physics2D.gravity.y*(fallMultiplier)*Time.deltaTime;

            }

            if(r2d.velocity.y>0 && Input.GetKey("space")){
                r2d.velocity += Vector2.up*Physics2D.gravity.y*(lowJumpMultiplier)*Time.deltaTime;

            }

        }
        if(r2d.position.y < -2){
            Destroy(mainCh);
            gameManager.GameOver();
            
        }
            
    }

}
