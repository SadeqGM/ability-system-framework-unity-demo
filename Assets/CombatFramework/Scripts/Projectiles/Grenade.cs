using UnityEngine;

public class Grenade : Projectile
{
    [Header("Grenade Settings")]
    [SerializeField] private float gravity = 9.81f;
    [SerializeField] private float arcHeight = 2f;

    private Vector3 velocity;
    private bool launched;

    private void Start()
    {
        if (AbilityContext == null) return;

        Vector3 targetPosition = AbilityContext.TargetPoint;
        Launch(transform.position, targetPosition);
    }

    public void Launch(Vector3 startPosition, Vector3 targetPosition)
    {
        transform.position = startPosition;

        velocity = CalculateLaunchVelocity(
            startPosition,
            targetPosition,
            arcHeight
        );

        launched = true;
    }

    private void Update()
    {
        UpdateMovement();
        GameObject hitObject = CheckHit();
        HandleHit(hitObject);
    }

    public override void UpdateMovement()
    {
        if (!launched)
            return;

        // Apply gravity
        velocity += Vector3.down * gravity * Time.deltaTime;

        // Move
        transform.position += velocity * Time.deltaTime;

        // Rotate grenade in movement direction
        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.forward = velocity.normalized;
        }

        // Simple ground/target detection
        if (transform.position.y <= 0f)
        {
            transform.position = new Vector3(
                transform.position.x,
                0f,
                transform.position.z
            );

            Explode();
        }
    }

    private Vector3 CalculateLaunchVelocity(
        Vector3 start,
        Vector3 target,
        float height
    )
    {
        // Vertical displacement
        float verticalDistance = target.y - start.y;

        // Desired maximum height above the higher point
        float apexHeight = Mathf.Max(start.y, target.y) + height;

        // Time to reach apex
        float upDistance = apexHeight - start.y;

        float timeUp = Mathf.Sqrt(
            2f * upDistance / gravity
        );

        // Time from apex to target
        float downDistance = apexHeight - target.y;

        float timeDown = Mathf.Sqrt(
            2f * downDistance / gravity
        );

        float totalTime = timeUp + timeDown;

        // Horizontal velocity
        Vector3 horizontalDirection = target - start;
        horizontalDirection.y = 0f;

        Vector3 horizontalVelocity =
            horizontalDirection / totalTime;

        // Vertical velocity needed to reach apex
        float verticalVelocity =
            Mathf.Sqrt(2f * gravity * upDistance);

        return horizontalVelocity +
               Vector3.up * verticalVelocity;
    }

    public override void HandleHit(GameObject hitObject)
    {
        base.HandleHit(hitObject);

        if (hitObject == null) return;
        Explode();
    }

    private void Explode()
    {
        launched = false;

        // Your explosion / damage logic here
        // Example:
        // EffectHandler.ApplyEffect(...);

        Destroy(gameObject);
    }
}