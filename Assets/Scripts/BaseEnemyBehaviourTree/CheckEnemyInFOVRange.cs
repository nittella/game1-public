using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;

public class CheckEnemyInFOVRange : Node
{
    private static int _enemyLayerMask = 1 << 6;

    private Transform _transform;
    private Animator _animator;
    private BaseEnemyBT _tree;

    public CheckEnemyInFOVRange(BaseEnemyBT tree, Transform transform)
    {
        _transform = transform;
        _animator = transform.GetComponent<Animator>();
        _tree = tree;
    }

    public override NodeState Evaluate()
    {
        _tree.targetingComponent.FindClosestTargetInRange(_tree.enemyDetectionRange, Fraction.PLAYER);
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
