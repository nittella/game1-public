using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Heal : Effect
{
    public int addHitPoints = 1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Apply(GameObject caster, Vector3 atPoint)
    {
        Debug.Log("Effect_Heal:Apply");
        HealthCompomemt targetHealthComponent = caster.GetComponent<HealthCompomemt>();
        if (targetHealthComponent)
        {
            targetHealthComponent.AddHealth(addHitPoints);
        }
    }
}
