using UltimateArcadeShooter;
using Unity.Cinemachine;
using UnityEngine;

public class AutoStartImpulse : MonoBehaviour
{
    public float delay = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke(nameof(StartShake),delay);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartShake()
    {
        if (TryGetComponent(out CinemachineImpulseSource source))
        {
            source.GenerateImpulse();
        }
        
    }
}
