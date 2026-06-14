using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class CarController : MonoBehaviour
{
    [Header("Driving")]
    [SerializeField] float acceleration = 5f;
    [SerializeField] float deceleration = 5f;
    [SerializeField] float maxSpeed = 6f;
    [SerializeField] float turnSpeed = 200f;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip bumpClip;

    Rigidbody2D rb;
    Vector2 moveInput;
    float currentSpeed;
    float oilEffectEndsAt;
    float oilSpeedMultiplier = 1f;
    float oilControlMultiplier = 1f;
    bool drivingEnabled = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        if (Time.time >= oilEffectEndsAt)
        {
            oilSpeedMultiplier = 1f;
            oilControlMultiplier = 1f;
        }

        if (!drivingEnabled)
        {
            moveInput = Vector2.zero;
        }

        float moveAmount = moveInput.y;
        if (moveAmount != 0)
        {
            currentSpeed += moveAmount * acceleration * Time.fixedDeltaTime;
            currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed * oilSpeedMultiplier, maxSpeed * oilSpeedMultiplier);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.fixedDeltaTime);
        }

        float turnAmount = -moveInput.x * turnSpeed * oilControlMultiplier * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation + turnAmount);

        rb.linearVelocity = transform.up * currentSpeed;
    }

    public void ApplyOilEffect(float duration, float speedMultiplier, float controlMultiplier)
    {
        oilEffectEndsAt = Mathf.Max(oilEffectEndsAt, Time.time + duration);
        oilSpeedMultiplier = Mathf.Clamp(speedMultiplier, 0.25f, 1f);
        oilControlMultiplier = Mathf.Clamp(controlMultiplier, 0.2f, 1f);
        currentSpeed *= 0.75f;
    }

    public void HitObstacle(float retainedSpeed)
    {
        currentSpeed *= Mathf.Clamp01(retainedSpeed);

        if (bumpClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(bumpClip, 0.7f);
        }
    }

    public void SetDrivingEnabled(bool enabled)
    {
        drivingEnabled = enabled;
        if (!enabled)
        {
            moveInput = Vector2.zero;
        }
    }
}
