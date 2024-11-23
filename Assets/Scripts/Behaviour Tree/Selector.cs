using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace BehaviorTree
{
    public class Selector : Node
    {
        public Selector() : base() { }
        public Selector(List<Node> children) : base(children) { }

        public override NodeState Evaluate()
        {
            bool anySuccess = false;
            foreach (Node node in children)
            {
                switch (node.Evaluate())
                {
                    case NodeState.FAILURE:
                        // UnityEngine.Debug.Log(node.ToString() + " FAILURE");
                        continue;
                    case NodeState.SUCCESS:
                        state = NodeState.SUCCESS;
                        // UnityEngine.Debug.Log(node.ToString() + " SUCCESS");
                        return state;
                    case NodeState.RUNNING:
                        // UnityEngine.Debug.Log(node.ToString() + " RUNNING");
                        state = NodeState.RUNNING;
                        return state;
                    default:
                        continue;
                }
            }
            state = anySuccess ? NodeState.SUCCESS : NodeState.FAILURE;
            return state;
        }

    }

}