using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoThroughPannel : MonoBehaviour
{
    public GameObject targetObject;
    public float fallYSpeedThreshold = -0.15f;
     
    // Start is called before the first frame update
    void Start()
    {
        Physics2D.IgnoreLayerCollision(6, 10, true);
        gameObject.layer = LayerMask.NameToLayer("Ground");
    }

    // Update is called once per frame
    void Update()
    {

    }


    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger Exit");
            targetObject.layer = LayerMask.NameToLayer("Ground");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Debug.Log("Trigger Enter");
            Rigidbody2D playerRigidbody = other.GetComponent<Rigidbody2D>();
            Debug.Log(playerRigidbody.velocity.y.ToString());

            if (playerRigidbody.velocity.y < fallYSpeedThreshold)
            {
                Debug.Log("Player falls, collision ON");
                targetObject.layer = LayerMask.NameToLayer("Ground");
            } else 
            {
                Debug.Log("Player does not fall, collision OFF");
                targetObject.layer = LayerMask.NameToLayer("NoCollisionGround");
            }
            
        }
    }
}