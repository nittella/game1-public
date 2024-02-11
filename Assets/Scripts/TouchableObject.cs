using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchableObject : MonoBehaviour
{
    public Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            
            Vector3 direction = other.transform.position - transform.position;
            int directionSign = (direction.x < 0f) ? -1 : 1;
            anim.SetTrigger("isTouched");
            anim.SetInteger("xTouchDirection", directionSign);        
            }
    }
}
