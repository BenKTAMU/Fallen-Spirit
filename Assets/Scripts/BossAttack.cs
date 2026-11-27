using UnityEngine;
using UnityEngine.Rendering.Universal; 

public class BossAttack : MonoBehaviour
{
    private Rigidbody2D body;
    private Collider2D attackCollider;
    private SpriteRenderer sr;
    public Light2D attackLight;

    public GameObject explosionPrefab;

    private int num_boss_deflects = 0;
    private int times_boss_hit = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        attackCollider = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        attackLight = GetComponent<Light2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {

        BossController bossController = other.collider.GetComponentInParent<BossController>();


        if(bossController != null)
        {
            if(bossController.attack_phase == 1)
            {
                num_boss_deflects = 1;
            }
            else if(bossController.attack_phase == 2)
            {
                num_boss_deflects = 2;
            }
        }


        if (other.collider.CompareTag("forcefield"))
        {
            Debug.Log("Deflected");
            Vector2 newDir = -transform.right;
            transform.right = newDir;
            transform.position += (UnityEngine.Vector3)(newDir * 0.10f);

            if(times_boss_hit == num_boss_deflects)
            {
                body.linearVelocity = newDir * other.relativeVelocity.magnitude * 3f;
            }
            else
            {
                body.linearVelocity = newDir * other.relativeVelocity.magnitude * 1.1f;
            }

            attackCollider.excludeLayers = LayerMask.GetMask("PlayerShielded", "Player");
            sr.color = new Color(0.5f, 0f, 0.5f);
            attackLight.enabled = true;

        }
        else
        {
            if (other.collider.CompareTag("enemy") && times_boss_hit == num_boss_deflects) 
            {
                Debug.Log("Hit Boss");
                other.collider.GetComponentInParent<BossController>().ShieldHit();

                if(explosionPrefab != null)
                {
                    Vector2 contactPoint = other.contacts.Length > 0 ? other.contacts[0].point : (Vector2)transform.position;
                    GameObject explosion = Instantiate(explosionPrefab, contactPoint, Quaternion.identity);
                    Destroy(explosion, 0.9f); 
                }
                Destroy(gameObject);
            }
            else if(other.collider.CompareTag("enemy") && times_boss_hit < num_boss_deflects)
            {
                Debug.Log("Deflected");
                Vector2 newDir = -transform.right;
                transform.right = newDir;
                transform.position += (UnityEngine.Vector3)(newDir * 0.10f);
                body.linearVelocity = newDir * other.relativeVelocity.magnitude * 1.2f;
                attackCollider.excludeLayers = LayerMask.GetMask("Boss");
                sr.color = new Color(0.5f, 0f, 0.5f);
                attackLight.enabled = true;
                times_boss_hit++;
            }

            else
            {
                Destroy(gameObject);
            }

        }
        
    }
}
