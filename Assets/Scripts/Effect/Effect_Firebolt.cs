using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Firebolt : Effect
{

    public Projectile projectilePrefab;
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
                Projectile projectile = Instantiate(projectilePrefab, atPoint, Quaternion.identity);
                projectile.Launch(target, casterTargetingComp.fraction);
            }
        }

    }

}
