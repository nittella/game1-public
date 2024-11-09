using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Effect : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public abstract void Apply(GameObject caster, Vector3 atPoint);
    public void Apply(GameObject caster)
    {
        Apply(caster, caster.transform.position);
    }

    public static GameObject GetTarget(GameObject caster)
    {
        TargetingComponent casterTargetingComp = caster.GetComponent<TargetingComponent>();
        if (casterTargetingComp)
        {
            TargetingComponent targetTargetingComp = casterTargetingComp.GetTarget();
            if (targetTargetingComp)
            {
                return targetTargetingComp.gameObject;
            }
        }
        return null;
    }

    public static HealthCompomemt GetTargetHealthComponentByCaster(GameObject caster)
    {
        GameObject target = GetTarget(caster);
        if (target)
        {
            return target.GetComponent<HealthCompomemt>();
        }
        return null;
    }

}
