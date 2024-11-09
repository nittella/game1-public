using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;

public class TaskGoToTarget : Node
{
    private Transform _transform;
    private BaseEnemyBT _tree;
    private float _removeAggroDistance;
    private Vector3 _startPosition;
    private float _distanceToTargetLimit = 1f;

    public TaskGoToTarget(BaseEnemyBT tree, Transform transform, Vector3 startPosition, float removeAggroDistance, float distanceToTargetLimit)
    {
        _transform = transform;
        _tree = tree;
        _removeAggroDistance = removeAggroDistance;
        _startPosition = startPosition;
        _removeAggroDistance = removeAggroDistance;
        _distanceToTargetLimit = distanceToTargetLimit;
    }

    public override NodeState Evaluate()
    {
        Transform targetTransform = _tree.targetingComponent.GetTarget().gameObject.transform;
        if (Vector3.Distance(_startPosition, targetTransform.position) > _removeAggroDistance)
        {
             _tree.targetingComponent.RemoveTarget();
            return NodeState.FAILURE;
        }
        if (Vector3.Distance(_transform.position, targetTransform.position) > _distanceToTargetLimit)
        {
            _tree.movementComponent.MoveTowards(targetTransform);
            return NodeState.RUNNING;
        }
        _tree.movementComponent.MoveTowards(targetTransform);
        _tree.movementComponent.stopMovement = true;
        return NodeState.SUCCESS;
    }

}
