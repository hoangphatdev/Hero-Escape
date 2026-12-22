using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Paused,
        Victory
    }

    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private PlayerSkillController _playerSkillController;
    [SerializeField] private PlayerInput _playerInput;

    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public bool IsPaused => CurrentState == GameState.Paused;
    public int Score { get; private set; }
    public int DeathCount { get; private set; }
    public bool HasKey { get; private set; }
    public Vector3 CurrentRespawnPoint { get; private set; }
    public float LevelElapsedTime => Time.timeSinceLevelLoad;

    public event Action<int> OnScoreChanged;
    public event Action<bool> OnKeyChanged;
    public event Action<GameState> OnStateChanged;
    public event Action OnVictory;
    public event Action OnLockedDoorAttempt;

    private const string RestartActionName = "RestartLevel";
    private const string PauseActionName = "Pause";
    private const string ReturnToMenuActionName = "ReturnToMenu";

    private InputAction _restartAction;
    private InputAction _pauseAction;
    private InputAction _returnToMenuAction;
    private readonly List<MonoBehaviour> _pausedEnemies = new List<MonoBehaviour>();
    private Coroutine _hitStopRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        CurrentState = GameState.Playing;
        Score = 0;
        DeathCount = 0;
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

            if (_playerSkillController == null)
            {
                _playerSkillController = _playerHealth.GetComponent<PlayerSkillController>();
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
            _playerHealth.OnDied += HandlePlayerDied;
        }

        SubscribeRestartAction();
        SubscribePauseAction();
        SubscribeReturnToMenuAction();
    }

    private void OnDestroy()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnDied -= HandlePlayerDied;
        }

        if (_restartAction != null)
        {
            _restartAction.performed -= OnRestartPerformed;
            _restartAction = null;
        }

        if (_pauseAction != null)
        {
            _pauseAction.performed -= OnPausePerformed;
            _pauseAction = null;
        }

        if (_returnToMenuAction != null)
        {
            _returnToMenuAction.performed -= OnReturnToMenuPerformed;
            _returnToMenuAction = null;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void HandlePlayerDied()
    {
        DeathCount++;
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

    public bool SpendScore(int amount)
    {
        if (amount <= 0 || Score < amount || CurrentState != GameState.Playing)
        {
            return false;
        }

        Score -= amount;
        OnScoreChanged?.Invoke(Score);
        return true;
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

    public void TriggerHitStop(float duration)
    {
        if (CurrentState != GameState.Playing || duration <= 0f)
        {
            return;
        }

        if (_hitStopRoutine != null)
        {
            StopCoroutine(_hitStopRoutine);
        }

        _hitStopRoutine = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);

        if (CurrentState != GameState.Paused)
        {
            Time.timeScale = 1f;
        }

        _hitStopRoutine = null;
    }

    // Dùng khi mở modal (Settings) từ pause menu để Esc chỉ đóng modal, không resume game.
    public void SetPauseInputEnabled(bool inputEnabled)
    {
        if (_pauseAction == null)
        {
            return;
        }

        _pauseAction.performed -= OnPausePerformed;
        if (inputEnabled)
        {
            _pauseAction.performed += OnPausePerformed;
        }
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (CurrentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
        FreezePlayer(PausePlayerMode.Pause);
        FreezeEnemiesForPause();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
        {
            return;
        }

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        UnfreezePlayerForResume();
        UnfreezeEnemiesForResume();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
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
        FreezePlayer(PausePlayerMode.Victory);
    }

    private enum PausePlayerMode
    {
        Victory,
        Pause
    }

    private void FreezePlayer(PausePlayerMode mode)
    {
        if (_playerController != null)
        {
            if (mode == PausePlayerMode.Victory)
            {
                Rigidbody2D body = _playerController.GetComponent<Rigidbody2D>();
                if (body != null)
                {
                    body.linearVelocity = Vector2.zero;
                    body.angularVelocity = 0f;
                }
            }

            _playerController.enabled = false;
        }

        if (_playerSkillController != null)
        {
            _playerSkillController.enabled = false;
        }
    }

    private void UnfreezePlayerForResume()
    {
        if (_playerController != null)
        {
            _playerController.enabled = true;
        }

        if (_playerSkillController != null)
        {
            _playerSkillController.enabled = true;
        }
    }

    private void FreezeEnemiesForPause()
    {
        _pausedEnemies.Clear();

        EnemyController[] orcs = FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude);
        for (int i = 0; i < orcs.Length; i++)
        {
            if (orcs[i] != null && orcs[i].enabled)
            {
                _pausedEnemies.Add(orcs[i]);
                orcs[i].enabled = false;
            }
        }

        SlimeController[] slimes = FindObjectsByType<SlimeController>(FindObjectsInactive.Exclude);
        for (int i = 0; i < slimes.Length; i++)
        {
            if (slimes[i] != null && slimes[i].enabled)
            {
                _pausedEnemies.Add(slimes[i]);
                slimes[i].enabled = false;
            }
        }
    }

    private void UnfreezeEnemiesForResume()
    {
        for (int i = 0; i < _pausedEnemies.Count; i++)
        {
            if (_pausedEnemies[i] != null)
            {
                _pausedEnemies[i].enabled = true;
            }
        }

        _pausedEnemies.Clear();
    }

    private void StopEnemiesForVictory()
    {
        EnemyController[] orcs = FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude);
        for (int i = 0; i < orcs.Length; i++)
        {
            if (orcs[i] == null)
            {
                continue;
            }

            StopEnemyBody(orcs[i].GetComponent<Rigidbody2D>());
            orcs[i].enabled = false;
        }

        SlimeController[] slimes = FindObjectsByType<SlimeController>(FindObjectsInactive.Exclude);
        for (int i = 0; i < slimes.Length; i++)
        {
            if (slimes[i] == null)
            {
                continue;
            }

            StopEnemyBody(slimes[i].GetComponent<Rigidbody2D>());
            slimes[i].enabled = false;
        }
    }

    private static void StopEnemyBody(Rigidbody2D body)
    {
        if (body == null)
        {
            return;
        }

        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.simulated = false;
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

    private void SubscribePauseAction()
    {
        if (_pauseAction != null || _playerInput == null)
        {
            return;
        }

        if (_playerInput.actions == null)
        {
            Debug.LogWarning("GameManager: PlayerInput chưa có Actions asset.", this);
            return;
        }

        _pauseAction = _playerInput.actions.FindAction(PauseActionName, false);
        if (_pauseAction == null)
        {
            Debug.LogWarning("GameManager: thiếu action Pause trong PlayerInput actions.", this);
            return;
        }

        _pauseAction.performed += OnPausePerformed;
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void SubscribeReturnToMenuAction()
    {
        if (_returnToMenuAction != null || _playerInput == null || _playerInput.actions == null)
        {
            return;
        }

        _returnToMenuAction = _playerInput.actions.FindAction(ReturnToMenuActionName, false);
        if (_returnToMenuAction == null)
        {
            Debug.LogWarning("GameManager: thiếu action ReturnToMenu trong PlayerInput actions.", this);
            return;
        }

        _returnToMenuAction.performed += OnReturnToMenuPerformed;
    }

    private void OnReturnToMenuPerformed(InputAction.CallbackContext context)
    {
        if (CurrentState != GameState.Victory)
        {
            return;
        }

        Time.timeScale = 1f;
        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.LoadScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
