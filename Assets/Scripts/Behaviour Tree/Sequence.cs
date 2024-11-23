using System.Collections.Generic;

namespace BehaviorTree
{
    public class Sequence : Node
    {
        public Sequence() : base() { }
        public Sequence(List<Node> children) : base(children) { }

        public override NodeState Evaluate()
        {
            foreach (Node node in children)
            {
                switch (node.Evaluate())
                {
                    case NodeState.FAILURE:
                        state = NodeState.FAILURE;
                        // UnityEngine.Debug.Log(node.ToString() + " FAILURE");
                        return state;
                    case NodeState.SUCCESS:
                        // UnityEngine.Debug.Log(node.ToString() + " SUCCESS");
                        continue;
                    case NodeState.RUNNING:
                        // UnityEngine.Debug.Log(node.ToString() + " RUNNING");
                        return NodeState.RUNNING;
                        // anyChildIsRunning = true;
                    default:
                        state = NodeState.SUCCESS;
                        return state;
                }
            }

            // state = anyChildIsRunning ? NodeState.RUNNING : NodeState.SUCCESS;
            return NodeState.SUCCESS;
        }

    }

}