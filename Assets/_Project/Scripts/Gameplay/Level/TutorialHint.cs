using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TutorialHint : MonoBehaviour
{
    [SerializeField] private string _message = "A/D di chuyển · Space nhảy";
    [SerializeField] private float _duration = 2.5f;

    private bool _shown;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_shown || !other.CompareTag("Player"))
        {
            return;
        }

        _shown = true;

        HUDController hud = FindAnyObjectByType<HUDController>();
        if (hud == null)
        {
            Debug.LogWarning("TutorialHint: không tìm thấy HUDController trong scene.", this);
            return;
        }

        hud.ShowTutorialMessage(_message, _duration);
    }
}
