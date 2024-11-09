using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Zone : Effect
{

    public ProjectileZone projectileZonePrefab;

    public float expantionTime = 3f;
    public float startScaleX = 1f;
    public float endScaleX = 2f;

    public float startScaleY = 1f;
    public float endScaleY = 1f;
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
                ProjectileZone zone = Instantiate(projectileZonePrefab, atPoint, Quaternion.identity);
                zone.lifeTime = expantionTime;
                zone.expantionTime = expantionTime;
                zone.speed = 0f;
                zone.startScaleX = startScaleX;
                zone.startScaleY = startScaleY;
                zone.endScaleX = endScaleX;
                zone.endScaleY = endScaleY;
                zone.Launch(target, casterTargetingComp.fraction);
            }
        }
    }
}
