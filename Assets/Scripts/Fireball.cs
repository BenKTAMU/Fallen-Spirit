using System;
using System.Collections;
using System.Numerics;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

public class Fireball : MonoBehaviour
{
    private Rigidbody2D body;

    public float fireballSpeed;

    private AudioSource audio_source;
    public AudioClip deflect_clip;

    public float fireballLifetime = 5f;

    public GameObject explodePrefab;

    public static event Action OnFireballBlocked;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        Destroy(gameObject, fireballLifetime);
        audio_source = GetComponent<AudioSource>();
        body.linearVelocity = transform.right * fireballSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        //body.linearVelocity = transform.right * fireballSpeed;

    }

    public IEnumerator destroyExplosion(GameObject obj)
    {
        yield return new WaitForSeconds(0.3f);
        Destroy(obj);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("forcefield"))
        {
            OnFireballBlocked?.Invoke();
            Debug.Log("Deflected");
            audio_source.PlayOneShot(deflect_clip);

            Vector2 newDir;
            if (transform.right.y == 0)
            {
                if (transform.position.x > other.transform.position.x)
                    newDir = Vector2.right;
                else newDir = Vector2.left;
            }
            else
            {
                if (transform.position.y > other.transform.position.y)
                    newDir = Vector2.up;
                else newDir = Vector2.down;
            }

            Debug.Log(newDir);

            transform.position += (UnityEngine.Vector3)(newDir * 0.10f);
            float playerVelocity = other.gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude;
            body.linearVelocity = newDir * (fireballSpeed * 2);
        }
        else
        {
            GameObject fire = Instantiate(explodePrefab, gameObject.transform.position, gameObject.transform.rotation);
            Destroy(gameObject);
            StartCoroutine(destroyExplosion(fire));
        }

    }
}
