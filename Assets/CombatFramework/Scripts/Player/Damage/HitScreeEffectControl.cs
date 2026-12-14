using System.Collections;
using UltimateArcadeShooter;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

public class HitScreeEffectControl : MonoBehaviour
{
    public Volume m_EffectVolume;
    public CinemachineImpulseSource m_ImpulseSource;
    public static HitScreeEffectControl Instance;

    public AnimationCurve m_WeightCurve;

    private void Awake()
    {
        Instance = this; 
    }

    private void OnEnable()
    {
        GameEventsSystem.OnPlayerDamaged += StartGlow;
    }

    private void OnDisable()
    {
        GameEventsSystem.OnPlayerDamaged -= StartGlow;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_EffectVolume.weight = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGlow(DamageEvent damage)
    {
        StopAllCoroutines();

        m_ImpulseSource.GenerateImpulse();
        StartCoroutine(Co_HitGlow());
    }

    public IEnumerator Co_HitGlow()
    {
        float lerp = 0;
        while (lerp<1) 
        {
            m_EffectVolume.weight = m_WeightCurve.Evaluate(lerp);
            lerp += 2*Time.deltaTime;
            yield return null;
        }
        m_EffectVolume.weight = 0.0f;
    }
}
