using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BossController : MonoBehaviour
{
    public GameObject player;
    public float min_distance = 3f;
    public float shield_activate_delay = 1f;
    public float shield_poweron_delay = 0.1f;
    public float attack_start_delay = 2f;
    public float attack_cooldown_delay = 3f;

    public int num_phase_1_attacks = 5;

    public int attack_phase = 0;
    public bool has_been_hit = false;

    public float attack1_speed = 1f;

    public GameObject boss_shield;
    public bool shield_active = false;

    public Light2D attack_flash_light;
    public GameObject attack1;
    public GameObject attack1_prefab;

    public Transform attack2_launch_point;
    public GameObject attack2_prefab;

    private bool started = false;

    private Coroutine attack1Coroutine;
    private bool doingAttack1 = false;

    private Coroutine attack2Coroutine;
    private bool doingAttack2 = false;

    private Coroutine attack3Coroutine;
    private bool doingAttack3 = false;

    public float attack3_double_shot_delay = 0.3f;

    public float attack3_cooldown_delay = 0.7f;


    //BOSS ATTACK 2

    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public Transform spawnPoint3;

    public float attack2_cooldown_delay = 1f;

    public bool boss_active = false;

    private Vector3 startPosition;

    public GameObject bossCanvas;
    public GameObject bossCanvasHelmet1;
    public GameObject bossCanvasHelmet2;
    public GameObject bossCanvasHelmet3;

    public GameObject winScreen;


    private AudioSource audioSource;

    public AudioClip attack1Sound;
    public AudioClip attack2Sound;
    public AudioClip bossGroundPoundedSound;
    public AudioClip bossHitSound;

    public AudioClip fireworkSound;

    public AudioClip endSound;

    public AudioSource bossMusicSource;

    public GameObject bossHitParticleEffect;
    public GameObject bigBossHitParticleEffect;

    private Animator anim;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        boss_shield.SetActive(false);
        // attack_flash_light.intensity = 0;
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();

        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(attack_phase == 0 && !doingAttack1 && shield_active)
        {
            
            attack1Coroutine = StartCoroutine(DoAttack1());
        }
        else if(attack_phase == 1 && !doingAttack2 && shield_active)
        {
            attack2Coroutine = StartCoroutine(DoAttack2());
        }
        else if(attack_phase == 2 && !doingAttack3 && shield_active)
        {
            attack3Coroutine = StartCoroutine(DoAttack3());
        }

    }

    public void SpawnBoss()
    {
        if (started) return;

        started = true;
        boss_active = true;
        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Rigidbody2D>().gravityScale = 4;
        bossCanvas.SetActive(true);
        bossCanvasHelmet1.SetActive(true);
        bossCanvasHelmet2.SetActive(true);
        bossCanvasHelmet3.SetActive(true);
        StartCoroutine(ActivateShield());
        attack1Coroutine = StartCoroutine(DoAttack1());
    }

    public void Hit()
    {
        has_been_hit = true;
        audioSource.PlayOneShot(bossHitSound);
        audioSource.PlayOneShot(bossGroundPoundedSound);
        StartCoroutine(ActivateShield());
        attack_phase++;
        if (attack_phase == 1) attack2Coroutine = StartCoroutine(DoAttack2(1f));
        if (attack_phase == 2) attack3Coroutine = StartCoroutine(DoAttack3());
        if (attack_phase > 2){ WinGame();}
    }

    public void ShieldHit()
    {
        Debug.Log("Shield Hit");
        anim.SetTrigger("Hit");
        shield_active = false;
        anim.ResetTrigger("Ready");
        audioSource.PlayOneShot(attack1Sound);
        StartCoroutine(DeactivateShield());
        if(attack_phase == 0)
        {
            StopCoroutine(attack1Coroutine);
            attack1Coroutine = null;
            doingAttack1 = false;
        }
        else if(attack_phase == 1)
        {
            StopCoroutine(attack2Coroutine);
            attack2Coroutine = null;
            doingAttack2 = false;
        }
        else if(attack_phase == 2)
        {
            StopCoroutine(attack3Coroutine);
            attack3Coroutine = null;
            doingAttack3 = false;
        }
    }

    IEnumerator ActivateShield()
    {
        yield return new WaitForSeconds(shield_activate_delay);
        anim.SetTrigger("Ready");
        boss_shield.SetActive(true);
        boss_shield.transform.localScale = new Vector2(0.0f, 0.0f);

        for (int i = 1; i <= 44; i++) // scale to 1.1
        {
            boss_shield.transform.localScale = new Vector2(0.5f * i, 0.5f * i);
            yield return new WaitForSeconds(shield_poweron_delay);
        }
        shield_active = true;
    }

    IEnumerator DeactivateShield()
    {
        for (int i = 11; i >= 0; i--) // scale to 1.1
        {
            boss_shield.transform.localScale = new Vector2(0.1f * i, 0.1f * i);
            yield return new WaitForSeconds(shield_poweron_delay);
        }

        boss_shield.SetActive(false);
        
    }

    IEnumerator DoAttack2(float delay_increase = 0f)
    {

        doingAttack2 = true;
        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(attack_start_delay + delay_increase);

        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2 = Instantiate(attack2_prefab, spawnPoint1.position, spawnPoint1.rotation);
        
        yield return new WaitForSeconds(attack2_cooldown_delay);

        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_2 = Instantiate(attack2_prefab, spawnPoint2.position, spawnPoint2.rotation);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_3 = Instantiate(attack2_prefab, spawnPoint1.position, spawnPoint1.rotation);

        yield return new WaitForSeconds(attack2_cooldown_delay);

        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_4 = Instantiate(attack2_prefab, spawnPoint3.position, spawnPoint3.rotation);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_5 = Instantiate(attack2_prefab, spawnPoint2.position, spawnPoint2.rotation);

        yield return new WaitForSeconds(attack2_cooldown_delay);

        //6767676767676767
        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_6 = Instantiate(attack2_prefab, spawnPoint1.position, spawnPoint1.rotation);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_7 = Instantiate(attack2_prefab, spawnPoint2.position, spawnPoint2.rotation);

        yield return new WaitForSeconds(attack2_cooldown_delay);

        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack1Sound);
        GameObject attack1_2 = Instantiate(attack1_prefab, attack2_launch_point.position, attack2_launch_point.rotation);
        attack1_2.GetComponent<Rigidbody2D>().linearVelocity = Vector2.left * attack1_speed * 0.3f;


        float max_wait_time = 4.0f;
        float elapsed_time = 0.0f;
        while (elapsed_time < max_wait_time && attack1_2 != null)
        {
            elapsed_time += Time.deltaTime;
            yield return null;
        }

        if(attack1_2 != null)
        {
            Destroy(attack1_2);
        }

        doingAttack2 = false;

    }

    IEnumerator DoAttack3(float delay_increase = 0f)
    {
        doingAttack3 = true;
        yield return new WaitForSeconds(attack_start_delay + delay_increase);

        //First attack

        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2 = Instantiate(attack2_prefab, spawnPoint1.position + Vector3.left * 2.0f, spawnPoint1.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_2 = Instantiate(attack2_prefab, spawnPoint1.position, spawnPoint1.rotation);

        yield return new WaitForSeconds(attack3_cooldown_delay);

        //Second attack
        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_3 = Instantiate(attack2_prefab, spawnPoint2.position + Vector3.left * 2.0f, spawnPoint2.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_4 = Instantiate(attack2_prefab, spawnPoint2.position, spawnPoint2.rotation);

        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_5 = Instantiate(attack2_prefab, spawnPoint1.position + Vector3.left * 2.0f, spawnPoint1.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_6 = Instantiate(attack2_prefab, spawnPoint1.position, spawnPoint1.rotation);


        yield return new WaitForSeconds(attack3_cooldown_delay);

        //Third attack
        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_7 = Instantiate(attack2_prefab, spawnPoint3.position + Vector3.left * 2.0f, spawnPoint3.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_8 = Instantiate(attack2_prefab, spawnPoint3.position, spawnPoint3.rotation);

        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_9 = Instantiate(attack2_prefab, spawnPoint2.position + Vector3.left * 2.0f, spawnPoint2.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_10 = Instantiate(attack2_prefab, spawnPoint2.position, spawnPoint2.rotation);

        yield return new WaitForSeconds(attack3_cooldown_delay);

        //Fourth attack
        anim.SetTrigger("Attack");
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_11 = Instantiate(attack2_prefab, spawnPoint1.position + Vector3.left * 2.0f, spawnPoint1.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_12 = Instantiate(attack2_prefab, spawnPoint1.position, spawnPoint1.rotation);

        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_13 = Instantiate(attack2_prefab, spawnPoint2.position + Vector3.left * 2.0f, spawnPoint2.rotation);
        yield return new WaitForSeconds(attack3_double_shot_delay);
        audioSource.PlayOneShot(attack2Sound);
        GameObject attack2_14 = Instantiate(attack2_prefab, spawnPoint2.position, spawnPoint2.rotation);

        yield return new WaitForSeconds(attack3_cooldown_delay + 1f);

        audioSource.PlayOneShot(attack1Sound);
        GameObject attack1_2 = Instantiate(attack1_prefab, attack2_launch_point.position, attack2_launch_point.rotation);
        attack1_2.GetComponent<Rigidbody2D>().linearVelocity = Vector2.left * attack1_speed * 0.3f;

        float max_wait_time = 5.0f;
        float elapsed_time = 0.0f;
        while (elapsed_time < max_wait_time && attack1_2 != null)
        {
            elapsed_time += Time.deltaTime;
            yield return null;
        }

        if (attack1_2 != null)
        {
            Destroy(attack1_2);
        }

        doingAttack3 = false;
    }

    IEnumerator DoAttack1()
    {
        
        boss_active = true;
        doingAttack1 = true;
        yield return new WaitForSeconds(attack_start_delay);

        for (int i = 0; i < num_phase_1_attacks; i++)
        {
            anim.SetTrigger("Attack");
            GameObject attack1 = Instantiate(attack1_prefab, attack2_launch_point.position, attack2_launch_point.rotation);
            audioSource.PlayOneShot(attack1Sound);
            attack1.GetComponent<Rigidbody2D>().linearVelocity = Vector2.left * attack1_speed;
            yield return new WaitForSeconds(attack_cooldown_delay);
        }

        doingAttack1 = false;
    }

    void LaunchAttack1(bool deactivate_shield)
    {
        Debug.Log("Boss attack");
        StartCoroutine(MakeFlash(deactivate_shield));
        DoAttack1();
    }

    IEnumerator MakeFlash(bool deactivate_shield)
    {
        float x = attack1.transform.position.x;
        float y = attack1.transform.position.y;

        for (int i = 0; i < 20; i++)
        {
            // attack_flash_light.intensity = i * 0.5f;
            yield return new WaitForSeconds(0.02f);
        }

        yield return new WaitForSeconds(0.2f);

        for (int i = 0; i < 20; i++)
        {
            // attack_flash_light.intensity = 10 - i * 0.5f;
            yield return new WaitForSeconds(0.02f);
        }

        // attack1.transform.position = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y - 2);
        // attack1.SetActive(true);
        // Vector2 velocity = attack1_speed * (player.transform.position - attack1.transform.position).normalized;
        // attack1.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(velocity.x, Math.Max(0, velocity.y));

        yield return new WaitForSeconds(2f);

        // attack1.SetActive(false);
        // attack1.transform.position = new Vector2(x, attack1.transform.position.y);

    }

    IEnumerator RelaunchAttack1()
    {
        yield return new WaitForSeconds(3);

        if (attack_phase == 0 && !has_been_hit)
        {
            StartCoroutine(ActivateShield());
            StartCoroutine(DoAttack1());
        }
    }

    public void ResetBoss()
    {
        StopAllCoroutines();

        started = false;
        boss_active = false;
        attack_phase = 0;
        has_been_hit = false;
        shield_active = false;

        doingAttack1 = false;
        doingAttack2 = false;
        doingAttack3 = false;
        attack1Coroutine = null;
        attack2Coroutine = null;
        attack3Coroutine = null;

        boss_shield.SetActive(false);
        // attack_flash_light.intensity = 0;
        GetComponent<SpriteRenderer>().enabled = false;
        anim.ResetTrigger("Attack");
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
        transform.position = startPosition;
    }

    void WinGame()
    {
        
        StopAllCoroutines();
        StartCoroutine(EndingExplosion());
    }

    IEnumerator EndingExplosion()
    {
        yield return new WaitForSeconds(0.3f);


        for(int i = 0; i < 10; i++)
        {

            Vector3 next_pos = Camera.main.ViewportToWorldPoint(new Vector3(UnityEngine.Random.Range(0.1f, 0.9f), UnityEngine.Random.Range(0.1f, 0.9f)));
            next_pos.z = transform.position.z;
            Instantiate(bossHitParticleEffect, next_pos, Quaternion.identity);
            audioSource.PlayOneShot(fireworkSound);

            yield return new WaitForSeconds(0.3f);
        }

        Vector3 center_pos_big = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f));
        center_pos_big.z = transform.position.z;
        Instantiate(bigBossHitParticleEffect, center_pos_big, Quaternion.identity);

        yield return new WaitForSeconds(1.0f);

        boss_active = false;
        shield_active = false;
        boss_shield.SetActive(false);
        bossCanvas.SetActive(false);

        winScreen.SetActive(true);
        bossMusicSource.Stop();
        audioSource.PlayOneShot(endSound);
        
        Time.timeScale = 0f; // Pause the game
    }

}
