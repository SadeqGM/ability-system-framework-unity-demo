
using UnityEngine;

public class AbilityPickupController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private AbilityManager abilityManager;

    [Header("Detection")]
    [SerializeField]
    private float detectionRadius = 2f;

    [SerializeField]
    private LayerMask pickupLayer;

    [SerializeField]
    private Transform detectionOrigin;

    [Header("Interaction")]
    [SerializeField]
    private int replacementSlot;


    private AbilityPickup currentPickup;

    private readonly Collider[] overlapResults =
        new Collider[32];

    private void Update()
    {
        
    }

    public void TryInteract(int slotNum = 0)
    {
        FindNearbyPickup();

        if (currentPickup == null) return;

        TrySwapAbility(slotNum);

    }

    private void FindNearbyPickup()
    {
        currentPickup = null;

        Vector3 position = detectionOrigin != null
            ? detectionOrigin.position
            : transform.position;

        int count = Physics.OverlapSphereNonAlloc(
            position,
            detectionRadius,
            overlapResults,
            pickupLayer
        );

        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider collider = overlapResults[i];

            if (collider == null)
                continue;

            AbilityPickup pickup =
                collider.GetComponentInParent<AbilityPickup>();

            if (pickup == null)
                continue;

            float distance =
                (pickup.transform.position - position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentPickup = pickup;
            }
        }
    }

    private void TrySwapAbility(int slotNum=0)
    {
        if (currentPickup == null)
            return;

        AbilityDefinition incomingDefinition =
            currentPickup.AbilityDefinition;

        if (incomingDefinition == null )
            return;

        Vector3 pickupPosition =
            currentPickup.transform.position;

        Quaternion pickupRotation =
            currentPickup.transform.rotation;

        AbilityDefinition oldDefinition =
            abilityManager.ReplaceAbility(
                slotNum,
                incomingDefinition
            );

        Destroy(currentPickup.gameObject);

        currentPickup = null;

        if (oldDefinition == null)
            return;

        if (oldDefinition.pickupPrefab != null)
        {
            AbilityPickup newPickup = Instantiate(
                oldDefinition.pickupPrefab,
                pickupPosition,
                pickupRotation
            ).GetComponent<AbilityPickup>();

            newPickup.SetAbility(oldDefinition);
        }

        
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 position = detectionOrigin != null
            ? detectionOrigin.position
            : transform.position;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(position, detectionRadius);
    }
}
