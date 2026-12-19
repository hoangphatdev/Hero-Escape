using UnityEngine;

[DefaultExecutionOrder(1000)]
public class CameraShake : MonoBehaviour
{
    [SerializeField] private float _maxOffset = 0.25f;
    [SerializeField] private float _decaySpeed = 2.2f;

    private float _trauma;

    public static CameraShake Instance { get; private set; }

    public float Trauma => _trauma;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Shake(float amount)
    {
        _trauma = Mathf.Clamp01(_trauma + Mathf.Max(0f, amount));
    }

    private void LateUpdate()
    {
        if (_trauma <= 0f)
        {
            return;
        }

        _trauma = Mathf.Max(0f, _trauma - _decaySpeed * Time.unscaledDeltaTime);

        float strength = _trauma * _trauma;
        Vector2 offset = Random.insideUnitCircle * (_maxOffset * strength);
        transform.position += new Vector3(offset.x, offset.y, 0f);
    }
}
