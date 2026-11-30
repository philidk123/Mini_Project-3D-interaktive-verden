using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(5f, 0f, 0f);
    public float speed = 2f;
    public float pauseTime = 1f;                  // pause i hver ende
    [Range(0f, 1f)] public float phaseOffset = 0f; // 0 eller 0.5 til skiftevis

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float travel = moveOffset.magnitude / speed;
        float cycle = 2f * (travel + pauseTime);
        float tm = (Time.time + phaseOffset * cycle) % cycle;

        float t;
        if (tm < travel)                    t = tm / travel;                          // på vej ud
        else if (tm < travel + pauseTime)   t = 1f;                                   // pause ved enden
        else if (tm < 2f * travel + pauseTime) t = 1f - (tm - travel - pauseTime) / travel; // på vej tilbage
        else                                t = 0f;                                   // pause ved start

        transform.position = startPos + moveOffset * Mathf.SmoothStep(0f, 1f, t);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                collision.transform.SetParent(transform);
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(null);
    }
}