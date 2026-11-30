using UnityEngine;

public class PendulumPush : MonoBehaviour
{
    public float pushForce = 15f;
    public float downwardBias = 0.3f;
    public float cooldown = 0.5f;

    Vector3 lastPos;
    Vector3 velocity;
    float nextPushTime;

    void Start()
    {
        lastPos = transform.position;
    }

    void FixedUpdate()
    {
        velocity = (transform.position - lastPos) / Time.fixedDeltaTime;
        lastPos = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (Time.time < nextPushTime) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb == null || !rb.CompareTag("Player")) return;

        Vector3 flat = new Vector3(velocity.x, 0f, velocity.z).normalized;
        Vector3 dir = (flat + Vector3.down * downwardBias).normalized;

        rb.AddForce(dir * pushForce, ForceMode.VelocityChange);
        nextPushTime = Time.time + cooldown;
    }
}