using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AuthorTextTrigger : MonoBehaviour
{
    [Header("Ink JSON")]
    [SerializeField] private TextAsset inkJSON;

    private bool isActive = true;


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
            isActive = false;
            AuthorTextManager.GetInstance().EnterPlayMode(inkJSON);
        }
    }
}
