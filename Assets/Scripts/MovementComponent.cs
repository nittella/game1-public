using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementComponent : MonoBehaviour
{
    public bool stopMovement=false;
    public float moveSpeed;
    public Rigidbody2D theRB;
    public float jumpForce;
    public float runSpeed;
    public bool isRunning = false;
    private float activeSpeed;

    private bool isGrounded;
    public Transform groundCheckPoint;
    public float groundCheckRadius;
    public LayerMask whatIsGround;
    private bool canDoubleJump;
    private bool isDoubleJumping;

    public Animator anim;

    public float knockbackDuration;
    private float knockbackCounter;
    public float knockbackSpeed;

    private bool startJumping = false;
    private Transform target;



    // Start is called before the first frame update
    void Start()
    {
        HealthCompomemt healthComponent = theRB.gameObject.GetComponent<HealthCompomemt>();
        if (healthComponent is not null)
        {
            healthComponent.onDamaged.AddListener (delegate {
                KnockBack();
            });
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (stopMovement)
        {    
            anim.SetFloat("xSpeed", 0);
            activeSpeed = 0;
            LookAtTarget();
            return;
        }
        
        if (knockbackCounter <= 0)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, whatIsGround);

            activeSpeed = moveSpeed;
            if (isRunning)
            {
                activeSpeed = runSpeed;
            }
            
            // if target is reached, then don't move
            if (Math.Abs(target.transform.position.x - transform.position.x) < 0.01f)
            {
                stopMovement = true;
                activeSpeed = 0;
                return;
            }
            int movementDirection = Math.Sign(target.transform.position.x - transform.position.x);
            theRB.velocity = new Vector2(movementDirection * activeSpeed, theRB.velocity.y);
            // Vector2.MoveTowards((Vector2)transform.position, (Vector2)target.position, activeSpeed * Time.deltaTime);

            if (startJumping)
            {
                startJumping = false;
                if (isGrounded == true)
                {
                    Jump();
                    canDoubleJump = true;
                    isDoubleJumping = false;
                } else
                {
                    if (canDoubleJump == true)
                    {
                        Jump();
                        canDoubleJump = false;
                        isDoubleJumping = true;
                        anim.SetTrigger("doDoubleJump");

                    }
                }
                
            }

            if (theRB.velocity.y < 0)
            {
                isDoubleJumping = false;
            }
            
            if (theRB.velocity.x > 0.1f | movementDirection > 0)
            {
                transform.localScale = Vector3.one;
            }
            if (theRB.velocity.x <  -0.1f | movementDirection < 0)
            {
                transform.localScale = new Vector3(-1f, 1f, 1f);
            }


            // handle animation
            anim.SetFloat("xSpeed", Mathf.Abs(theRB.velocity.x));
            anim.SetFloat("ySpeed", theRB.velocity.y);
            anim.SetBool("isGrounded", isGrounded);
            // anim.SetBool("isDoubleJumping", isDoubleJumping);
        } else 
        {
            knockbackCounter -= Time.deltaTime;
            theRB.velocity = new Vector2(-1 * knockbackSpeed * transform.localScale.x, theRB.velocity.y);
        }

    }

    public void Jump()
    {
        startJumping = true;
    }

    void HandleJump()
    {
        theRB.velocity = new Vector2(theRB.velocity.x, jumpForce);
    }

    public void KnockBack()
    {
        theRB.velocity = new Vector2(0f, jumpForce * 0.5f);
        knockbackCounter = knockbackDuration;
        anim.SetTrigger("isKnockingBack");
    }

    public void MoveTowards(Transform movementTarget)
    {
        target = movementTarget;
        stopMovement = false;
    }

    private void LookAtTarget()
    {
        if (target != null)
        {
            int movementDirection = Math.Sign(target.transform.position.x - transform.position.x);
            if (movementDirection > 0)
            {
                transform.localScale = Vector3.one;
            }
            if (movementDirection < 0)
            {
                transform.localScale = new Vector3(-1f, 1f, 1f);
            }
        }
    }
}
