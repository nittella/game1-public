using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_AddShield : Effect
{
    public int shieldToAdd = 1;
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
        Debug.Log("Effect_AddShield:Apply");
        HealthCompomemt targetHealthComponent = caster.GetComponent<HealthCompomemt>();
        if (targetHealthComponent)
        {
            targetHealthComponent.AddShield(shieldToAdd);
        }
    }
}
