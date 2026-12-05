using System.Collections;
using UnityEngine;

public class FireballLauncher : MonoBehaviour
{
    public GameObject fireballPrefab;

    public Transform firePoint;

    public float fireRate = 1.5f;

    public float nextFireTime = 0f;

    public float fireballLifetime = 5f;

    public AudioClip fireball_soundeffect;

    public bool isDungeonLauncher = false;

    AudioSource audio_source;

    private Animator animator;

    [SerializeField] private GameObject toDestroy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audio_source = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            animator.Play("launch");
            Shoot();
            nextFireTime = Time.time + fireRate;
            StartCoroutine(IdleAnimation());
        }
    }

    IEnumerator IdleAnimation()
    {
        yield return new WaitForSeconds(0.3f);
        animator.Play("idle");
    }

    void Shoot()
    {
        toDestroy = Instantiate(fireballPrefab, firePoint.position, firePoint.rotation);
        if (isDungeonLauncher)
        {
            toDestroy.GetComponent<Fireball>().fireballSpeed = 15f;
        }
        StartCoroutine(DestroyFireball(toDestroy));
        audio_source.PlayOneShot(fireball_soundeffect);
    }

    IEnumerator DestroyFireball(GameObject toEliminate)
    {
        yield return new WaitForSeconds(fireballLifetime);
        Destroy(toEliminate);
    }
}
