using UnityEngine;
using System.Collections;

public class DungeonManager : MonoBehaviour
{
    public FireballLauncher[] fireballLaunchers;

    private bool activated = false;

    public float activeFireRate = 0.5f;
    public float barrageDuration = 5f;
    public float breakDuration = 10f;

    public follow_player cameraFollow;
    public float shakeDuration = 1.0f;
    public float shakeMagnitude = 0.25f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(!activated && other.CompareTag("Player"))
        {
            activated = true;
           StartCoroutine(ActivateFireballLaunchers());
        }
        
    }

    IEnumerator ActivateFireballLaunchers()
    {
        while (true)
        {

            yield return StartCoroutine(cameraFollow.Shake(shakeDuration, shakeMagnitude));

            foreach(FireballLauncher launcher in fireballLaunchers)
            {
                launcher.fireRate = activeFireRate;
                launcher.nextFireTime = Time.time;
            }

            yield return new WaitForSeconds(barrageDuration);

            foreach(FireballLauncher launcher in fireballLaunchers)
            {
                launcher.fireRate = 9999999f;
                launcher.nextFireTime = Time.time + 9999999f;
            }

            yield return new WaitForSeconds(breakDuration);        
        }
    }

    public void DeactivateFireballLaunchers()
    {
        StopAllCoroutines();

        cameraFollow.resetShake();

        foreach(FireballLauncher launcher in fireballLaunchers)
        {
            launcher.fireRate = 9999999f;
            launcher.nextFireTime = Time.time + 9999999f;
        }

        activated = false;
    }
}
