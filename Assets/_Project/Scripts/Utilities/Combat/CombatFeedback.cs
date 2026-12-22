using System.Collections;
using UnityEngine;

public class CombatFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraShake _cameraShake;

    [Header("Hit")]
    [SerializeField] private int _hitParticleCount = 6;
    [SerializeField] private float _particleLifetime = 0.35f;
    [SerializeField] private float _damageTextLifetime = 0.6f;

    [Header("Slash & Trail")]
    [SerializeField] private float _slashLifetime = 0.12f;
    [SerializeField] private float _dashTrailInterval = 0.03f;
    [SerializeField] private float _dashTrailLifetime = 0.2f;

    [Header("Ultimate")]
    [SerializeField] private float _ultimateStrikeLifetime = 0.15f;

    private Sprite _squareSprite;
    private Texture2D _squareTexture;
    private SpriteRenderer _playerSprite;
    private float _nextDashTrailTime;

    public static CombatFeedback Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        CreateSquareSprite();

        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            _playerSprite = player.GetComponent<SpriteRenderer>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (_squareSprite != null)
        {
            Destroy(_squareSprite);
        }

        if (_squareTexture != null)
        {
            Destroy(_squareTexture);
        }
    }

    public void PlayEnemyHit(Vector2 position, Color color, int damage)
    {
        GameManager.Instance?.TriggerHitStop(0.04f);
        _cameraShake?.Shake(0.35f);
        SpawnParticles(position, color);
        SpawnDamageText(position + Vector2.up * 0.7f, damage.ToString(), Color.white);
    }

    public void PlayPlayerHit(Vector2 position)
    {
        GameManager.Instance?.TriggerHitStop(0.06f);
        _cameraShake?.Shake(0.7f);
        SpawnParticles(position, new Color(1f, 0.3f, 0.3f));
    }

    // public void PlaySlash(Vector2 center, Vector2 size)
    // {
    //     StartCoroutine(SlashRoutine(center, size));
    // }

    public void PlayDashTrail(Vector2 position, bool flipX)
    {
        if (_playerSprite == null || _playerSprite.sprite == null || Time.time < _nextDashTrailTime)
        {
            return;
        }

        _nextDashTrailTime = Time.time + _dashTrailInterval;
        StartCoroutine(DashTrailRoutine(position, flipX));
    }

    public void PlayLandingDust(Vector2 position)
    {
        SpawnParticles(position, new Color(0.9f, 0.9f, 0.9f, 0.8f), 4, 0.45f);
    }

    public void PlayUltimateStrike(Vector2 position, Color color)
    {
        GameObject strike = CreateSquare("UltimateStrike", position + Vector2.up * 1.5f, color, 1f);
        strike.transform.localScale = new Vector3(0.3f, 2.2f, 1f);
        strike.GetComponent<SpriteRenderer>().sortingOrder = 5;
        Destroy(strike, _ultimateStrikeLifetime);
    }

    private void SpawnParticles(Vector2 position, Color color, int count = -1, float speedMultiplier = 1f)
    {
        int particleCount = count < 0 ? _hitParticleCount : count;
        for (int i = 0; i < particleCount; i++)
        {
            GameObject particle = CreateSquare("HitParticle", position, color, Random.Range(0.08f, 0.16f));
            Vector2 direction = Random.insideUnitCircle.normalized;
            if (direction == Vector2.zero)
            {
                direction = Vector2.up;
            }

            Vector2 velocity = direction * Random.Range(1.5f, 3.5f) * speedMultiplier;
            StartCoroutine(ParticleRoutine(particle, velocity));
        }
    }

    private IEnumerator ParticleRoutine(GameObject particle, Vector2 velocity)
    {
        SpriteRenderer renderer = particle.GetComponent<SpriteRenderer>();
        Color baseColor = renderer.color;
        float elapsed = 0f;

        while (elapsed < _particleLifetime && particle != null)
        {
            float delta = Time.unscaledDeltaTime;
            elapsed += delta;
            particle.transform.position += (Vector3)(velocity * delta);
            velocity *= 0.92f;
            baseColor.a = Mathf.Lerp(1f, 0f, elapsed / _particleLifetime);
            renderer.color = baseColor;
            yield return null;
        }

        if (particle != null)
        {
            Destroy(particle);
        }
    }

    private void SpawnDamageText(Vector2 position, string text, Color color)
    {
        GameObject textObject = new GameObject("DamageText");
        textObject.transform.position = position;

        TextMesh textMesh = textObject.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textMesh.fontSize = 48;
        textMesh.characterSize = 0.05f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = color;

        MeshRenderer meshRenderer = textObject.GetComponent<MeshRenderer>();
        if (meshRenderer != null && textMesh.font != null)
        {
            meshRenderer.sharedMaterial = textMesh.font.material;
            meshRenderer.sortingOrder = 20;
        }

        StartCoroutine(DamageTextRoutine(textObject, textMesh, color));
    }

    private IEnumerator DamageTextRoutine(GameObject textObject, TextMesh textMesh, Color color)
    {
        float elapsed = 0f;
        Vector3 start = textObject.transform.position;

        while (elapsed < _damageTextLifetime && textObject != null)
        {
            float delta = Time.unscaledDeltaTime;
            elapsed += delta;
            float t = Mathf.Clamp01(elapsed / _damageTextLifetime);
            textObject.transform.position = start + Vector3.up * (t * 0.8f);
            color.a = Mathf.Lerp(1f, 0f, t);
            textMesh.color = color;
            yield return null;
        }

        if (textObject != null)
        {
            Destroy(textObject);
        }
    }

    private IEnumerator SlashRoutine(Vector2 center, Vector2 size)
    {
        GameObject slash = CreateSquare("AttackSlash", center, new Color(1f, 1f, 0.6f, 0.9f), 1f);
        slash.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer renderer = slash.GetComponent<SpriteRenderer>();
        Color color = renderer.color;
        float elapsed = 0f;

        while (elapsed < _slashLifetime && slash != null)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(0.9f, 0f, elapsed / _slashLifetime);
            renderer.color = color;
            yield return null;
        }

        if (slash != null)
        {
            Destroy(slash);
        }
    }

    private IEnumerator DashTrailRoutine(Vector2 position, bool flipX)
    {
        GameObject trail = new GameObject("DashTrail");
        trail.transform.position = position;

        SpriteRenderer renderer = trail.AddComponent<SpriteRenderer>();
        renderer.sprite = _playerSprite.sprite;
        renderer.flipX = flipX;
        renderer.sortingOrder = _playerSprite.sortingOrder - 1;
        Color color = new Color(0.4f, 0.8f, 1f, 0.6f);
        renderer.color = color;

        float elapsed = 0f;
        while (elapsed < _dashTrailLifetime && trail != null)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(0.6f, 0f, elapsed / _dashTrailLifetime);
            renderer.color = color;
            yield return null;
        }

        if (trail != null)
        {
            Destroy(trail);
        }
    }

    private GameObject CreateSquare(string name, Vector2 position, Color color, float size)
    {
        GameObject square = new GameObject(name);
        square.transform.position = position;
        square.transform.localScale = new Vector3(size, size, 1f);

        SpriteRenderer renderer = square.AddComponent<SpriteRenderer>();
        renderer.sprite = _squareSprite;
        renderer.color = color;
        renderer.sortingOrder = 15;
        return square;
    }

    private void CreateSquareSprite()
    {
        _squareTexture = new Texture2D(1, 1);
        _squareTexture.SetPixel(0, 0, Color.white);
        _squareTexture.Apply();
        _squareSprite = Sprite.Create(_squareTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }
}
