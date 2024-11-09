using System.Collections;
using System.Collections.Generic;
using UnityEngine;

enum EnemyAIMovementMode
{
    LEFT,
    RIGHT,
    TARGET
}

public class EnemyAI : MonoBehaviour
{
    public MovementComponent movementComponent;
    public Transform movementLeftBound;
    public Transform movementRightBound;

    public TargetingComponent targetingComponent;
    public AbilitySystem abilitySystem;
    private EnemyAIMovementMode mode = EnemyAIMovementMode.LEFT;

    private float distanceThreshold = 0.5f;

    private int messageIndicator = 0;

    // Start is called before the first frame update
    void Start()
    {
        movementLeftBound.SetParent(null);
        movementRightBound.SetParent(null);
        movementComponent.MoveTowards(movementLeftBound);
    }

    // Update is called once per frame
    void Update()
    {
        // try to find target withinn movement range
        targetingComponent.RemoveTarget();
        targetingComponent.FindClosestTargetBetween(movementLeftBound, movementRightBound);
        if (targetingComponent.GetTarget() is not null)
        {
            mode = EnemyAIMovementMode.TARGET;
        }

        // if no target move by default
        if((mode == EnemyAIMovementMode.TARGET) & (targetingComponent.GetTarget() is null))
        {
            mode = EnemyAIMovementMode.LEFT;
            Debug.Log("Moving left");
            messageIndicator = 0;
        }

        // move to the goal
        if (mode == EnemyAIMovementMode.LEFT)
        {
            movementComponent.MoveTowards(movementLeftBound);
            if (Vector2.Distance((Vector2)transform.position, (Vector2)movementLeftBound.position) < distanceThreshold)
            {
                mode = EnemyAIMovementMode.RIGHT;
                Debug.Log("Moving right");
                messageIndicator = 0;   
            }
        }
        else if (mode == EnemyAIMovementMode.RIGHT)
        {
            movementComponent.MoveTowards(movementRightBound);
            if (Vector2.Distance((Vector2)transform.position, (Vector2)movementRightBound.position) < distanceThreshold)
            {
                mode = EnemyAIMovementMode.LEFT;
            }
        }
        else if (mode == EnemyAIMovementMode.TARGET)
        {
            if (targetingComponent.GetTarget() is null)
            {
                return;
            }

            float distanceToTarget = Vector2.Distance(targetingComponent.GetTarget().gameObject.transform.position, transform.position);
            if (abilitySystem.IsCloseEnoghToCastAbility(0, distanceToTarget))
            {
                if (abilitySystem.CanApplyAbilityAtDistance(0, distanceToTarget))
                {
                    Debug.Log("Applying Ability..");
                    messageIndicator = 0;
                    abilitySystem.ApplyAbility(0);
                }
                if (messageIndicator == 0)
                {
                    Debug.Log("Can't apply ability. Waiting...");
                    messageIndicator = 1;
                }

            } else if (distanceToTarget > distanceThreshold)
            {
                movementComponent.MoveTowards(targetingComponent.GetTarget().transform);
                Debug.Log("Moving to target");
                messageIndicator = 0;
            }
        }
    }
}
