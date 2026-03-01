using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class Movements : MonoBehaviour
{   
    [Header("General Variables")]
    public int coins;
    public int health = 100;
    public float jumpforce = 10f;
    public float speed = 5f;
    public float groundcheckradius = 0.2f;
    public int maxjumps = 1;
    public int jumps = 0;
    private bool isGrounded;
    public int starterCoins = 0;
    private bool onOneWay;
    public float droplevel = 1.5f;
    public bool hasGun = false;
    public bool isFirstLevel = false;
    public bool HasPowerUp = false;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public GameObject gunSprite;
    public float fireRate;
    public int MaxBullets = 3;
    private int CurrentBullets = 0;
    private float fireTimer;

    [Header("Classes")]
    private SpriteRenderer sr;
    public Rigidbody2D rb;
    private Animator anim;
    public Image healthimage;
    public TextMeshProUGUI cointext;
    public GameObject WinUi, MenuUI, LoseUI, PHISH;
    public LayerMask groundlayer;
    public Transform groundcheck;
    private AudioSource audioSource, backgroundAudioSource;
    public AudioClip jumpClip, collectClip, Hurtclip, extraJumpsClip, DeathClip, PowerCollectClip, BackgroundSound, ReloadGun, ShotGun;

    void Start()
    {
        CurrentBullets = MaxBullets;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        
        AudioSource[] audioSources = GetComponents<AudioSource>();
        if (audioSources.Length > 0) audioSource = audioSources[0];
        if (audioSources.Length > 1) backgroundAudioSource = audioSources[1];
        else backgroundAudioSource = gameObject.AddComponent<AudioSource>();
        
        rb.freezeRotation = true;
        
        coins = PlayerPrefs.GetInt("SavedCoins", 0);
        if (!HasPowerUp) // Only load from PlayerPrefs if not already set in Inspector
            HasPowerUp = PlayerPrefs.GetInt("HasPowerUp", 0) == 1;
        if(HasPowerUp) maxjumps = 2;
        if (isFirstLevel)
        {
            hasGun = false;
            HasPowerUp = false;
            maxjumps = 1;
            PlayerPrefs.SetInt("HasGun", 0);
            PlayerPrefs.SetInt("HasPowerUp", 0);
            PlayerPrefs.Save();
        }
        else
        {
            hasGun = PlayerPrefs.GetInt("HasGun", 0) == 1;
        }

        if (gunSprite != null)
            gunSprite.SetActive(hasGun);

        backgroundAudioSource.clip = BackgroundSound;
        backgroundAudioSource.loop = true;
        backgroundAudioSource.Play();
    }

    private void Update()
    {
        if(HasPowerUp) PHISH.SetActive(true);
        float Inputmovement = Input.GetAxis("Horizontal");
        if (Inputmovement < 0)
        {
            transform.localScale = new Vector2(-1, 1);
        }
        else if (Inputmovement > 0)
        {
            transform.localScale = new Vector2(1, 1);
        }
        
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && jumps < maxjumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpforce);
            if (jumps == 1 && isGrounded) PlaySFX(jumpClip);
            else PlaySFX(extraJumpsClip);
            jumps++;
        }

        if (rb.transform.position.y < -10f) StartCoroutine(die());
        healthimage.fillAmount = health / 100f;
        cointext.text = coins.ToString();
        if (health <= 0) StartCoroutine(die()); 

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            MenuUI.SetActive(true);
            Time.timeScale = 0;
        }
        if (Input.GetKeyDown(KeyCode.S) && onOneWay)
        {
            onOneWay = false;
            rb.position += Vector2.down * droplevel;
        }

        if (hasGun) gunSprite.SetActive(true);
        if(CurrentBullets > 0 && hasGun) HandleShooting();
    }

    private void FixedUpdate()
    {
        float Inputmovement = Input.GetAxis("Horizontal");
        isGrounded = Physics2D.OverlapCircle(groundcheck.position, groundcheckradius, groundlayer);

        if (isGrounded && rb.linearVelocityY < 0) jumps = 0;
        SetAnimation(Inputmovement);

        rb.AddForce(new Vector2(Inputmovement * speed * 50, 0f), ForceMode2D.Force);

        rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocityX, -speed,speed),rb.linearVelocityY);
    }

    private void SetAnimation(float inputmove){
        if(isGrounded) {
            if (inputmove == 0) anim.Play("Player_Idle");
            else anim.Play("Player_Run");
        }
        else {
            if(rb.linearVelocityY > 0) anim.Play("Player_Jump");
            else anim.Play("Player_Fall");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Spike")
        {
            PlaySFX(Hurtclip);
            StartCoroutine(DamagePlayer());
        }
        if (collision.gameObject.tag == "OneWay")
        {
            onOneWay = true;
        }
        if (collision.gameObject.tag == "Falling")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Collect_Gold")
        {
            coins += 5;
            PlaySFX(collectClip);
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "Collect_Silver")
        {
            coins += 2;
            PlaySFX(collectClip);
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "Collect_Bronze")
        {
            coins++;
            PlaySFX(collectClip);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "Finish")
        {
            Time.timeScale = 0f;
            WinUi.SetActive(true);
        }
        if (collision.gameObject.tag == "Secret")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Secret");
        }
        if (collision.gameObject.tag == "PowerUp")
        {
            HasPowerUp = true;
            maxjumps = 2;
            PlaySFX(PowerCollectClip,0.2f);
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "Gun")
        {
            hasGun = true;
            if (gunSprite != null)
                gunSprite.SetActive(true);
            PlaySFX(ReloadGun);
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "Ammo")
        {
            CurrentBullets = MaxBullets;
            PlaySFX(ReloadGun);
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "BadEnding")
        {
            Time.timeScale = 0f;
            LoseUI.SetActive(true);
        }
    }

    private System.Collections.IEnumerator DamagePlayer()
    {
        health -= 25;
        rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpforce);
        sr.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        sr.color = Color.white;
    }

    private System.Collections.IEnumerator die()
    {
        Time.timeScale = 0;
        if(!audioSource.isPlaying) PlaySFX(DeathClip, 1f);
        yield return new WaitForSecondsRealtime(DeathClip.length);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    private void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.PlayOneShot(audioClip);
    }

    public void SavedVars()
    {
        PlayerPrefs.SetInt("HasPowerUp", HasPowerUp ? 1 : 0);
        PlayerPrefs.SetInt("HasGun", hasGun ? 1 : 0);
        PlayerPrefs.SetInt("SavedCoins", coins);
        PlayerPrefs.Save();
    }

    private void HandleShooting()
    {
        fireTimer -= Time.deltaTime;
        if((Input.GetMouseButton(0) || Input.GetKeyDown(KeyCode.Space)) && fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireRate;
            CurrentBullets--;
            PlaySFX(ShotGun);
        }
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Bullet bulletScript = bullet.GetComponent<Bullet>();

        Vector2 dir = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        bulletScript.SetDirection2D(dir);
    }
}