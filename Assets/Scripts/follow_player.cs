using UnityEngine;
using System.Collections;

public class follow_player : MonoBehaviour
{
    public Transform player;
    public Transform boss;
    public Vector3 player_offset;
    public Vector3 boss_offset;

    public bool follow_boss = false;

    public float smoothSpeed = 0.125f;

    private Camera camera;
    private float zoomVelocity;

    public float defautltZoom = 8f;
    public float bossZoom = 10f;
    public float tutorialZoom = 4f;
    public float zoomSmoothSpeed = 0.125f;

    public float bossViewportX = 0.85f;

    private float targetZoom;

    public Vector3 tutorial_offset;
    private bool isTutorialActive = false;

    private Vector3 shakeOffset = Vector3.zero;

    public BackgroundAudioPlayer backgroundAudioPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GetComponent<Camera>();
        targetZoom = defautltZoom;
    }

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 120;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 target_pos = transform.position;

            if (follow_boss && boss != null)
            {
                targetZoom = bossZoom;
                float halfWidth = camera.orthographicSize * camera.aspect;
                float offsetX = (0.5f - bossViewportX) * 2f * halfWidth;
                camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothSpeed);
                target_pos = new Vector3(boss.position.x + offsetX, boss.position.y + boss_offset.y, -10);
            }
            else
            {
                Vector3 offset = isTutorialActive ? tutorial_offset : player_offset;
                camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothSpeed);
                target_pos = new Vector3(player.position.x + offset.x, player.position.y + offset.y, -10);
            }

            Vector3 smoothedPosition = Vector3.Lerp(transform.position, target_pos, smoothSpeed);

            transform.position = smoothedPosition + shakeOffset;
        }
    }

    public void ZoomOntoPlayer()
    {
        follow_boss = false;
        targetZoom = tutorialZoom;
        camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothSpeed);
        isTutorialActive = true;
    }

    public void ResetPlayerZoom()
    {
        follow_boss = false;
        targetZoom = defautltZoom;
        camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothSpeed);
        isTutorialActive = false;
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        float elapsed = 0f;
        backgroundAudioPlayer.PlayGroundShakeSound();

        while(elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            shakeOffset = new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }

    public void resetShake()
    {
        shakeOffset = Vector3.zero;
    }

}


