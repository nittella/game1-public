using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public static ParallaxBackground instance; 
    private Camera theCamera;
    public Transform sky;
    public Transform treeline;

    [Range(0f, 1f)]
    public float parallaxSpeed; 

    void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        theCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void MoveBackground()
    {
        sky.position = new Vector3(theCamera.transform.position.x, theCamera.transform.position.y, transform.position.z);
        treeline.position = new Vector3(theCamera.transform.position.x * parallaxSpeed, theCamera.transform.position.y, transform.position.z);
    }
}
