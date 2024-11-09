using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;
using UnityEngine.Rendering;

public class TaskAttack : Node
{

    private BaseEnemyBT _tree;
    private int _attackID;

    public TaskAttack(BaseEnemyBT tree, int attackID)
    {
        _tree = tree;
        _attackID = attackID;
    }

    public override NodeState Evaluate()
    {
        TargetingComponent target = _tree.targetingComponent.GetTarget();
        if (target == null)
        {
            return NodeState.FAILURE;
        }
        if (_tree.abilitySystem.CanApplyAbilityAtDistance(_attackID, 0))
        {
            switch (_tree.abilitySystem.GetAbilityActivationStatus(_attackID))
            {
                case AbilityActivationStatus.READY:
                    _tree.abilitySystem.ApplyAbility(_attackID);
                    return NodeState.RUNNING;
                case AbilityActivationStatus.CASTING:
                    return NodeState.RUNNING;
                case AbilityActivationStatus.COOLDOWN:
                    return NodeState.SUCCESS;
                default:
                    return NodeState.FAILURE;
            }
        }
        return NodeState.FAILURE;
    }

}
