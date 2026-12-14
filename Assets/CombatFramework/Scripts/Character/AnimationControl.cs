using UnityEngine;

public class AnimationControl : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 1f;
    [SerializeField] private float blendDampTime = 0.1f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    /// <summary>
    /// Updates the idle/walk animation blend.
    /// </summary>
    public void SetMovementSpeed(float speed)
    {
        if (animator == null) return;

        float normalizedSpeed = Mathf.Clamp01(speed / walkSpeed);

        animator.SetFloat(
            SpeedHash,
            normalizedSpeed,
            blendDampTime,
            Time.deltaTime
        );
    }

    /// <summary>
    /// Plays an animation immediately.
    /// </summary>
    public void Play(string stateName)
    {
        if (animator == null) return;
        animator.Play(stateName);
    }

    /// <summary>
    /// Plays an animation on a specific layer.
    /// </summary>
    public void Play(string stateName, int layer)
    {
        if (animator == null) return;
        animator.Play(stateName, layer);
    }

    /// <summary>
    /// Crossfades into an animation.
    /// </summary>
    public void CrossFade(string stateName, float transitionTime = 0.1f)
    {
        if (animator == null) return;
        animator.CrossFade(stateName, transitionTime);
    }

    /// <summary>
    /// Stops the current animation and returns control to the Animator Controller.
    /// </summary>
    public void Rebind()
    {
        if (animator == null) return;
        animator.Rebind();
        animator.Update(0f);
    }
}