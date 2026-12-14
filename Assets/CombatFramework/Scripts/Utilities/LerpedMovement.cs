using System;
using System.Collections;
using UltimateArcadeShooter;
using UnityEngine;

public class LerpedMovement : MonoBehaviour
{
    public Vector3 startPosition;
    public Vector3 endPosition;

    public float duration=1;
    public float speed=1;
    public float heightMovement = 0;

    public GameObject targetObject;

    public event Action<Vector3> OnMoveFinished;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    public void StartMove(GameObject target,Vector3 startPos,Vector3 endPos,float deltaY,float duration)
    {
        this.startPosition = startPos;
        this.endPosition = endPos;
        this.duration = duration;
        this.targetObject = target;
        this.heightMovement = deltaY;

        if (targetObject == null) return;
        StartCoroutine(CoMove());

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator CoMove()
    {
        float lerp = 0;
        speed = 1f/duration;
        while (lerp <= 1)
        {
            Vector3 up = new Vector3(0, heightMovement*Helper.VerticalCurve(lerp), 0);
            targetObject.transform.position = Vector3.Lerp(startPosition, endPosition, lerp)+up;
            lerp += speed * Time.deltaTime;
            yield return null;
        }
        targetObject.transform.position = endPosition;
        OnMoveFinished?.Invoke(endPosition);
        Destroy(gameObject);
    }
}
