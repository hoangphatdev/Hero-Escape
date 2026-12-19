using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform _camera;
    [SerializeField] private float _parallaxFactor = 0.3f;

    private Vector3 _startPosition;

    public float ParallaxFactor => _parallaxFactor;

    private void Awake()
    {
        _startPosition = transform.position;

        if (_camera == null && Camera.main != null)
        {
            _camera = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (_camera == null)
        {
            return;
        }

        transform.position = new Vector3(
            _startPosition.x + _camera.position.x * _parallaxFactor,
            _startPosition.y,
            _startPosition.z);
    }
}
