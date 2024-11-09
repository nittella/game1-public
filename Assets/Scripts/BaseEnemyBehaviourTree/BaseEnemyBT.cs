using System.Collections.Generic;
using BehaviorTree;
using UnityEngine;

public class BaseEnemyBT : BehaviorTree.Tree
{
    [Header("Components")]
    public MovementComponent movementComponent;
    public Animator anim;
    public TargetingComponent targetingComponent;
    public AbilitySystem abilitySystem;

    [Header("Task Patrol")]
    public UnityEngine.Transform[] waypoints;
    public float patrolWaitTime = 2.0f;

    [Header("Check Enemy")]
    public float enemyDetectionRange;
    public Transform enemyDetectionLeftBound;
    public Transform enemyDetectionRightBound;

    [Header("Go to Target")]
    public Transform removeAggroZeroPoint;
    public float removeAggroDistance;


    protected override Node SetupTree()
    {
        foreach (Transform wp in waypoints)
        {
            wp.SetParent(null);
        }
        Node root = new Selector(new List<Node>
        {
            new Sequence(new List<Node>
            {
               new CheckEnemyInAttackRange(this, 3.0f),
               new TaskAttack(this, 1),
            }),
            new Sequence(new List<Node>
            {
               new CheckEnemyInAttackRange(this, 5.0f),
               new TaskAttack(this, 0),
            }),
            new Sequence(new List<Node>
            {
                new CheckEnemyBetweenWaypoints(this, enemyDetectionLeftBound, enemyDetectionRightBound),
                new TaskGoToTarget(this,  transform, removeAggroZeroPoint.position, removeAggroDistance, 5.0f),
            }),
            new TaskPatrol(this, transform, waypoints, patrolWaitTime),
        });

        return root;
    }
}
