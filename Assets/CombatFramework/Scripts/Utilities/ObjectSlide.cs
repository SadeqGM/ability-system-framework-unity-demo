using UnityEngine;

public class ObjectSlide : MonoBehaviour
{
    public GameObject m_TargetObject;
    [HideInInspector]
    public bool m_IsMoving = false;
    [HideInInspector]
    public int m_MoveDirection = 1;
    public float m_MoveSpeed = 1;
    [HideInInspector]
    public float m_MoveLerp = 0;
    public Vector3 m_EndOffset = Vector3.zero;
    [HideInInspector]
    public Vector3 m_StartPosition;
    [HideInInspector]
    public Vector3 m_EndPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (m_TargetObject != null)
        {
            m_StartPosition = m_TargetObject.transform.position;
            m_EndPosition = m_TargetObject.transform.position+m_EndOffset;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (m_IsMoving)
        {
            m_MoveLerp += Time.deltaTime*m_MoveSpeed*m_MoveDirection;
            if (m_MoveDirection==1)
            {
                if (m_MoveLerp>=1)
                {
                    m_MoveLerp = 1;
                    m_IsMoving=false;
                }
            }
            else
            {
                if (m_MoveLerp <=0)
                {
                    m_MoveLerp = 0;
                    m_IsMoving = false;
                }
            }

            Vector3 newPos = Vector3.Lerp(m_StartPosition, m_EndPosition, m_MoveLerp);

            if (m_TargetObject!=null)
            {
                m_TargetObject.transform.position = newPos;
            }
        }
    }

    public void PlayForward()
    {
        m_IsMoving = true;
        m_MoveDirection = 1;
    }

    private void OnDrawGizmos()
    {
        if (m_TargetObject !=null)
        {
            Gizmos.DrawWireCube(m_TargetObject.transform.position,new Vector3(2,2,2));
            Gizmos.DrawWireCube(m_TargetObject.transform.position+ m_EndOffset, new Vector3(2, 2, 2));

            Gizmos.DrawLine(transform.position, m_TargetObject.transform.position);

            
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (m_TargetObject != null)
        {
            if (m_TargetObject.TryGetComponent(out MeshRenderer meshRenderer))
            {
                Bounds bound = meshRenderer.bounds;
                Gizmos.DrawWireCube(bound.center, bound.size);
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(bound.center + m_EndOffset, bound.size);
            }
        }
    }
}
