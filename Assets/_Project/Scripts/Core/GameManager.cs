using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Victory
    }

    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private PlayerCombat _playerCombat;
    [SerializeField] private PlayerInput _playerInput;

    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public int Score { get; private set; }
    public bool HasKey { get; private set; }
    public Vector3 CurrentRespawnPoint { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<bool> OnKeyChanged;
    public event Action<GameState> OnStateChanged;
    public event Action OnVictory;
    public event Action OnLockedDoorAttempt;

    private const string RestartActionName = "RestartLevel";

    private InputAction _restartAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentState = GameState.Playing;
        Score = 0;
        HasKey = false;

        if (_playerHealth == null)
        {
            _playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (_playerHealth != null)
        {
            if (_playerController == null)
            {
                _playerController = _playerHealth.GetComponent<PlayerController>();
            }

            if (_playerCombat == null)
            {
                _playerCombat = _playerHealth.GetComponent<PlayerCombat>();
            }

            if (_playerInput == null)
            {
                _playerInput = _playerHealth.GetComponent<PlayerInput>();
            }

            CurrentRespawnPoint = _playerHealth.transform.position;
        }
    }

    private void Start()
    {
        if (_playerHealth != null)
        {
            CurrentRespawnPoint = _playerHealth.transform.position;
            _playerHealth.SetRespawnPoint(CurrentRespawnPoint);
        }

        SubscribeRestartAction();
    }

    private void OnDestroy()
    {
        if (_restartAction != null)
        {
            _restartAction.performed -= OnRestartPerformed;
            _restartAction = null;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void AddScore(int amount)
    {
        if (amount <= 0 || CurrentState != GameState.Playing)
        {
            return;
        }

        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    public void CollectKey()
    {
        if (HasKey || CurrentState != GameState.Playing)
        {
            return;
        }

        HasKey = true;
        OnKeyChanged?.Invoke(true);
    }

    public void SetCheckpoint(Vector3 position)
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        CurrentRespawnPoint = position;

        if (_playerHealth != null)
        {
            _playerHealth.SetRespawnPoint(position);
        }
    }

    public void NotifyLockedDoorAttempt()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        OnLockedDoorAttempt?.Invoke();
    }

    public void Win()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        CurrentState = GameState.Victory;
        FreezePlayerForVictory();
        StopEnemiesForVictory();
        OnStateChanged?.Invoke(CurrentState);
        OnVictory?.Invoke();
    }

    public void RestartLevel()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.buildIndex >= 0)
        {
            SceneManager.LoadScene(activeScene.buildIndex);
        }
        else
        {
            SceneManager.LoadScene(activeScene.name);
        }
    }

    private void FreezePlayerForVictory()
    {
        if (_playerController != null)
        {
            Rigidbody2D body = _playerController.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }

            _playerController.enabled = false;
        }

        if (_playerCombat != null)
        {
            _playerCombat.enabled = false;
        }
    }

    private void StopEnemiesForVictory()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude);
        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyController enemy = enemies[i];
            if (enemy == null)
            {
                continue;
            }

            Rigidbody2D body = enemy.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                Vector2 velocity = body.linearVelocity;
                velocity.x = 0f;
                body.linearVelocity = velocity;
            }

            enemy.enabled = false;
        }
    }

    private void SubscribeRestartAction()
    {
        if (_restartAction != null || _playerInput == null)
        {
            return;
        }

        if (_playerInput.actions == null)
        {
            Debug.LogWarning("GameManager: PlayerInput chưa có Actions asset.", this);
            return;
        }

        _restartAction = _playerInput.actions.FindAction(RestartActionName, false);
        if (_restartAction == null)
        {
            Debug.LogWarning("GameManager: thiếu action RestartLevel trong PlayerInput actions.", this);
            return;
        }

        _restartAction.performed += OnRestartPerformed;
    }

    private void OnRestartPerformed(InputAction.CallbackContext context)
    {
        RestartLevel();
    }
}
