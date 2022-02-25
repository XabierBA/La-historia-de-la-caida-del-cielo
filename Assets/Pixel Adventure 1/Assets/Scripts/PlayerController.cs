using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float runSpeed = 2;
    public float jumpSpeed = 5;
    Rigidbody2D r2d;
    // Start is called before the first frame update
    void Start()
    {
        r2d = GetComponent<Rigidbody2D>(); 
        
    }

    void Update()
    {

        if(Input.GetKey("d"))
        {
            r2d.velocity = new Vector2(runSpeed, r2d.velocity.y );
        }
        else if(Input.GetKey("a"))
        {
            r2d.velocity = new Vector2(-runSpeed, r2d.velocity.y);
        }     
        else 
        {
            r2d.velocity = new Vector2(0,r2d.velocity.y); 
        }
        if(Input.GetKey("space") && CheckGround.isOnGround)
        {
            r2d.velocity = new Vector2(r2d.velocity.x, jumpSpeed);
            CheckGround.isOnGround = false;
        }  
            
    }

}
