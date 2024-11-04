using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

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

    private IEnumerator coroutine;
    // Start is called before the first frame update
    void Start()
    {        
        coroutine = instantiateParticles();
        StartCoroutine(coroutine);
    }

    private IEnumerator instantiateParticles()
    {
        foreach (SpriteRenderer emiterSpriteRenderer in emiter.GetComponentsInChildren<SpriteRenderer>())
        {
            int particlesCnt = 0;
            if ((emiterSpriteRenderer.gameObject.CompareTag("AvailableForVisualEffects")) & (emiterSpriteRenderer.sprite is not null))
            {
                for (float currentWidthPoint=0; currentWidthPoint < emiterSpriteRenderer.bounds.size.x; currentWidthPoint += widthStep)
                {
                    currentWidthPoint += widthStep;
                    for (float heightPoint=0; heightPoint < emiterSpriteRenderer.bounds.size.y; heightPoint += heightStep)
                    {
                        // getting color
                        Profiler.BeginSample("Getting Color");
                        int pixelXPos = (int)Mathf.Floor(currentWidthPoint / emiterSpriteRenderer.bounds.size.x * emiterSpriteRenderer.sprite.texture.width);
                        int pixelYPos = (int)Mathf.Floor(heightPoint / emiterSpriteRenderer.bounds.size.y * emiterSpriteRenderer.sprite.texture.height);
                        Color color = emiterSpriteRenderer.sprite.texture.GetPixel(pixelXPos, pixelYPos);
                        Profiler.EndSample();
                        if (color.a > 0)
                        {
                            // getting position
                            Profiler.BeginSample("Getting Position");
                            Vector3 emitionPosition = emiterSpriteRenderer.gameObject.transform.position;
                            emitionPosition.x = emitionPosition.x - emiterSpriteRenderer.bounds.size.x / 2 + currentWidthPoint;
                            emitionPosition.y = emitionPosition.y - emiterSpriteRenderer.bounds.size.y / 2 + heightPoint;
                            Profiler.EndSample();

                            //generating particle
                            Profiler.BeginSample("Instantiate Particles");
                            VisualEffectEmittedParticle particle = Instantiate(particlePrefab, emitionPosition, Quaternion.identity);
                            Profiler.EndSample();

                            Profiler.BeginSample("SetUp Particles");
                            particle.GetComponent<SpriteRenderer>().color = color;
                            float waitCoef = 1.0f - currentWidthPoint / emiterSpriteRenderer.bounds.size.x;
                            particle.lifeTime = UnityEngine.Random.Range(minLifeTime, maxLifeTime);
                            particle.waitTime = waitCoef * UnityEngine.Random.Range(minLifeTime, maxLifeTime);
                            particle.speed = waitCoef * UnityEngine.Random.Range(minSpeed, maxSpeed);
                            particle.speedUp = UnityEngine.Random.Range(minSpeedUp, maxSpeedUp);
                            particle.transform.rotation = Quaternion.AngleAxis(UnityEngine.Random.Range(minRotation, maxRotation), Vector3.forward);
                            Profiler.EndSample();
                            particlesCnt += 1;
                        }

                    }
                }
            }
            Debug.Log(emiterSpriteRenderer.gameObject.name + " " + particlesCnt.ToString());
        }
        Destroy(gameObject);
        yield return null;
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
