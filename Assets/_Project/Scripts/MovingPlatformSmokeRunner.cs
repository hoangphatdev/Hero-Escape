using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Harness tạm cho smoke test M19 Moving platform. Sẽ bị xoá sau khi chạy.
public class MovingPlatformSmokeRunner : MonoBehaviour
{
    private const string ResultPath = "Temp/moving-platform-smoke-result.txt";

    private readonly List<string> _lines = new List<string>();
    private int _passed;
    private int _failed;

    private void Start()
    {
        StartCoroutine(RunAll());
    }

    private IEnumerator RunAll()
    {
        yield return null;

        GameObject pit1 = GameObject.Find("MovingPlatform_Pit1");
        GameObject pit2 = GameObject.Find("MovingPlatform_Pit2");
        Check("Có MovingPlatform_Pit1", pit1 != null);
        Check("Có MovingPlatform_Pit2", pit2 != null);

        if (pit1 == null || pit2 == null)
        {
            Finish();
            yield break;
        }

        MovingPlatform platform1 = pit1.GetComponent<MovingPlatform>();
        Rigidbody2D platformBody = pit1.GetComponent<Rigidbody2D>();
        BoxCollider2D platformCollider = pit1.GetComponent<BoxCollider2D>();
        Check("Pit1 có MovingPlatform", platform1 != null);
        Check("Pit1 là Rigidbody2D Kinematic", platformBody != null && platformBody.bodyType == RigidbodyType2D.Kinematic);
        Check("Pit1 collider không trigger", platformCollider != null && !platformCollider.isTrigger);
        Check("Pit1 ở layer Ground", pit1.layer == LayerMask.NameToLayer("Ground"));

        // Tắt quái để không ảnh hưởng test ride.
        GameObject enemies = GameObject.Find("Enemies");
        if (enemies != null)
        {
            enemies.SetActive(false);
        }

        // 1) Di chuyển ping-pong: x thay đổi một quãng đủ xa, y giữ nguyên.
        float minX = float.PositiveInfinity;
        float maxX = float.NegativeInfinity;
        float startY = pit1.transform.position.y;
        float maxYDelta = 0f;
        float sampleEnd = Time.time + 4f;
        while (Time.time < sampleEnd)
        {
            Vector3 position = pit1.transform.position;
            minX = Mathf.Min(minX, position.x);
            maxX = Mathf.Max(maxX, position.x);
            maxYDelta = Mathf.Max(maxYDelta, Mathf.Abs(position.y - startY));
            yield return new WaitForFixedUpdate();
        }

        Check("Platform di chuyển qua lại", maxX - minX > 1.5f, $"range={maxX - minX:F2}");
        Check("Platform giữ nguyên trục y", maxYDelta < 0.01f, $"maxYDelta={maxYDelta:F3}");

        // 2) Player đứng trên platform ngang được mang theo.
        Rigidbody2D playerBody = FindPlayerBody();
        PlayerController playerController = playerBody != null ? playerBody.GetComponent<PlayerController>() : null;
        Check("Tìm thấy Player", playerBody != null && playerController != null);

        if (playerBody != null)
        {
            yield return RideCheck(pit1, playerBody, playerController, 1.0f);

            // 3) Platform dọc (tạo tạm trong runtime) mang Player lên theo.
            GameObject vertical = CreateVerticalPlatform();
            yield return new WaitForFixedUpdate();
            yield return RideCheck(vertical, playerBody, playerController, 0.6f);
            Destroy(vertical);
        }

        // 4) Pause thì platform đứng yên.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
            Vector3 beforePause = pit1.transform.position;
            yield return new WaitForSecondsRealtime(0.5f);
            Vector3 afterPause = pit1.transform.position;
            Check("Platform dừng khi pause", (afterPause - beforePause).sqrMagnitude < 0.0001f,
                $"delta={(afterPause - beforePause).magnitude:F4}");
            GameManager.Instance.ResumeGame();
        }

        Finish();
    }

    private IEnumerator RideCheck(GameObject platform, Rigidbody2D playerBody, PlayerController playerController, float duration)
    {
        float topY = platform.transform.position.y + platform.transform.lossyScale.y * 0.5f;
        playerBody.position = new Vector2(platform.transform.position.x, topY + 0.75f);
        playerBody.linearVelocity = Vector2.zero;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        Vector3 platformStart = platform.transform.position;
        Vector3 playerStart = (Vector3)playerBody.position;
        yield return new WaitForSeconds(duration);

        Vector3 platformEnd = platform.transform.position;
        Vector3 playerEnd = (Vector3)playerBody.position;
        float platformDeltaX = platformEnd.x - platformStart.x;
        float playerDeltaX = playerEnd.x - playerStart.x;
        float platformDeltaY = platformEnd.y - platformStart.y;
        float playerDeltaY = playerEnd.y - playerStart.y;

        string name = platform.name;
        Check($"{name}: Player đi cùng trục ngang", Mathf.Abs(playerDeltaX - platformDeltaX) < 0.35f,
            $"platformDx={platformDeltaX:F2} playerDx={playerDeltaX:F2}");
        Check($"{name}: Player đi cùng trục dọc", Mathf.Abs(playerDeltaY - platformDeltaY) < 0.35f,
            $"platformDy={platformDeltaY:F2} playerDy={playerDeltaY:F2}");
        Check($"{name}: Player vẫn đứng trên platform", playerController != null && playerController.IsGrounded,
            $"grounded={(playerController != null ? playerController.IsGrounded : false)}");
        Check($"{name}: Khoảng cách ngang không trôi", Mathf.Abs(playerEnd.x - platformEnd.x) < 0.6f,
            $"offset={Mathf.Abs(playerEnd.x - platformEnd.x):F2}");
    }

    private GameObject CreateVerticalPlatform()
    {
        GameObject go = new GameObject("MovingPlatform_TestVertical");
        go.SetActive(false);
        go.layer = LayerMask.NameToLayer("Ground");
        go.transform.position = new Vector3(0f, 5f, 0f);

        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(2f, 0.3f);
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        MovingPlatform moving = go.AddComponent<MovingPlatform>();

        SetPrivateField(moving, "_travelOffset", new Vector2(0f, 1.5f));
        SetPrivateField(moving, "_speed", 1f);
        SetPrivateField(moving, "_waitAtEnds", 0f);
        SetPrivateField(moving, "_passengerLayer", (LayerMask)(1 << LayerMask.NameToLayer("Player")));
        SetPrivateField(moving, "_passengerCheckHeight", 0.15f);

        go.SetActive(true);
        return go;
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field != null)
        {
            field.SetValue(target, value);
        }
    }

    private static Rigidbody2D FindPlayerBody()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        return player != null ? player.GetComponent<Rigidbody2D>() : null;
    }

    private void Check(string name, bool condition, string detail = null)
    {
        if (condition)
        {
            _passed++;
            _lines.Add($"PASS {name}");
        }
        else
        {
            _failed++;
            _lines.Add($"FAIL {name}{(string.IsNullOrEmpty(detail) ? string.Empty : " — " + detail)}");
        }
    }

    private void Finish()
    {
        _lines.Add($"DONE pass={_passed} fail={_failed}");
        Directory.CreateDirectory("Temp");
        File.WriteAllLines(ResultPath, _lines);

#if UNITY_EDITOR
        SessionState.SetBool("HeroEscape.MPSmoke.Finished", true);
        SessionState.SetInt("HeroEscape.MPSmoke.ExitCode", _failed == 0 ? 0 : 1);
        EditorApplication.ExitPlaymode();
#endif
    }
}
