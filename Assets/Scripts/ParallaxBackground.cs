using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] 
public struct ParalaxLayer
{
    public String name;
    public Transform layerObject;

    [Range(-1f, 1f)]
    public float speed;

    public bool moveToCameraWithFirstUpdate;
}


public class ParallaxBackground : MonoBehaviour
{
    public static ParallaxBackground instance; 
    public Camera theCamera;
    public Transform sky;
    public Transform treeline;
    [Range(-1f, 1f)]
    public float parallaxSpeed;

    public List<ParalaxLayer> layers;
    Vector3 oldCameraPosition;

    bool firstUpdate = true;

    void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        // theCamera = Camera.main;
        oldCameraPosition = theCamera.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void MoveBackground()
    {
        if (firstUpdate)
        {
            for (int i=0; i<layers.Count; i++)
            {
                if (layers[i].moveToCameraWithFirstUpdate)
                {
                    layers[i].layerObject.position = new Vector3(theCamera.transform.position.x, theCamera.transform.position.y, transform.position.z);
                }
            }
            oldCameraPosition = theCamera.transform.position;
            firstUpdate = false;
        }
        else {
            Vector3 cameraMoveDelta = theCamera.transform.position - oldCameraPosition;
            if (sky)
            {
                sky.position = new Vector3(theCamera.transform.position.x, theCamera.transform.position.y, transform.position.z);
            }
            if (treeline)
            {
                treeline.position += cameraMoveDelta * parallaxSpeed;
            }

            for (int i=0; i<layers.Count; i++)
            {
                layers[i].layerObject.position += cameraMoveDelta * layers[i].speed;
            }

            oldCameraPosition = theCamera.transform.position;
        }

        // treeline.position = new Vector3(theCamera.transform.position.x * parallaxSpeed, theCamera.transform.position.y, transform.position.z);
    }
}
