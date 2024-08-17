using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetingComponent : MonoBehaviour
{

    [SerializeField] private bool targetable = true;
    [SerializeField] private bool targeter = true;
    private TargetingComponent target;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetTarget(TargetingComponent targetToSet)
    {
        if (targeter & targetToSet.targetable)
        {
            target = targetToSet;
        }
    }

    public void RemoveTarget()
    {
        target = null;
    }

    public TargetingComponent GetTarget()
    {
        return target;
    }


}
