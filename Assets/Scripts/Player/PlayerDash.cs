using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float _dashTime = 0.45f;
    [SerializeField] private float _dashSpeed = 10f;
    [SerializeField] private float _timeBtwDashes = 0.25f;

    public bool IsDashing { get; private set; }

    private bool _canDashAfterCooldown = true;

    private Coroutine _dashCoroutine;
    private Coroutine _dashCooldownCoroutine;
    private Rigidbody2D _rb;

    private Player _player;

    private Animator _anim;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _player = GetComponent<Player>();
        _anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (UserInput.instance.controls.Dash.DashAction.WasPressedThisFrame() && !IsDashing && _canDashAfterCooldown)
        {
            //stop any walk animations
            _anim.SetBool("isWalking", false);

            //perform dash
            _dashCoroutine = StartCoroutine(PerformDash());
        }
    }

    private IEnumerator PerformDash()
    {
        IsDashing = true;
        _canDashAfterCooldown = false;

        int facingDir = DetermineFacingDirection();

        float elapsedTime = 0f;
        while(elapsedTime < _dashTime)
        {
            elapsedTime += Time.deltaTime;

            _rb.velocity = new Vector2(_dashSpeed * facingDir, 0f);

            yield return null;
        }

        IsDashing = false;

        _dashCooldownCoroutine = StartCoroutine(DashCountdownTillNextUse());
    }

    private int DetermineFacingDirection()
    {
        if (_player.IsFacingRight)
        {
            return 1;
        }
        else
        {
            return -1;
        }
    }

    private IEnumerator DashCountdownTillNextUse()
    {
        float elapsedTime = 0f;
        while(elapsedTime < _timeBtwDashes)
        {
            elapsedTime += Time.deltaTime;

            yield return null;
        }

        _canDashAfterCooldown = true;
    }
}
