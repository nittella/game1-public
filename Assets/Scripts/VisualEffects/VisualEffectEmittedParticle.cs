using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisualEffectEmittedParticle : MonoBehaviour
{

    public float speed = 2.0f;
    public float speedUp = 0.1f;
    public float lifeTime = 2.0f;
    public float waitTime = 1.0f;

    private float currentLifeTime = 0;
    private float currentWaitTime = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (currentLifeTime > lifeTime)
        {
            Destroy(gameObject);
        }
        if (currentWaitTime < waitTime)
        {
            currentWaitTime += Time.deltaTime;
        } else {
            Vector3 targetPosition = transform.position;
            targetPosition.x += speed * lifeTime * 10;
            targetPosition.y += speedUp * lifeTime * 10;

            var step =  speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);
        }
        currentLifeTime += Time.deltaTime;

    }
}
