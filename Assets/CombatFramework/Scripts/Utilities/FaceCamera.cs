using UltimateArcadeShooter;
using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Transform camera = CameraControl.m_Current.transform;
        Vector3 dir = camera.position - transform.position;

        Quaternion rot = CameraControl.m_Current.transform.rotation;

        transform.rotation = rot;
    }
}
