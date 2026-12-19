using UnityEngine;

public class ActorAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _visual;
    [SerializeField] private Rigidbody2D _rigidbody;

    [Header("Run")]
    [SerializeField] private float _runSpeedThreshold = 0.5f;
    [SerializeField] private float _runBobAmount = 0.06f;
    [SerializeField] private float _runBobSpeed = 12f;
    [SerializeField] private float _runSquash = 0.06f;

    [Header("Air & Landing")]
    [SerializeField] private float _airStretch = 0.02f;
    [SerializeField] private float _maxStretch = 0.18f;
    [SerializeField] private float _landingSpeedThreshold = 3f;
    [SerializeField] private float _landingSquashDuration = 0.16f;
    [SerializeField] private float _landingSquashAmount = 0.18f;

    [Header("Attack")]
    [SerializeField] private float _attackPunchDuration = 0.12f;
    [SerializeField] private float _attackPunchAmount = 0.15f;

    [Header("Smoothing")]
    [SerializeField] private float _recoverSpeed = 14f;

    private Vector3 _baseScale;
    private Vector3 _baseLocalPosition;
    private float _previousVelocityY;
    private float _landingSquashUntil;
    private float _attackPunchUntil;

    private void Awake()
    {
        if (_visual == null)
        {
            _visual = transform;
        }

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        _baseScale = _visual.localScale;
        _baseLocalPosition = _visual.localPosition;
    }

    public void PlayAttackPunch()
    {
        _attackPunchUntil = Time.time + _attackPunchDuration;
    }

    private void Update()
    {
        if (_visual == null || _rigidbody == null)
        {
            return;
        }

        Vector2 velocity = _rigidbody.linearVelocity;
        float delta = Time.deltaTime;
        Vector3 targetScale = _baseScale;
        Vector3 targetPosition = _baseLocalPosition;

        bool airborne = Mathf.Abs(velocity.y) > 0.5f;
        if (airborne)
        {
            float stretch = Mathf.Clamp(velocity.y * _airStretch, -_maxStretch * 0.5f, _maxStretch);
            targetScale = Vector3.Scale(_baseScale, new Vector3(1f - stretch * 0.5f, 1f + stretch, 1f));
        }
        else if (Mathf.Abs(velocity.x) > _runSpeedThreshold)
        {
            float bob = Mathf.Abs(Mathf.Sin(Time.time * _runBobSpeed)) * _runBobAmount;
            targetPosition.y += bob;
            targetScale = Vector3.Scale(_baseScale, new Vector3(1f + bob * _runSquash, 1f - bob * _runSquash, 1f));
        }

        if (_previousVelocityY < -_landingSpeedThreshold && Mathf.Abs(velocity.y) < 0.5f)
        {
            _landingSquashUntil = Time.time + _landingSquashDuration;
        }

        _previousVelocityY = velocity.y;

        if (Time.time < _landingSquashUntil)
        {
            float t = 1f - Mathf.Clamp01((_landingSquashUntil - Time.time) / _landingSquashDuration);
            float squash = Mathf.Sin(t * Mathf.PI) * _landingSquashAmount;
            targetScale = Vector3.Scale(targetScale, new Vector3(1f + squash, 1f - squash, 1f));
        }

        if (Time.time < _attackPunchUntil)
        {
            float t = 1f - Mathf.Clamp01((_attackPunchUntil - Time.time) / _attackPunchDuration);
            float punch = Mathf.Sin(t * Mathf.PI) * _attackPunchAmount;
            targetScale.x += punch;
        }

        float blend = 1f - Mathf.Exp(-_recoverSpeed * delta);
        _visual.localScale = Vector3.Lerp(_visual.localScale, targetScale, blend);
        _visual.localPosition = Vector3.Lerp(_visual.localPosition, targetPosition, blend);
    }
}
