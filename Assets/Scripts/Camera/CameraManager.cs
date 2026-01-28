using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;


public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;

    [SerializeField] private CinemachineVirtualCamera[] allVirtualCams;

    [Header("Controls for Lerping the Y Damping During Player Jump")]
    [SerializeField] private float _fallYPanAmount = 0.25f;
    [SerializeField] private float _fallYPanTime = 0.35f;
    public float _fallSpeedYDampingChangeThreshold = -15f;

    private CinemachineVirtualCamera _currentCam;
    private CinemachineFramingTransposer _framingTransposer;

    private Coroutine _panCameraCoroutine;
    private Coroutine _lerpYPanCoroutine;

    private Vector2 _startingTrackedObjectOffset;

    private float _normYPanAmount;

    public bool IsLerpingYDamping { get; private set; }
    public bool LerpedFromPlayerFalling { get;  set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        for (int i = 0; i < allVirtualCams.Length; i++)
        {
            if (allVirtualCams[i].enabled)
            {
                //set the current active camera
                _currentCam = allVirtualCams[i];

                //set the framing transposer
                _framingTransposer = _currentCam.GetCinemachineComponent<CinemachineFramingTransposer>();
            }
        }

        //set the starting position of the tracked object offset
        _startingTrackedObjectOffset = _framingTransposer.m_TrackedObjectOffset;

        //set the YDamping amount so it's based on the inspector value
        _normYPanAmount = _framingTransposer.m_YDamping;
    }

    public void SwapCamera(CinemachineVirtualCamera cameraFromLeft, CinemachineVirtualCamera cameraFromRight, Vector2 triggerExitDirection)
    {
        //if the current camera is the camera on the left and our trigger exit direction was on the right
        if (_currentCam == cameraFromLeft && triggerExitDirection.x > 0f)
        {
            //activate new camera
            cameraFromRight.enabled = true;

            //deactivate current camera
            cameraFromLeft.enabled = false;

            //set new camera as current camera
            _currentCam = cameraFromRight;

            //update our composer
            _framingTransposer = _currentCam.GetCinemachineComponent<CinemachineFramingTransposer>();
        }

        //if the current camera is the camera on the right and our trigger hit direction was on the left
        else if (_currentCam == cameraFromRight && triggerExitDirection.x < 0f)
        {
            //activate new camera
            cameraFromLeft.enabled = true;

            //deactivate current camera
            cameraFromRight.enabled = false;

            //set new camera as current camera
            _currentCam = cameraFromLeft;

            //update our composer
            _framingTransposer = _currentCam.GetCinemachineComponent<CinemachineFramingTransposer>();
        }
    }

    public void PanCameraOnContact(float panDistance, float panTime, PanDirection panDirection, bool panToStartingPos)
    {
        _panCameraCoroutine = StartCoroutine(PanCamera(panDistance, panTime, panDirection, panToStartingPos));
    }

    private IEnumerator PanCamera(float panDistance, float panTime, PanDirection panDirection, bool panToStartingPos)
    {
        Vector2 endPos = Vector2.zero;
        Vector2 startingPos = Vector2.zero;

        //handle pan from trigger
        if (!panToStartingPos)
        {
            //set the direction and distance

            switch (panDirection)
            {
                case PanDirection.Up:
                    endPos = Vector2.up;
                    break;
                case PanDirection.Down:
                    endPos = Vector2.down;
                    break;
                case PanDirection.Left:
                    endPos = Vector2.right;
                    break;
                case PanDirection.Right:
                    endPos = Vector2.left;
                    break;
                default:
                    break;
            }

            endPos *= panDistance;

            startingPos = _startingTrackedObjectOffset;

            endPos += startingPos;
        }

        //handle pan back to the start
        else
        {
            startingPos = _framingTransposer.m_TrackedObjectOffset;
            endPos = _startingTrackedObjectOffset;
        }       


        float elapsedTime = 0f;
        while(elapsedTime < panTime)
        {
            elapsedTime += Time.deltaTime;

            Vector3 panLerp = Vector3.Lerp(startingPos, endPos, (elapsedTime / panTime));
            _framingTransposer.m_TrackedObjectOffset = panLerp;

            yield return null;
        }
    }

    public void LerpYDamping(bool isPlayerFalling)
    {
        _lerpYPanCoroutine = StartCoroutine(LerpYAction(isPlayerFalling));
    }

    private IEnumerator LerpYAction(bool isPlayerFalling)
    {
        IsLerpingYDamping = true;

        //grab the starting pan amount
        float startDampAmount = _framingTransposer.m_YDamping;
        float endDampAmount = 0f;
        
        //determine the end pan amount
        if (isPlayerFalling)
        {
            endDampAmount = _fallYPanAmount;
            LerpedFromPlayerFalling = true;
        }

        else
        {
            endDampAmount = _normYPanAmount;
        }

        //lerp the pan amount
        float elapsedTime = 0f;
        while(elapsedTime < _fallYPanTime)
        {
            elapsedTime += Time.deltaTime;

            float lerpedPanAmount = Mathf.Lerp(startDampAmount, endDampAmount, (elapsedTime / _fallYPanTime));
            _framingTransposer.m_YDamping = lerpedPanAmount;

            yield return null;
        }

        IsLerpingYDamping = false;
    }
}
