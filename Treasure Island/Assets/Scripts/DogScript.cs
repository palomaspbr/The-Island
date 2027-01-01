using UnityEngine;

/// <summary>Moves Shu with the arrows and spins them with Z.</summary>
public class DogScript : MonoBehaviour
{
    public float movSpeed;
    Vector2 velocity;
    Rigidbody2D rb;
    public Animator animator;
    [SerializeField] private SoundEffect spinSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        velocity = Vector2.zero;
        if (GameInput.KeysControlShu)
        {
            velocity.x = Input.GetAxisRaw("Horizontal");
            velocity.y = Input.GetAxisRaw("Vertical");

            if (Input.GetKeyDown(KeyCode.Z)) Spin();
        }

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (velocity == Vector2.zero) return;

        // Without the clamp, walking diagonally is 41% faster than walking straight.
        Vector2 step = Vector2.ClampMagnitude(velocity, 1f) * movSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + step);
    }

    void Spin()
    {
        animator.SetTrigger("Attack");
        spinSound.Play();
    }

    void UpdateAnimation()
    {
        bool isWalking = velocity != Vector2.zero;
        animator.SetBool("Speed", isWalking);
        if (!isWalking) return;

        animator.SetFloat("Horizontal", velocity.x);
        animator.SetFloat("Vertical", velocity.y);
    }
}
