using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoThroughPannel : MonoBehaviour
{
    public GameObject targetObject;
     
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
            Debug.Log("Trigger Enter");
            Rigidbody2D playerRigidbody = other.GetComponent<Rigidbody2D>();
            if (playerRigidbody.velocity.y < -0.1)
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