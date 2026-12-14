using System;
using UltimateArcadeShooter;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.UI;

public class MouseInputContext
{
    public Vector3 worldPoint;
    public GameObject targetObject;
}
public class MouseAimControl
{
    public LayerMask LayerMask;

    public MouseInputContext mouseInputContext = new MouseInputContext();

    public event Action<MouseInputContext> OnMouseButtonPrimary;
    public event Action<MouseInputContext> OnMouseButtonSecondary;

    [SerializeField] private InputActionReference mousePosition;
    // Update is called once per frame
    public void Update()
    {
        //UpdateCast();
        //CheckInput();

       
    }


    void UpdateCast()
    {
        Vector3 hitPoint;
        GameObject tempObject;
        //if( GetMouseAim(out hitPoint,out tempObject,LayerMask))
        //{
            //mouseInputContext.worldPoint = hitPoint;
            //mouseInputContext.targetObject = tempObject;
            //if (currentAimTarget != null)
            //{
            //    mouseInputContext.worldPoint = hitPoint;
            //    mouseInputContext.targetObject = tempObject;


            //    TargetableObject targetObject = currentAimTarget.GetComponent<TargetableObject>();
            //    if (targetObject != null) 
            //    {
            //        CursorUI.Instance.EnableAimText(targetObject.displayTitle);
            //    }
            //    else
            //    {
            //        CursorUI.Instance.DistableAimText();
            //    }
            //}
            //else
            //{
            //    currentAimTarget = tempObject;
            //    currentAimPoint = hitPoint;

            //    TargetableObject targetObject = currentAimTarget.GetComponent<TargetableObject>();
            //    if (targetObject != null)
            //    {
            //        CursorUI.Instance.EnableAimText(targetObject.displayTitle);
            //    }
            //    else
            //    {
            //        CursorUI.Instance.DistableAimText();
            //    }
            //}
        //}
        //else
        //{
            //if (currentAimTarget != null)
            //{
            //    currentAimTarget = null;
            //    currentAimPoint = Vector3.zero;
            //    CursorUI.Instance.DistableAimText();
            //}
        //}

    }
    void CheckInput()
    {
        //if (EventSystem.current.IsPointerOverGameObject()) return;

        //if (Input.GetMouseButtonDown(0))
        //{
        //    OnMouseButtonPrimary?.Invoke(new MouseInputContext() { worldPoint =currentAimPoint, targetObject = currentAimTarget }) ;
        //}

        //if (Input.GetMouseButtonDown(1))
        //{
        //    OnMouseButtonSecondary?.Invoke(new MouseInputContext() { worldPoint = currentAimPoint, targetObject = currentAimTarget });
        //}
    }

    public void RaiseLostTarget() { }
    public void RaiseChangeTarget() { }
    public void RaiseNewTarget() { }

    public bool GetMouseAim(Vector2 screenPosition, out Vector3 point, out GameObject targetObject,LayerMask layerMask)
    {

        Ray ray = CameraControl.m_Current.m_Camera.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out var hit, 1000, layerMask))
        {
            point = hit.point;
            //Debug.Log($"mouse aim point : {hit.point}");
            targetObject = hit.collider.gameObject;
            return true;
        }

        point= Vector3.zero;
        targetObject = null;
        
        return false;
    }

    public Vector3 GetMouseWorldPosition()
    {
        Ray ray = CameraControl.m_Current.m_Camera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out var hit, 1000, LayerMask))
        {
            return hit.point;
        }

        return Vector3.zero;
    }

}
