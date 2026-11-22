using System;
using System.Numerics;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

public class Fireball : MonoBehaviour
{
    private Rigidbody2D body;

    [SerializeField] private float fireballSpeed;

    private AudioSource audio_source;
    public AudioClip deflect_clip;

    public float fireballLifetime = 5f;

    public static event Action OnFireballBlocked;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        Destroy(gameObject, fireballLifetime);
        audio_source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        body.linearVelocity = transform.right * fireballSpeed;

    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("forcefield"))
        {
            OnFireballBlocked?.Invoke();
            Debug.Log("Deflected");
            audio_source.PlayOneShot(deflect_clip);
            Vector2 newDir = -transform.right;
            transform.right = newDir;
            transform.position += (UnityEngine.Vector3)(newDir * 0.10f);
            body.linearVelocity = newDir * fireballSpeed;
        }
        else
        {
            Destroy(gameObject);
        }

    }
}
