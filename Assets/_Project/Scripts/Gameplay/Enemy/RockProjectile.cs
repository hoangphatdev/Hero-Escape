using UnityEngine;

public class RockProjectile : MonoBehaviour
{
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _lifetime = 5f;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _killHeight = -10f;

    private SpriteRenderer _spriteRenderer;
    private Texture2D _texture;
    private Sprite _sprite;
    private float _spawnTime;
    private bool _hasHit;

    public bool HasHit => _hasHit;
    public int Damage => _damage;

    public static RockProjectile Spawn(Vector2 position, Vector2 velocity, int damage, LayerMask groundLayer, float lifetime, float size, Color color)
    {
        GameObject rock = new GameObject("OrcRock");
        rock.transform.position = position;
        rock.transform.localScale = Vector3.one * Mathf.Max(0.05f, size);

        CircleCollider2D rockCollider = rock.AddComponent<CircleCollider2D>();
        rockCollider.isTrigger = true;

        Rigidbody2D body = rock.AddComponent<Rigidbody2D>();
        body.gravityScale = 1.4f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.linearVelocity = velocity;

        RockProjectile projectile = rock.AddComponent<RockProjectile>();
        projectile.Initialize(damage, groundLayer, lifetime, color);
        return projectile;
    }

    private void Awake()
    {
        _spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        _spriteRenderer.sortingOrder = 8;
    }

    public void Initialize(int damage, LayerMask groundLayer, float lifetime, Color color)
    {
        _damage = damage;
        _groundLayer = groundLayer;
        _lifetime = lifetime;
        _spawnTime = Time.time;

        _texture = new Texture2D(1, 1);
        _texture.SetPixel(0, 0, Color.white);
        _texture.Apply();
        _sprite = Sprite.Create(_texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);

        _spriteRenderer.sprite = _sprite;
        _spriteRenderer.color = color;
    }

    private void Update()
    {
        if (Time.time - _spawnTime >= _lifetime || transform.position.y < _killHeight)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasHit)
        {
            return;
        }

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            _hasHit = true;
            if (!player.IsDead && (GameManager.Instance == null || GameManager.Instance.CurrentState == GameManager.GameState.Playing))
            {
                player.TakeDamage(_damage, transform.position);
            }

            AudioManager.Instance?.PlayRockImpact();
            Destroy(gameObject);
            return;
        }

        if (((1 << other.gameObject.layer) & _groundLayer.value) != 0)
        {
            _hasHit = true;
            AudioManager.Instance?.PlayRockImpact();
            Destroy(gameObject);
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
}
