using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileZone : Projectile
{

    public float expantionTime = 3f;
    public float startScaleX = 1f;
    public float endScaleX = 2f;

    public float startScaleY = 1f;
    public float endScaleY = 2f;

    protected float currentExpantionTime = 0f;
    private float kX = 1f;
    private float kY = 1f;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        currentExpantionTime = 0f;
        kX = (endScaleX - startScaleX) / expantionTime;
        kY = (endScaleY - startScaleY) / expantionTime;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
       if(isMoving)
       {
        Vector3 deltaScale = new Vector3(kX*Time.deltaTime, kY*Time.deltaTime, 0f);
        gameObject.transform.localScale += deltaScale;
       }
    }
}
