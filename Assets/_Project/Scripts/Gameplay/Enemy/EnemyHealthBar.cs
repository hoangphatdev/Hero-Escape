using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyHealthBar : MonoBehaviour
{
    [Header("Layout")]
    [SerializeField] private Vector2 _size = new Vector2(0.9f, 0.09f);
    [SerializeField] private float _offsetAboveCollider = 0.15f;
    [SerializeField] private float _fallbackHeight = 0.9f;

    [Header("Colors")]
    [SerializeField] private Color _fullColor = new Color(0.35f, 0.9f, 0.35f);
    [SerializeField] private Color _lowColor = new Color(0.95f, 0.25f, 0.2f);
    [SerializeField] private Color _backgroundColor = new Color(0.08f, 0.08f, 0.08f, 0.85f);
    [SerializeField] private int _sortingOrder = 12;

    private EnemyHealth _enemyHealth;
    private SpriteRenderer _backgroundRenderer;
    private SpriteRenderer _fillRenderer;
    private Transform _fillTransform;
    private Texture2D _texture;
    private Sprite _sprite;

    private void Awake()
    {
        _enemyHealth = GetComponent<EnemyHealth>();
        BuildBar();
    }

    private void Start()
    {
        if (_enemyHealth != null)
        {
            Refresh(_enemyHealth.CurrentHealth, _enemyHealth.MaxHealth);
        }
    }

    private void OnEnable()
    {
        if (_enemyHealth == null)
        {
            _enemyHealth = GetComponent<EnemyHealth>();
        }

        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged += OnDamaged;
            _enemyHealth.OnDied += OnDied;
        }
    }

    private void OnDisable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged -= OnDamaged;
            _enemyHealth.OnDied -= OnDied;
        }
    }

    private void OnDestroy()
    {
        if (_sprite != null)
        {
            Destroy(_sprite);
        }

        if (_texture != null)
        {
            Destroy(_texture);
        }
    }

    private void OnDamaged(int current, int max)
    {
        Refresh(current, max);
    }

    private void OnDied()
    {
        if (_backgroundRenderer != null)
        {
            _backgroundRenderer.enabled = false;
        }

        if (_fillRenderer != null)
        {
            _fillRenderer.enabled = false;
        }
    }

    private void Refresh(int current, int max)
    {
        if (_fillTransform == null || _fillRenderer == null)
        {
            return;
        }

        float fraction = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
        _fillTransform.localScale = new Vector3(fraction, 1f, 1f);
        _fillTransform.localPosition = new Vector3(-(1f - fraction) * 0.5f, 0f, 0f);
        _fillRenderer.color = Color.Lerp(_lowColor, _fullColor, fraction);
    }

    private void BuildBar()
    {
        _texture = new Texture2D(1, 1);
        _texture.SetPixel(0, 0, Color.white);
        _texture.Apply();
        _sprite = Sprite.Create(_texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);

        Collider2D body = GetComponent<Collider2D>();
        float topWorld = body != null ? body.bounds.max.y : transform.position.y + _fallbackHeight;
        Vector3 parentScale = transform.lossyScale;

        GameObject barRoot = new GameObject("HealthBar");
        barRoot.transform.SetParent(transform, false);
        barRoot.transform.localPosition = new Vector3(0f, (topWorld + _offsetAboveCollider - transform.position.y) / Mathf.Max(0.0001f, parentScale.y), 0f);
        barRoot.transform.localScale = new Vector3(
            _size.x / Mathf.Max(0.0001f, Mathf.Abs(parentScale.x)),
            _size.y / Mathf.Max(0.0001f, Mathf.Abs(parentScale.y)),
            1f);

        GameObject background = new GameObject("Background");
        background.transform.SetParent(barRoot.transform, false);
        _backgroundRenderer = background.AddComponent<SpriteRenderer>();
        _backgroundRenderer.sprite = _sprite;
        _backgroundRenderer.color = _backgroundColor;
        _backgroundRenderer.sortingOrder = _sortingOrder;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(barRoot.transform, false);
        _fillRenderer = fill.AddComponent<SpriteRenderer>();
        _fillRenderer.sprite = _sprite;
        _fillRenderer.sortingOrder = _sortingOrder + 1;
        _fillTransform = fill.transform;
    }
}
