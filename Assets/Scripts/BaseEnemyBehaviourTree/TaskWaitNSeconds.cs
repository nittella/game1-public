using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;

public class TaskWaitNSeconds : Node
{
    private float _secondsToWait;
    private BaseEnemyBT _tree;

    private float secondsCouter = 0f;

    public TaskWaitNSeconds(BaseEnemyBT tree, float secondsToWait)
    {
        _secondsToWait = secondsToWait;
        _tree = tree;
    }

    public override NodeState Evaluate()
    {
        secondsCouter += Time.deltaTime;
        if (secondsCouter > _secondsToWait)
        {
            secondsCouter = 0f;
            return NodeState.SUCCESS;
        }
        return NodeState.RUNNING;
    }

}
