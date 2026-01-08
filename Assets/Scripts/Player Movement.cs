using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // --- تعريف المكونات ---
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    
    // --- إعدادات الصوت ---
    [Header("Sound Effects")]
    public AudioSource playerAudioSource; 
    public AudioClip jumpSound;           
    public AudioClip deathSound;          

    // --- متغيرات الحالة (ميت/على الأرض/الموقع) ---
    private bool grounded;
    private bool isDead = false;
    private Vector2 startPos;

    // --- أرقام السرعة والقفز ---
    [Header("Movement Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float deathDelay = 1.0f;

    private void Awake()
    {
        // ربط المتغيرات بمكونات اللاعب
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (playerAudioSource == null)
            playerAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        // حفظ نقطة البداية للعودة إليها عند الموت
        startPos = transform.position;
    }

    private void Update()
    {
        // 1. إذا كان اللاعب ميتاً، لا تفعل شيئاً
        if (isDead) return;

        // 2. حساب الحركة الأفقية
        float horizontalInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);

        // 3. تدوير وجه اللاعب يمين/يسار
        if (horizontalInput > 0.01f) spriteRenderer.flipX = false;
        else if (horizontalInput < -0.01f) spriteRenderer.flipX = true;

        // 4. القفز عند ضغط المسافة
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            Jump();
        }

        // 5. إرسال حالة الحركة للأنيميتر
        animator.SetBool("run", horizontalInput != 0);
        animator.SetBool("grounded", grounded);
    }

    private void Jump()
    {
        // تطبيق قوة القفز
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        animator.SetTrigger("jump");
        grounded = false;

        // تشغيل صوت القفز
        if (playerAudioSource != null && jumpSound != null)
        {
            playerAudioSource.PlayOneShot(jumpSound);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // التأكد من أن اللاعب يلمس الأرض
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // التأكد من أن اللاعب لمس الفخ
        if (collision.CompareTag("Trap") && !isDead) 
        {
            StartCoroutine(DieSequence());
        }
    }

    // تسلسل عملية الموت
    IEnumerator DieSequence()
    {
        isDead = true;
        
        // 1. إيقاف الحركة والفيزياء
        body.linearVelocity = Vector2.zero;
        body.simulated = false;

        // 2. تشغيل صوت الموت
        if (playerAudioSource != null && deathSound != null)
        {
            playerAudioSource.PlayOneShot(deathSound);
        }

        // 3. تشغيل أنيميشن الموت والانتظار
        animator.SetTrigger("Die");
        yield return new WaitForSeconds(deathDelay);

        // 4. إعادة اللاعب لنقطة البداية وتصفير الحالة
        transform.position = startPos;
        body.simulated = true;
        body.linearVelocity = Vector2.zero;
        animator.Play("Idle");
        isDead = false;
    }
}