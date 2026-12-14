using System.Collections.Generic;
using UnityEngine;

public class StatusEffectSource : MonoBehaviour
{
    [Header("Effects")]
    public List<StatusEffectDef> effects = new List<StatusEffectDef>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ApplyStatusEffect(GameObject targetObject)
    {
        if (targetObject.TryGetComponent(out StatusController status))
        {
            foreach (var effect in effects)
            {
                status.AddStatus(effect);
            }
        }
    }

    public void ApplyDamage(GameObject gameObject)
    {

    }
}
