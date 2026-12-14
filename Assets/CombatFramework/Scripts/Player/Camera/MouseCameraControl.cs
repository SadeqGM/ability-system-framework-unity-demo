using TMPro;
using UnityEngine;

public class MouseCameraControl : MonoBehaviour
{
    public bool m_CanSpin = false;
    public float m_SpinAngle = 0;
    public bool m_MousePan = false;
    public bool m_MouseRotate = false;
    public Vector3 m_MouseClickInitPosition;
    public float m_StartAngle;
    public float m_StartDistance = 0;
    public GameplayCamera m_GameplayCamera;
    public Vector3 m_PanStartPosition;

    public float CameraZoomSpeed = 20f;
    public float CameraSpinSpeed = 10;
    // Start is called before the first frame update
    void Start()
    {
        m_CanSpin = true;
        m_SpinAngle = 0;
    }

    // Update is called once per frame
    void Update()
    {

       

        if (Input.mouseScrollDelta.y > 0)
        {
            m_GameplayCamera.AddDistance(-CameraZoomSpeed * Time.deltaTime);
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            m_GameplayCamera.AddDistance(CameraZoomSpeed * Time.deltaTime);
        }

        if (m_CanSpin)
        {
            if (!m_MouseRotate)
            {
                if (Input.GetMouseButtonDown(2))
                {
                    m_MouseRotate = true;
                    m_MouseClickInitPosition = Input.mousePosition;
                    //m_GameplayCamera.SetSnapAngle();
                    //m_StartAngle = m_SpinAngle;
                }
            }
            else
            {
                Vector3 deltaMouseMove = Input.mousePosition - m_MouseClickInitPosition;
                //Vector2 deltaSpin = new Vector2 (-deltaMouseMove.y, deltaMouseMove.x);
                //m_GameplayCamera.SetDeltaAngle(CameraSpinSpeed * deltaSpin);
                m_GameplayCamera.AddAngle(new Vector2(0,Time.deltaTime* CameraSpinSpeed * deltaMouseMove.x));

                //transform.forward = Quaternion.Euler(0, m_SpinAngle, 0) * -m_Offset;
                if (!Input.GetMouseButton(2))
                {
                    m_MouseRotate = false;
                }
            }

            if (!m_MousePan)
            {
                if (Input.GetMouseButtonDown(1))
                {
                    m_MousePan = true;
                    m_MouseClickInitPosition = Input.mousePosition;
                    //m_PanStartPosition = m_TargetTransform.position;
                    //m_StartAngle = m_SpinAngle;
                    //m_StartDistance = m_Distance;
                    //m_SpinInitPosition = transform.position;
                }
            }
            else
            {
                Vector3 deltaMouseMove = Input.mousePosition - m_MouseClickInitPosition;
                float speed = 200f / Screen.width;
                //m_SpinAngle = m_StartAngle + speed * deltaMouseMove.x;
                //m_Distance = m_StartDistance+ speed * deltaMouseMove.y;
                //m_TargetTransform.position = m_PanStartPosition + speed * new Vector3(-deltaMouseMove.x, 0, -deltaMouseMove.y);
                //transform.forward = Quaternion.Euler(0, m_SpinAngle, 0) * -m_Offset;
                if (!Input.GetMouseButton(1))
                {
                    m_MousePan = false;
                }
            }
        }
    }

}
