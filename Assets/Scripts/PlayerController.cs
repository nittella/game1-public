using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool stopMovement=false;
    public float moveSpeed;
    public Rigidbody2D theRB;
    public float jumpForce;
    public float runSpeed;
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



    // Start is called before the first frame update
    void Start()
    {
        HealthCompomemt playerHealthComponent = theRB.gameObject.GetComponent<HealthCompomemt>();
        if (playerHealthComponent is not null)
        {
            playerHealthComponent.onDamaged.AddListener (delegate {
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
            return;
        }
        
        if (knockbackCounter <= 0)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, whatIsGround);

            activeSpeed = moveSpeed;
            if (Input.GetKey(KeyCode.LeftShift))
            {
                activeSpeed = runSpeed;
            }

            theRB.velocity = new Vector2(Input.GetAxisRaw("Horizontal") * activeSpeed, theRB.velocity.y);

            if (Input.GetButtonDown("Jump"))
            {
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

            if (theRB.velocity.x > 0)
            {
                transform.localScale = Vector3.one;
            }
            if (theRB.velocity.x < 0)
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

    void Jump()
    {
        theRB.velocity = new Vector2(theRB.velocity.x, jumpForce);
    }

    public void KnockBack()
    {
        theRB.velocity = new Vector2(0f, jumpForce * 0.5f);
        knockbackCounter = knockbackDuration;
        anim.SetTrigger("isKnockingBack");
    }
}

