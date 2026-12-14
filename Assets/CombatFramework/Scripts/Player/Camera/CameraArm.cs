using UnityEngine;

public class CameraArm : MonoBehaviour
{
    public Transform m_BaseEnd;
    public LayerMask m_Mask;
    public float m_MaxDistance = 15;

    public Transform m_TargetTransform;
    public Vector3 m_TargetOffset = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_TargetOffset = transform.localPosition;
        Quaternion rotation = transform.localRotation;
        m_TargetTransform = transform.parent;
        transform.SetParent(null, true);
        transform.rotation = rotation;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, m_TargetTransform.position, 4 * Time.deltaTime);


        //Vector3 pos = new Vector3(0, 0, -m_MaxDistance);
        //if (Physics.SphereCast(new Ray(transform.position,-transform.forward),.5f,out RaycastHit hit,m_MaxDistance,m_Mask))
        //{
        //    pos = new Vector3(0, 0, -hit.distance);
        //}

        //m_BaseEnd.localPosition = pos;

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        if (m_BaseEnd != null) 
        {

            Gizmos.DrawLine(transform.position, m_BaseEnd.position);
        }
        else
        {
            Gizmos.DrawLine(transform.position, transform.position + (-transform.forward *m_MaxDistance));
        }
    }
}
