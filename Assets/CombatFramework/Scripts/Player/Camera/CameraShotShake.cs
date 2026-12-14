using UnityEngine;
using Unity.Cinemachine;
public class CameraShotShake : MonoBehaviour
{
    CinemachineBasicMultiChannelPerlin shakeComponent;
    bool shakeStarted = false;
    float shakeTime = 0;
    public AnimationCurve shakeCurve;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shakeComponent = GetComponent<CinemachineBasicMultiChannelPerlin>();
        shakeComponent.AmplitudeGain = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            StartShake();
        }

        if (shakeStarted)
        {
            shakeTime += 5*Time.deltaTime;
            shakeComponent.AmplitudeGain = shakeCurve.Evaluate(shakeTime);
            if (shakeTime >=1)
            {
                shakeTime = 1;
                shakeComponent.AmplitudeGain = 0;
                shakeStarted = false;
            }
        }
    }

    public void StartShake()
    {
        if (shakeStarted) return;

        shakeStarted = true;
        shakeTime = 0;
    }
}
