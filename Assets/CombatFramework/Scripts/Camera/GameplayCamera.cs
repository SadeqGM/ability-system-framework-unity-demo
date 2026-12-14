using UnityEngine;

public class GameplayCamera : MonoBehaviour
{
    public Transform targetTransform;
    public Vector3 targetOffset = Vector3.zero;

    public Vector2 cameraAngles = Vector2.zero;
    public float currentDistance = 0;

    public float MinDistance = 20;
    public float MaxDistance = 40;

    public Vector2 snapedAngle = Vector2.zero;

    public Vector3 HorizontalForward = Vector3.forward;
    public Vector3 HorizontalRight = Vector3.right;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        if (PlayerCharacter.Instance != null ) 
        {
            targetTransform = PlayerCharacter.Instance.transform;
        }

        ResetCamera();
    }

    // Update is called once per frame
    void Update()
    {
        if (targetTransform ==null) return;

        UpdateCamera();
        UpdateForwardVector();
    }

    private void UpdateCamera()
    {
        UpdateOrbit();

        currentDistance = Mathf.Clamp(
            currentDistance,
            MinDistance,
            MaxDistance
        );

        Vector3 targetPosition = targetTransform.position;

        Quaternion rotation = Quaternion.Euler(
            cameraAngles.x,
            cameraAngles.y,
            0f
        );

        //rotation = target.AimRotation * rotation;

        Vector3 desiredPosition =
            targetPosition +
            rotation * Vector3.back *
            currentDistance;


        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            20 * Time.deltaTime
        );

        Quaternion desiredRotation =
            Quaternion.LookRotation(
                targetPosition - transform.position,
                Vector3.up
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            20 *
            Time.deltaTime
        );
    }

    private void UpdateOrbit()
    {
        //if (!currentMode.allowOrbit)
        //    return;

        //yaw += currentMode.orbitSpeed * orbitInput.x;
        //pitch -= currentMode.orbitSpeed * orbitInput.y;

        //pitch = Mathf.Clamp(
        //    pitch,
        //    currentMode.minPitch,
        //    currentMode.maxPitch
        //);


    }

    public void UpdateForwardVector()
    {
        HorizontalForward = transform.forward;
        HorizontalForward.y = 0;
        HorizontalForward.Normalize();
        HorizontalRight = Quaternion.Euler(0, 90, 0) * HorizontalForward;
    }

    public void SetSnapAngle()
    {
        snapedAngle = cameraAngles;
    }

    public void SetDeltaAngle(Vector2 deltaAngle)
    {
        cameraAngles = snapedAngle + deltaAngle;
        cameraAngles.x = Mathf.Clamp(cameraAngles.x, 20, 70);
    }
    public void AddAngle(Vector2 localAngle)
    {
       cameraAngles += localAngle;
        cameraAngles.x = Mathf.Clamp(cameraAngles.x,20, 70);
    }

    public void ResetCamera()
    {
        currentDistance = MinDistance;
        cameraAngles = new Vector2(55, 45);

        currentDistance = Mathf.Clamp(
             currentDistance,
             MinDistance,
             MaxDistance
         );

        Vector3 targetPosition = targetTransform.position;

        Quaternion rotation = Quaternion.Euler(
            cameraAngles.x,
            cameraAngles.y,
            0f
        );

        //rotation = target.AimRotation * rotation;

        Vector3 desiredPosition =
            targetPosition +
            rotation * Vector3.back *
            currentDistance;


        transform.position = transform.position;

        Quaternion desiredRotation =
            Quaternion.LookRotation(
                targetPosition - transform.position,
                Vector3.up
            );

        transform.rotation = transform.rotation;
    }

    public void AddDistance(float amount)
    {
        currentDistance += amount;
        currentDistance = Mathf.Clamp(currentDistance,MinDistance, MaxDistance);
    }
}
