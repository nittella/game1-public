using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class VisualEffect_WhatHaveYouDone : VisualEffect
{
    public VisualEffectEmittedParticle particlePrefab;
    // public SpriteRenderer[] emiterSpriteRenderers;
    public GameObject emiter;
    public float timeBetweenEmitions = 1.0f;
    public float widthStep = 0.1f;
    public float heightStep = 0.01f;

    [Header("Particles Property")]
    public float minLifeTime = 2.0f;
    public float maxLifeTime = 2.5f;
    public float minSpeed = 2.0f;
    public float maxSpeed = 2.5f;

    public float minSpeedUp = 0.1f;
    public float maxSpeedUp = 0.5f;
    public int minRotation = 0;
    public int maxRotation = 180;
    // Start is called before the first frame update
    void Start()
    {
        foreach (SpriteRenderer emiterSpriteRenderer in emiter.GetComponentsInChildren<SpriteRenderer>())
        {
            if(emiterSpriteRenderer.gameObject.CompareTag("AvailableForVisualEffects"))
            {
                for (float currentWidthPoint=0; currentWidthPoint <= emiterSpriteRenderer.bounds.size.x; currentWidthPoint += widthStep)
                {
                    currentWidthPoint += widthStep;
                    for (float heightPoint=0; heightPoint <= emiterSpriteRenderer.bounds.size.y; heightPoint += heightStep)
                    {
                        // getting color
                        int pixelXPos = (int)Mathf.Floor(currentWidthPoint / emiterSpriteRenderer.bounds.size.x * emiterSpriteRenderer.sprite.texture.width);
                        int pixelYPos = (int)Mathf.Floor(heightPoint / emiterSpriteRenderer.bounds.size.y * emiterSpriteRenderer.sprite.texture.height);
                        Color color = emiterSpriteRenderer.sprite.texture.GetPixel(pixelXPos, pixelYPos);

                        // getting position
                        Vector3 emitionPosition = emiterSpriteRenderer.gameObject.transform.position;
                        emitionPosition.x = emitionPosition.x - emiterSpriteRenderer.bounds.size.x / 2 + currentWidthPoint;
                        emitionPosition.y = emitionPosition.y - emiterSpriteRenderer.bounds.size.y / 2 + heightPoint;
                        //generating particle
                        VisualEffectEmittedParticle particle = Instantiate(particlePrefab, emitionPosition, Quaternion.identity);
                        particle.GetComponent<SpriteRenderer>().color = color;
                        float waitCoef = 1.0f - currentWidthPoint / emiterSpriteRenderer.bounds.size.x;
                        particle.lifeTime = UnityEngine.Random.Range(minLifeTime, maxLifeTime);
                        particle.waitTime = waitCoef * UnityEngine.Random.Range(minLifeTime, maxLifeTime);
                        particle.speed = waitCoef * UnityEngine.Random.Range(minSpeed, maxSpeed);
                        particle.speedUp = UnityEngine.Random.Range(minSpeedUp, maxSpeedUp);
                        particle.transform.rotation = Quaternion.AngleAxis(UnityEngine.Random.Range(minRotation, maxRotation), Vector3.forward);
                    }
                }
            }
        }
        Destroy(gameObject);

    }

    

    // Update is called once per frame
    void Update()
    {

    }

    public override void Setup(GameObject emiterObject)
    {
        emiter = emiterObject;
    }
}
