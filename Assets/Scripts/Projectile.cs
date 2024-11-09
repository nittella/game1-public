using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UIElements;

public class Projectile : MonoBehaviour
{
    [SerializeField]private GameObject spriteObject;

    public int damage = 1;
    public float lifeTime = 1;
    public float speed = 1;

    public float positionMultiplier = 1;
    public UnityEngine.Vector3 targetPosition;
    protected bool isMoving = false;
    private float currentLifeTime = 0;
    public Fraction fraction;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if(isMoving)
        {
            var step =  speed * Time.deltaTime;
            transform.position = UnityEngine.Vector3.MoveTowards(transform.position, targetPosition, step);
            currentLifeTime += Time.deltaTime;
            if (currentLifeTime > lifeTime)
            {
                DestroyWithoutDamage();
            }
        }
    }

    public void Launch(GameObject target, Fraction projectileFraction)
    {
        fraction = projectileFraction;
        Debug.Log(target.transform.position.ToString());
        targetPosition = transform.position + positionMultiplier * (target.transform.position - transform.position);
        isMoving = true;
    }

    public void LaunchToPosition(UnityEngine.Vector3 position, Fraction projectileFraction)
    {
        fraction = projectileFraction;
        Debug.Log(position.ToString());
        targetPosition = transform.position + positionMultiplier * (position - transform.position);
        isMoving = true;
    }

    public void DestroyWithoutDamage()
    {
        isMoving = false;
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D  col)
    {
        TargetingComponent targetingComp = col.gameObject.GetComponent<TargetingComponent>();
        HealthCompomemt healthComp = col.gameObject.GetComponent<HealthCompomemt>();
        if (targetingComp)
        {
            if (healthComp)
            {
                if (targetingComp.targetable & (fraction != targetingComp.fraction))
                {
                    healthComp.TakeDamage(damage);
                    StartCoroutine(DestroyWithDamage());
                }
            }
        }
    }

    private IEnumerator DestroyWithDamage()
    {
        isMoving = false;
        for (int i = 0; i < 2; i++)
        {
            spriteObject.SetActive(false);
            yield return new WaitForSeconds(0.2f);
            spriteObject.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            
        }
        Destroy(gameObject);

    }

}
