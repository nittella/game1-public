using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageTrigger : MonoBehaviour
{
    private bool isActive = true;

    public String title;
    public String text;
    public Sprite sprite;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collider) 
    {
        if (collider.gameObject.tag == "Player" && isActive)
        {
            MessagesManager.GetInstance().ShowMessage(title, text, sprite);
        }
    }
}
