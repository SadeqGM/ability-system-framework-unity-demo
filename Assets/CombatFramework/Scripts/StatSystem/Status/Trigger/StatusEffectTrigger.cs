using UnityEngine;

public class StatusEffectTrigger : MonoBehaviour
{
    public StatusEffectDef[] statusEffectDefs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StatusController status))
        {
            foreach (var eff in statusEffectDefs)
            {
                status.AddStatus(eff);
            }
            
        }
    }
}
