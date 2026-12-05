using System;
using TMPro;
using UnityEngine;
using System.Collections;
using NUnit.Framework;

public class PlayerController : MonoBehaviour
{
    public BossController boss;
    public follow_player player_follower;

    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.5f;

    [SerializeField] private float groundAcceleration = 60f;
    [SerializeField] private float groundDeceleration = 90f;

    [SerializeField] private float airAcceleration = 20f;
    [SerializeField] private float airDeceleration = 10f;

    [SerializeField] private float airSpeed = 4f;

    [SerializeField] private float maxFallSpeed;

    public AudioClip item_pickup_audio;
    public AudioClip jump_audio;
    public AudioClip land_audio;
    public AudioClip shield_up_audio;
    public AudioClip walking_audio;
    public AudioClip ground_pound;
    private Rigidbody2D body;
    private AudioSource audio_source;
    public AudioSource shield_audio_source;
    private BoxCollider2D playerCollider;

    public AudioSource walking_audio_source;

    [SerializeField] private float jumpForce = 4f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    [SerializeField] private float groundPoundForce = -2f;

    [SerializeField] private GameObject respawnPoint;

    public GameObject forceField;

    public PowerUps powerUps;

    private bool played_land_audio = false;
    [SerializeField] private bool isGrounded = true;
    public bool isGroundPounding = false;

    private int playerLayer;
    private int playerShieldedLayer;

    private Animator anim;
    private SpriteRenderer sr;

    private Transform wallCheck;
    private float wallCheckDistance = 0.2f;

    public float shieldDuaration = 0.5f;

    public bool canMoveHorizontally = true;

    public float groundPoundCooldown = 1.0f;
    private bool canGroundPound = true;

    public int bossLives = 3;

    public GameObject bossCanvasHelmet1;
    public GameObject bossCanvasHelmet2;
    public GameObject bossCanvasHelmet3;


    public AnimationClip baseRunClip;
    public AnimationClip bootsRunClip;
    public AnimationClip armorRunClip;
    public AnimationClip helmetRunClip;

    public AnimationClip baseJumpClip;
    public AnimationClip bootsJumpClip;
    public AnimationClip armorJumpClip;
    public AnimationClip helmetJumpClip;

    public AnimationClip baseFallClip;
    public AnimationClip bootsFallClip;
    public AnimationClip armorFallClip;
    public AnimationClip helmetFallClip;

    public AnimationClip baseLandClip;
    public AnimationClip bootsLandClip;
    public AnimationClip armorLandClip;
    public AnimationClip helmetLandClip;

    public AnimationClip bootsGPClip;
    public AnimationClip armorGPClip;
    public AnimationClip helmetGPClip;

    private AnimatorOverrideController overrideController;


    public GameObject pauseMenu;

    public GameObject bossHitParticleEffect;

    public AnimationClip baseIdle;
    public AnimationClip bootsIdle;
    public AnimationClip armorIdle;
    public AnimationClip helmetIdle;

    public GameObject shieldArmor;
    public GameObject shieldHelmet;

    public AnimationClip shieldGloveClip;
    public AnimationClip shieldHelmetClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCollider = GetComponent<BoxCollider2D>();
        playerLayer = LayerMask.NameToLayer("Player");
        playerShieldedLayer = LayerMask.NameToLayer("PlayerShielded");
        anim = GetComponent<Animator>();
        overrideController = new AnimatorOverrideController(anim.runtimeAnimatorController);
        anim.runtimeAnimatorController = overrideController;
        sr = GetComponent<SpriteRenderer>();
        audio_source = GetComponent<AudioSource>();
        UpdateRunAnimation();
    }

    public void Die()
    {
        GameObject.Find("Main Camera").GetComponent<BackgroundAudioPlayer>().PlayDieSound();
        Debug.Log("Game Over");
        player_follower.follow_boss = false;
        transform.position = respawnPoint.transform.position;

        if (boss.boss_active == true)
        {
            bossLives = 3;
            boss.ResetBoss();
        }
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.P))
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            Time.timeScale = pauseMenu.activeSelf ? 0f : 1f;
        }


        float horizontalInput = canMoveHorizontally ? Input.GetAxisRaw("Horizontal") : 0f;
        if (!isGrounded && isTouchingWall(horizontalInput))
        {
            horizontalInput = 0f;
        }

        float targetSpeed = isGrounded ? horizontalInput * moveSpeed : horizontalInput * airSpeed;
        float acceleration;
        float newXVelocity;
        if (isGrounded)
        {
            if (Math.Abs(horizontalInput) > 0.1f)
            {
                if (!walking_audio_source.isPlaying)
                {
                    walking_audio_source.Play();
                }
            }
            else
            {
                if (walking_audio_source.isPlaying)
                {
                    walking_audio_source.Stop();
                }
            }
            acceleration = Mathf.Abs(targetSpeed) > 0.0f ? groundAcceleration : groundDeceleration;
            newXVelocity = Mathf.MoveTowards(body.linearVelocityX, targetSpeed, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            walking_audio_source.Stop();
            acceleration = Mathf.Abs(airSpeed) > 0.0f ? airAcceleration : airDeceleration;
            newXVelocity = Mathf.MoveTowards(body.linearVelocityX, targetSpeed, acceleration * Time.fixedDeltaTime);
        }


        body.linearVelocity = new Vector2(newXVelocity, body.linearVelocity.y);
        anim.SetFloat("Speed", Mathf.Abs(newXVelocity));
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsGroundPounding", isGroundPounding);

        Vector2 origin = new Vector2(
            playerCollider.bounds.center.x,
            playerCollider.bounds.min.y
        );

        float distance_to_ground = 2.0f;
        RaycastHit2D hit = Physics2D.Raycast(
            origin, Vector2.down,
            distance_to_ground,
            groundLayer
        );

        bool near_ground = hit.collider != null;

        if (newXVelocity > 0)
        {
            sr.flipX = false;
        }
        else if (newXVelocity < 0)
        {
            sr.flipX = true;
        }

        if (body.linearVelocityY < 0)
        {
            body.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (body.linearVelocityY > 0 && !Input.GetButton("Jump"))
        {
            body.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            audio_source.Stop();
            audio_source.PlayOneShot(jump_audio);
            isGrounded = false;
        }

        if (near_ground && body.linearVelocityY < 0)
        {
            if (!played_land_audio)
            {
                played_land_audio = true;
                audio_source.PlayOneShot(isGroundPounding ? ground_pound : land_audio);
            }
            //anim.SetFloat("yVelocity", 0);
        }
        else anim.SetFloat("yVelocity", body.linearVelocityY);

        if (Input.GetKeyDown(KeyCode.S) && powerUps.hasBoots && !isGrounded && canGroundPound)
        {

            body.linearVelocity = Vector2.down * Physics2D.gravity.y * (groundPoundForce);
            isGroundPounding = true;
            canGroundPound = false;
        }

        if (Input.GetMouseButtonDown(0) && powerUps.hasArmor)
        {
            // gameObject.layer = playerShieldedLayer;
            // forceField.SetActive(true);
            StartCoroutine(CastShield());
        }

        if (Input.GetMouseButtonUp(0))
        {
            // gameObject.layer = playerLayer;
            // forceField.SetActive(false);
        }




    }

    private void FixedUpdate()
    {
        bool groundedNow = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        if (groundedNow)
        {
            if (!isGrounded && body.linearVelocityY <= 0.1f)
            {
                isGrounded = true;
                audio_source.PlayOneShot(isGroundPounding ? ground_pound : land_audio);

            }
        }
        else
        {
            isGrounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ground" && isGroundPounding && body.linearVelocityY <= 0)
        {
            StartCoroutine(StopGroundPounding());
        }

        if (collision.gameObject.tag == "fireball" && !forceField.activeSelf)
        {
            Die();
        }

        if (collision.gameObject.tag == "Attack" && !forceField.activeSelf)
        {
            if (boss.boss_active == true)
            {
                bossLives--;
                UpdateBossCanvas();
                if (bossLives <= 0)
                {
                    Die();
                }
            }
            else
            {
                Die();
            }
        }

        if (collision.gameObject.tag == "enemy")
        {
            Debug.Log("Hit Enemy");
        }

        if (collision.gameObject.tag == "enemy" && collision.gameObject.GetComponentInParent<BossController>().shield_active == false)
        {
            bool on_top = false;



            if (isGroundPounding)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x + (jumpForce * -4f), jumpForce * 3f);
                Debug.Log("Pounded enemy");
                BossController bc = collision.gameObject.GetComponent<BossController>();
                StartCoroutine(StopGroundPounding());
                bc.Hit();
                Instantiate(bossHitParticleEffect, collision.contacts[0].point, Quaternion.identity);

                // if (bc.boss_shield.activeSelf)
                // {
                //     Die();
                // }
                // else
                // {
                //     bc.Hit();
                //     isGrounded = true;
                //     if (!played_land_audio) {
                //         audio_source.PlayOneShot(land_audio);
                //         played_land_audio = true;
                //     }
                // }

            }
        }
        else if (collision.gameObject.tag == "enemy")
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x + (jumpForce * -4f), jumpForce * 3f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "checkpoint")
        {
            Debug.Log("Checkpoint reached");
            respawnPoint = other.gameObject;
        }
        else if (other.gameObject.name == "boss_spawn_point")
        {
            boss.SpawnBoss();

            float relativeX = other.bounds.center.x - transform.position.x;
            bool to_the_left = relativeX < 0f;

            if (to_the_left) player_follower.follow_boss = false;
            else player_follower.follow_boss = true;
        }
        else if (other.gameObject.name == "attack1")
        {
            other.gameObject.SetActive(false);
            Die();
        }
        if (other.gameObject.tag == "saw")
        {
            Die();
        }
    }

    private bool isTouchingWall(float direction)
    {
        if (Mathf.Abs(direction) < 0.01f)
        {
            return false;
        }

        Vector2 rayDirection;
        if (direction > 0)
        {
            rayDirection = Vector2.right;
        }
        else
        {
            rayDirection = Vector2.left;
        }

        RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, wallCheckDistance, groundLayer);
        return hit.collider != null;
    }


    IEnumerator CastShield()
    {

        anim.SetBool("IsShielding", true);
        gameObject.layer = playerShieldedLayer;
        forceField.SetActive(true);
        shield_audio_source.PlayOneShot(shield_up_audio);

        yield return new WaitForSeconds(shieldDuaration);
        gameObject.layer = playerLayer;

        forceField.SetActive(false);
        anim.SetBool("IsShielding", false);




    }


    IEnumerator StopGroundPounding()
    {
        yield return new WaitForSeconds(0.5f);
        isGroundPounding = false;
        yield return new WaitForSeconds(groundPoundCooldown);
        canGroundPound = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }

    public void UpdateBossCanvas()
    {
        if (bossLives == 3)
        {
            bossCanvasHelmet1.SetActive(true);
            bossCanvasHelmet2.SetActive(true);
            bossCanvasHelmet3.SetActive(true);
        }
        else if (bossLives == 2)
        {
            bossCanvasHelmet1.SetActive(true);
            bossCanvasHelmet2.SetActive(true);
            bossCanvasHelmet3.SetActive(false);
        }
        else if (bossLives == 1)
        {
            bossCanvasHelmet1.SetActive(true);
            bossCanvasHelmet2.SetActive(false);
            bossCanvasHelmet3.SetActive(false);
        }
        else if (bossLives <= 0)
        {
            bossCanvasHelmet1.SetActive(false);
            bossCanvasHelmet2.SetActive(false);
            bossCanvasHelmet3.SetActive(false);
        }
    }

    public void UpdateRunAnimation()
    {
        AnimationClip targetClip = baseRunClip;
        AnimationClip targetJumpClip = baseJumpClip;
        AnimationClip targetFallClip = baseFallClip;
        AnimationClip targetLandClip = baseLandClip;
        AnimationClip targetGPClip = bootsGPClip;
        AnimationClip targetIdleClip = baseIdle;
        AnimationClip targetShieldClip = shieldGloveClip;


        if (powerUps.hasHelmet)
        {
            targetClip = helmetRunClip;
            targetJumpClip = helmetJumpClip;
            targetFallClip = helmetFallClip;
            targetLandClip = helmetLandClip;
            targetGPClip = helmetGPClip;
            targetIdleClip = helmetIdle;
            targetShieldClip = shieldHelmetClip;
        }
        else if (powerUps.hasArmor)
        {
            targetClip = armorRunClip;
            targetJumpClip = armorJumpClip;
            targetFallClip = armorFallClip;
            targetLandClip = armorLandClip;
            targetGPClip = armorGPClip;
            targetIdleClip = armorIdle;
        }
        else if (powerUps.hasBoots)
        {
            targetClip = bootsRunClip;
            targetJumpClip = bootsJumpClip;
            targetFallClip = bootsFallClip;
            targetLandClip = bootsLandClip;
            targetGPClip = bootsGPClip;
            targetIdleClip = bootsIdle;

        }

        overrideController[baseRunClip] = targetClip;
        overrideController[baseJumpClip] = targetJumpClip;
        overrideController[baseFallClip] = targetFallClip;
        overrideController[baseLandClip] = targetLandClip;
        overrideController[bootsGPClip] = targetGPClip;
        overrideController[baseIdle] = targetIdleClip;
        overrideController[shieldGloveClip] = targetShieldClip;
    }
}
