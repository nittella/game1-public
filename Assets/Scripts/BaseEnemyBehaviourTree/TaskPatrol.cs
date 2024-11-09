using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BehaviorTree;

public class TaskPatrol : Node
{
    private Transform _transform;
    private BaseEnemyBT _tree;
    private Transform[] _waypoints;

    private int _currentWaypointIndex = 0;

    private float _waitTime = 5f; // in seconds
    private float _waitCounter = 0f;
    private bool _waiting = false;

    public TaskPatrol(BaseEnemyBT tree, Transform transform, Transform[] waypoints, float waitTime)
    {
        _transform = transform;
        _tree = tree;
        _waypoints = waypoints;
        _waitTime = waitTime;
    }

    public override NodeState Evaluate()
    {
        if (_waiting)
        {
            _waitCounter += Time.deltaTime;
            if (_waitCounter >= _waitTime)
            {
                _waiting = false;
                _tree.movementComponent.stopMovement = false;
                // _animator.SetBool("Walking", true);
            }
        }
        else
        {
            Transform wp = _waypoints[_currentWaypointIndex];
            
            if (Mathf.Abs(_transform.position.x - wp.position.x) < 0.1f)
            {
                Debug.Log("Reached waypoint");
                _transform.position = wp.position;
                _waitCounter = 0f;
                _waiting = true;
                _tree.movementComponent.stopMovement = true;

                _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;
                Debug.Log("Next waypoint  " + _waypoints[_currentWaypointIndex].ToString());
                // _animator.SetBool("Walking", false);
            }
            else
            {                
                Vector3 moveToPosition = new Vector3(wp.position.x, _transform.position.y, 0.0f);
                wp.transform.position = moveToPosition;
                _tree.movementComponent.MoveTowards(wp);
                // _transform.position = Vector3.MoveTowards(_transform.position, moveToPosition, _tree.movementSpeed * Time.deltaTime);
                // _transform.LookAt(wp.position);
            }
        }


        state = NodeState.SUCCESS;
        return state;
    }

}
