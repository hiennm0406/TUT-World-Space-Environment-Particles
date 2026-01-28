using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEditor;

public class SwapCameras : MonoBehaviour
{
    public CustomInspectorObjects customInspectorObjects;

    private Collider2D _coll;

    private void Start()
    {
        _coll = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.CompareTag("Player"))
        {
            if (customInspectorObjects.panCameraOnContact)
            {
                //pan the camera
                CameraManager.instance.PanCameraOnContact(customInspectorObjects.panDistance, customInspectorObjects.panTime, customInspectorObjects.panDirection, false);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Vector2 direction = (collision.transform.position - _coll.bounds.center).normalized;

            if (customInspectorObjects.swapCameras && customInspectorObjects.cameraOnLeft != null && customInspectorObjects.cameraOnRight != null)
            {
                //swap cameras
                CameraManager.instance.SwapCamera(customInspectorObjects.cameraOnLeft, customInspectorObjects.cameraOnRight, direction);
            }

            if (customInspectorObjects.panCameraOnContact)
            {
                //pan the camera
                CameraManager.instance.PanCameraOnContact(customInspectorObjects.panDistance, customInspectorObjects.panTime, customInspectorObjects.panDirection, true);
            }
        }
    }
}

[System.Serializable]
public class CustomInspectorObjects
{
    public bool swapCameras = false;
    public bool panCameraOnContact = false;

    [HideInInspector] public CinemachineVirtualCamera cameraOnLeft;
    [HideInInspector] public CinemachineVirtualCamera cameraOnRight;

    [HideInInspector] public PanDirection panDirection;
    [HideInInspector] public float panDistance = 3f;
    [HideInInspector] public float panTime = 0.35f;
}

public enum PanDirection
{
    Up,
    Down,
    Left,
    Right
}


[CustomEditor(typeof(SwapCameras))]
public class MyScriptEditor : Editor
{
    SwapCameras swap;

    private void OnEnable()
    {
        swap = (SwapCameras)target;
    }

    override public void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (swap.customInspectorObjects.swapCameras)
        {
            EnableCameraFields(swap);
        }

        if (swap.customInspectorObjects.panCameraOnContact)
        {
            EnablePanCameraFields(swap);
        }


        if (GUI.changed)
            EditorUtility.SetDirty(swap);
    }

    private void EnableCameraFields(SwapCameras swap)
    {
        swap.customInspectorObjects.cameraOnLeft = EditorGUILayout.ObjectField("Camera On Left", swap.customInspectorObjects.cameraOnLeft, typeof(CinemachineVirtualCamera), true) as CinemachineVirtualCamera;
        swap.customInspectorObjects.cameraOnRight = EditorGUILayout.ObjectField("Camera On Right", swap.customInspectorObjects.cameraOnRight, typeof(CinemachineVirtualCamera), true) as CinemachineVirtualCamera;
    }

    private void EnablePanCameraFields(SwapCameras swap)
    {
        swap.customInspectorObjects.panDirection = (PanDirection) EditorGUILayout.EnumPopup("Camera Pan Direction", swap.customInspectorObjects.panDirection);
        swap.customInspectorObjects.panDistance = EditorGUILayout.FloatField("Pan Distance", swap.customInspectorObjects.panDistance);
        swap.customInspectorObjects.panTime = EditorGUILayout.FloatField("Pan Time", swap.customInspectorObjects.panTime);
    }       
        
}



