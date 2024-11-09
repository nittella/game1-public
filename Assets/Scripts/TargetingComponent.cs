using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetingComponent : MonoBehaviour
{

    [SerializeField] public bool targetable = true;
    [SerializeField] public bool targeter = true;
    private TargetingComponent target;
    public Fraction fraction = Fraction.ENEMY;
    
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

    void OnMouseUp()
    {
        PlayerInfo.GetInstance().GetPlayer().GetComponent<TargetingComponent>().SetTarget(this);
    }

    public void FindClosestTargetInRange(float range)
    {
        Fraction targetFraction = Fraction.PLAYER;
        if (fraction == Fraction.PLAYER)
        {
            targetFraction = Fraction.ENEMY;
        }
        FindClosestTargetInRange(range, targetFraction);
        
    }
    public void FindClosestTargetInRange(float range, Fraction targetFraction)
    {
        target = null;
        float closestTargetDistance = range;
        foreach (TargetingComponent tgComp in FindObjectsByType<TargetingComponent>(FindObjectsSortMode.None))
        {
            float distanceBetween = Vector2.Distance((Vector2)tgComp.gameObject.transform.position, (Vector2)gameObject.transform.position);
            if ((tgComp.fraction == targetFraction) & (distanceBetween < range) & (distanceBetween < closestTargetDistance))
            {
                target = tgComp;
                closestTargetDistance = distanceBetween;
            }
        }
    }

    public void FindClosestTargetBetween(Transform transform1, Transform transform2, Fraction targetFraction)
    {
        target = null;
        float closestTargetDistance = 10000.0f;
        foreach (TargetingComponent tgComp in FindObjectsByType<TargetingComponent>(FindObjectsSortMode.None))
        {
            float distanceBetween = Vector2.Distance((Vector2)tgComp.gameObject.transform.position, (Vector2)gameObject.transform.position);
            if ((tgComp.fraction == targetFraction) & (distanceBetween < closestTargetDistance) & (tgComp.transform.position.x > transform1.position.x) & (tgComp.transform.position.x < transform2.position.x))
            {
                target = tgComp;
                closestTargetDistance = distanceBetween;
            }
        }
    }

    public void FindClosestTargetBetween(Transform transform1, Transform transform2)
    {
        Fraction targetFraction = Fraction.PLAYER;
        if (fraction == Fraction.PLAYER)
        {
            targetFraction = Fraction.ENEMY;
        }
        FindClosestTargetBetween(transform1, transform2, targetFraction);
        
    }
}
