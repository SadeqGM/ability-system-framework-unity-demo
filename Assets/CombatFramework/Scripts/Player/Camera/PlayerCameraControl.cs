using UltimateArcadeShooter;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCameraControl : MonoBehaviour
{

    public static PlayerCameraControl Instance;
    public CinemachineCamera m_GameplayCamera;
    public CinemachineCamera m_DashCamera;
    public CinemachineCamera m_DeadCamera;
    public CinemachineCamera m_HeartCamera;
    private void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetGameplayCamera();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetGameplayCamera()
    {
        CameraControl.m_Current.GetComponent<CinemachineBrain>().DefaultBlend.Time = 1f;
        m_GameplayCamera.gameObject.SetActive(true);
        m_DashCamera.gameObject.SetActive(false);
        m_DeadCamera.gameObject.SetActive(false);
        m_HeartCamera.gameObject.SetActive(false);
    }
    public void SetDashCamera()
    {
        CameraControl.m_Current.GetComponent<CinemachineBrain>().DefaultBlend.Time = .1f;
        m_GameplayCamera.gameObject.SetActive(false);
        m_DashCamera.gameObject.SetActive(true);
        m_DeadCamera.gameObject.SetActive(false);
        m_HeartCamera.gameObject.SetActive(false);
    }

    public void SetDeadCamera()
    {
        CameraControl.m_Current.GetComponent<CinemachineBrain>().DefaultBlend.Time = 2f;
        m_GameplayCamera.gameObject.SetActive(false);
        m_DashCamera.gameObject.SetActive(false);
        m_DeadCamera.gameObject.SetActive(true);
        m_HeartCamera.gameObject.SetActive(false);
    }

    public void SetHeartCamera()
    {
        CameraControl.m_Current.GetComponent<CinemachineBrain>().DefaultBlend.Time = .5f;
        m_GameplayCamera.gameObject.SetActive(false);
        m_DashCamera.gameObject.SetActive(false);
        m_DeadCamera.gameObject.SetActive(false);
        m_HeartCamera.gameObject.SetActive(true);
    }

}
