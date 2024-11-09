using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Spray : Effect
{

    public Projectile projectilePrefab;

    public float minDistance = 1;
    public float maxDistance = 3;
    public int particleDamage = 1;
    public int particlesLifetime = 1;
    public int numberOfParticles = 10;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Apply(GameObject caster, Vector3 atPoint)
    {
        GameObject target = GetTarget(caster);
        TargetingComponent casterTargetingComp = caster.GetComponent<TargetingComponent>();
        if (target)
        {
            if (casterTargetingComp)
            {
                for (int i = 0; i < numberOfParticles; i++)
                {
                    float distance = UnityEngine.Random.Range(minDistance, maxDistance);
                    float speed = distance / particlesLifetime;
                    Vector3 randTargetPosition = new Vector3(UnityEngine.Random.Range(0, 1f), UnityEngine.Random.Range(-1f, 1f), 0f) + target.transform.position;
                    Projectile projectile = Instantiate(projectilePrefab, atPoint, Quaternion.identity);
                    projectile.speed = speed;
                    projectile.lifeTime = particlesLifetime;
                    projectile.damage = particleDamage;
                    projectile.LaunchToPosition(randTargetPosition, casterTargetingComp.fraction);

                }
            }
        }
    }
}
