using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ExitDoor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("ExitDoor: không tìm thấy GameManager trong scene.", this);
            return;
        }

        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (GameManager.Instance.HasKey)
        {
            GameManager.Instance.Win();
        }
        else
        {
            GameManager.Instance.NotifyLockedDoorAttempt();
        }
    }
}
