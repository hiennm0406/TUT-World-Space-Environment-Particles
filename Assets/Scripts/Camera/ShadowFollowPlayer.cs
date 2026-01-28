using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowFollowPlayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _playerTrans;

    [Header("Camera Stats")]
    [SerializeField] private float _flipYRotationTime = 0.5f;

    private Coroutine _turnCoroutine;

    private Player _player;

    private bool _isFacingRight;

    private void Awake()
    {
        _player = _playerTrans.gameObject.GetComponent<Player>();

        _isFacingRight = _player.IsFacingRight;        
    }

    private void Update()
    {
        transform.position = _playerTrans.position;
    }

    public void CallTurn()
    {
        _turnCoroutine = StartCoroutine(FlipYLerp());

        //LeanTween.rotateY(this.gameObject, DetermineEndRotation(), 0.5f).setEaseInOutSine();
    }

    private IEnumerator FlipYLerp()
    {
        float startRotation = transform.localEulerAngles.y;
        float endRotationAmount = DetermineEndRotation();
        float yRotation = 0f;

        float elapsedTime = 0f;
        while (elapsedTime < _flipYRotationTime)
        {
            elapsedTime += Time.deltaTime;

            yRotation = Mathf.Lerp(startRotation, endRotationAmount, (elapsedTime / _flipYRotationTime));
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            

            yield return null;
        }
    }

    private float DetermineEndRotation()
    {
        _isFacingRight = !_isFacingRight;

        if (_isFacingRight)
        {
            return 180f;
        }

        else if (!_isFacingRight)
        {
            return 0f;
        }

        else
        {
            return 0f;
        }
    }
}
