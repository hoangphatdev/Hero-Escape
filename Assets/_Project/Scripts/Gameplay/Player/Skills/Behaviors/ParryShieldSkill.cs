using UnityEngine;

public class ParryShieldSkill : MonoBehaviour
{
    [SerializeField] private float _activeDuration = 0.35f;
    [SerializeField] private float _perfectParryWindow = 0.15f;
    [SerializeField] private float _deflectRadius = 1.6f;
    [SerializeField] private Transform _deflectPoint;
    [SerializeField] private LayerMask _enemyProjectileLayer;
    [SerializeField] private GameObject _shieldVfx;

    private float _timer;
    private float _elapsed;
    private bool _deflectedThisCast;

    public bool IsBlocking => _timer > 0f;
    public bool IsPerfectParry => _timer > 0f && _elapsed <= _perfectParryWindow;

    public void Execute()
    {
        Debug.Log($"[Parry] Execute! shieldVfx={(_shieldVfx != null ? _shieldVfx.name : "NULL")}");
        _timer = _activeDuration;
        _elapsed = 0f;
        _deflectedThisCast = false;
        if (_shieldVfx != null) _shieldVfx.SetActive(true);
    }

    private void Update()
    {
        if (_timer <= 0f) return;

        _elapsed += Time.deltaTime;
        _timer -= Time.deltaTime;

        CheckDeflectProjectiles();

        if (_timer <= 0f && _shieldVfx != null)
            _shieldVfx.SetActive(false);
    }

    private void CheckDeflectProjectiles()
    {
        Vector2 center = _deflectPoint != null ? _deflectPoint.position : transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, _deflectRadius, _enemyProjectileLayer);
        bool deflected = false;

        foreach (var col in hits)
        {
            if (col.TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.linearVelocity = -rb.linearVelocity * 1.5f;
            }

            int playerProjLayer = LayerMask.NameToLayer("PlayerProjectile");
            if (playerProjLayer != -1) col.gameObject.layer = playerProjLayer;

            Vector3 s = col.transform.localScale;
            s.x = -s.x;
            col.transform.localScale = s;
            deflected = true;
        }

        if (deflected && !_deflectedThisCast)
        {
            _deflectedThisCast = true;
            AudioManager.Instance?.PlayParry();
        }
    }
}