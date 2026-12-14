using UnityEngine;

public class TargetableObject : MonoBehaviour
{
    public string displayTitle = "object 1";
    public bool IsAbilityTarget = true;
    public bool IsInteractionTarget = false;
    public bool IsPhysicsTarget = false;
    public Transform TargetPoint;

    private void Reset()
    {
        if (TargetPoint == null)
            TargetPoint = transform;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
