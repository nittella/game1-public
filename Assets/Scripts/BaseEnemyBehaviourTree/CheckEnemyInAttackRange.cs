using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;

public class CheckEnemyInAttackRange : Node
{
    private BaseEnemyBT _tree;
    private float _attackRange;

    public CheckEnemyInAttackRange(BaseEnemyBT tree, float attackRange)
    {
        _tree = tree;
        _attackRange = attackRange;
    }

    public override NodeState Evaluate()
    {
        _tree.targetingComponent.FindClosestTargetInRange(_attackRange, Fraction.PLAYER);
        TargetingComponent target = _tree.targetingComponent.GetTarget();
        if (target == null)
        {
            return NodeState.FAILURE;
        }
        _tree.movementComponent.MoveTowards(target.gameObject.transform);
        _tree.movementComponent.stopMovement = true;
        return NodeState.SUCCESS;
    }

}