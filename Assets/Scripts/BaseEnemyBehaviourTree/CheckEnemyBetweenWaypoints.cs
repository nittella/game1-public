
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;

public class CheckEnemyBetweenWaypoints : Node
{
    private static int _enemyLayerMask = 1 << 6;

    private Transform _transform1;
    private Transform _transform2;
    private BaseEnemyBT _tree;

    public CheckEnemyBetweenWaypoints(BaseEnemyBT tree, Transform transform1, Transform transform2)
    {
        _transform1 = transform1;
        _transform2 = transform2;
        _tree = tree;
    }

    public override NodeState Evaluate()
    {
        _tree.targetingComponent.FindClosestTargetBetween(_transform1, _transform2, Fraction.PLAYER);
        TargetingComponent target = _tree.targetingComponent.GetTarget();
        if (target == null)
        {
            return NodeState.FAILURE;
        }
        return NodeState.SUCCESS;
    //     object t = GetData("target");
    //     if (t == null)
    //     {
    //         Collider[] colliders = Physics.OverlapSphere(
    //             _transform.position, GuardBT.fovRange, _enemyLayerMask);

    //         if (colliders.Length > 0)
    //         {
    //             parent.parent.SetData("target", colliders[0].transform);
    //             _animator.SetBool("Walking", true);
    //             state = NodeState.SUCCESS;
    //             return state;
    //         }

    //         state = NodeState.FAILURE;
    //         return state;    //     }

    //     state = NodeState.SUCCESS;
    //     return state;
    }

}
