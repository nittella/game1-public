using System.Collections.Generic;
using BehaviorTree;
using UnityEngine;

public class BaseEnemyBT : BehaviorTree.Tree
{
    public UnityEngine.Transform[] waypoints;

    public MovementComponent movementComponent;
    public float movementSpeed = 2.0f;
    public Animator anim;
    public TargetingComponent targetingComponent;
    public Ability attack1;
    public Ability attack2;

    protected override Node SetupTree()
    {
        foreach (Transform wp in waypoints)
        {
            wp.SetParent(null);
        }
        Node root = new Selector(new List<Node>
        {
            //new Sequence(new List<Node>
            //{
            //    new CheckEnemyInAttackRange(transform),
            //    new TaskAttack(transform),
            //}),
            // new Sequence(new List<Node>
            // {
            //     new CheckEnemyInFOVRange(transform),
            //     new TaskGoToTarget(transform),
            // }),
            new TaskPatrol(this, transform, waypoints),
        });

        return root;
    }
}
