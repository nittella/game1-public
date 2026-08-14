using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;

    public bool freezeVertical, freezeHorizontal;
    private Vector3 positionStore;

    public Transform clampMin, clampMax;
    public bool clampPosition;

    public Camera theCamera;
    private float halfWidth, halfHeigh;

    // Start is called before the first frame update
    void Start()
    {
        positionStore = transform.position;
        clampMin.SetParent(null);
        clampMax.SetParent(null);

        halfHeigh = theCamera.orthographicSize;
        halfWidth = theCamera.orthographicSize * theCamera.aspect;
    }

    // Update is called once per frame

    void Update()
    {
        Move();
    }
    void FixedUpdate()
    {
        Move();
    }

    void LateUpdate()
    {
        Move();
    }

    void Move ()
    {
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);

        if (freezeVertical)
        {
            transform.position = new Vector3(transform.position.x, positionStore.y, transform.position.z);
        }

        if (freezeHorizontal)
        {
            transform.position = new Vector3(positionStore.x, transform.position.y, transform.position.z);
        }

        if (clampPosition)
        {
            transform.position = new Vector3(
                Mathf.Clamp(transform.position.x, clampMin.position.x + halfWidth, clampMax.position.x - halfWidth),
                Mathf.Clamp(transform.position.y, clampMin.position.y + halfHeigh, clampMax.position.y - halfHeigh),
                transform.position.z
                );
        }

        if (ParallaxBackground.instance != null)
        {
            ParallaxBackground.instance.MoveBackground();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(clampMin.position, new Vector3(clampMin.position.x, clampMax.position.y, 0f));
        Gizmos.DrawLine(clampMin.position, new Vector3(clampMax.position.x, clampMin.position.y, 0f));
        Gizmos.DrawLine(clampMax.position, new Vector3(clampMin.position.x, clampMax.position.y, 0f));
        Gizmos.DrawLine(clampMax.position, new Vector3(clampMax.position.x, clampMin.position.y, 0f));
    }
}
