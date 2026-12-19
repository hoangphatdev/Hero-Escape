using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _flame;
    [SerializeField] private SpriteRenderer _glow;
    [SerializeField] private Light2D _light;
    [SerializeField] private float _flickerSpeed = 8f;
    [SerializeField] private float _scaleAmount = 0.2f;
    [SerializeField] private float _alphaAmount = 0.25f;
    [SerializeField] private float _lightIntensityAmount = 0.2f;

    private Vector3 _flameBaseScale;
    private Vector3 _glowBaseScale;
    private Color _flameBaseColor;
    private Color _glowBaseColor;
    private float _lightBaseIntensity;
    private float _seed;

    private void Awake()
    {
        _seed = Random.value * 100f;

        if (_flame != null)
        {
            _flameBaseScale = _flame.transform.localScale;
            _flameBaseColor = _flame.color;
        }

        if (_glow != null)
        {
            _glowBaseScale = _glow.transform.localScale;
            _glowBaseColor = _glow.color;
        }

        if (_light != null)
        {
            _lightBaseIntensity = _light.intensity;
        }
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(_seed, Time.time * _flickerSpeed) - 0.5f;

        if (_flame != null)
        {
            _flame.transform.localScale = _flameBaseScale * (1f + noise * _scaleAmount);
            Color color = _flameBaseColor;
            color.a = Mathf.Clamp01(_flameBaseColor.a * (1f + noise * _alphaAmount));
            _flame.color = color;
        }

        if (_glow != null)
        {
            _glow.transform.localScale = _glowBaseScale * (1f + noise * _scaleAmount * 1.5f);
            Color color = _glowBaseColor;
            color.a = Mathf.Clamp01(_glowBaseColor.a * (1f + noise * _alphaAmount));
            _glow.color = color;
        }

        if (_light != null)
        {
            _light.intensity = _lightBaseIntensity * (1f + noise * _lightIntensityAmount);
        }
    }
}
