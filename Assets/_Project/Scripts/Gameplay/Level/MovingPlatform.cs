using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector2 _travelOffset = new Vector2(2f, 0f);
    [SerializeField] private float _speed = 1.5f;
    [SerializeField] private float _waitAtEnds = 0.4f;

    [Header("Passengers")]
    [SerializeField] private LayerMask _passengerLayer;
    [SerializeField] private float _passengerCheckHeight = 0.15f;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _boxCollider;
    private Vector2 _pointA;
    private Vector2 _pointB;
    private Vector2 _target;
    private float _waitUntil;
    private ContactFilter2D _passengerFilter;
    private readonly Collider2D[] _passengerHits = new Collider2D[4];

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _boxCollider = GetComponent<BoxCollider2D>();

        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.gravityScale = 0f;

        _pointA = _rigidbody.position;
        _pointB = _pointA + _travelOffset;
        _target = _pointB;

        _passengerFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = _passengerLayer,
            useTriggers = false
        };

        if (_passengerLayer.value == 0)
        {
            Debug.LogWarning("MovingPlatform: Passenger LayerMask đang trống.", this);
        }
    }

    private void FixedUpdate()
    {
        if (Time.time < _waitUntil)
        {
            return;
        }

        Vector2 current = _rigidbody.position;
        Vector2 next = Vector2.MoveTowards(current, _target, _speed * Time.fixedDeltaTime);
        _rigidbody.MovePosition(next);

        Vector2 delta = next - current;
        if (delta.sqrMagnitude > 0f)
        {
            CarryPassengers(next, delta);
        }

        if ((next - _target).sqrMagnitude <= 0.000001f)
        {
            _target = _target == _pointB ? _pointA : _pointB;
            _waitUntil = Time.time + _waitAtEnds;
        }
    }

    // Dịch passenger cùng platform để Player không bị tuột khỏi mặt dù collider không ma sát.
    private void CarryPassengers(Vector2 platformPosition, Vector2 delta)
    {
        if (_boxCollider == null)
        {
            return;
        }

        Vector2 worldSize = Vector2.Scale(_boxCollider.size, transform.lossyScale);
        Vector2 worldOffset = Vector2.Scale(_boxCollider.offset, transform.lossyScale);
        Vector2 checkCenter = platformPosition + worldOffset
            + Vector2.up * (worldSize.y * 0.5f + _passengerCheckHeight * 0.5f + 0.01f);
        Vector2 checkSize = new Vector2(worldSize.x * 0.9f, _passengerCheckHeight);

        int count = Physics2D.OverlapBox(checkCenter, checkSize, 0f, _passengerFilter, _passengerHits);
        for (int i = 0; i < count; i++)
        {
            Collider2D hit = _passengerHits[i];
            if (hit == null)
            {
                continue;
            }

            Rigidbody2D passenger = hit.attachedRigidbody;
            if (passenger == null || passenger == _rigidbody || passenger.bodyType != RigidbodyType2D.Dynamic)
            {
                continue;
            }

            passenger.position += delta;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 origin = Application.isPlaying && _rigidbody != null ? _rigidbody.position : (Vector2)transform.position;
        Vector2 end = origin + _travelOffset;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origin, end);
        Gizmos.DrawWireSphere(origin, 0.15f);
        Gizmos.DrawWireSphere(end, 0.15f);
    }
}
