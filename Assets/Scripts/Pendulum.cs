using UnityEngine;

public class Pendulum : MonoBehaviour
{
    public enum SwingDirection { SideToSide, ForwardBack }

    public SwingDirection direction = SwingDirection.SideToSide;
    public float maxAngle = 60f;
    public float speed = 1.5f;
    public float startOffset = 0f;

    void Update()
    {
        float angle = maxAngle * Mathf.Sin(Time.time * speed + startOffset);

        if (direction == SwingDirection.SideToSide)
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        else
            transform.localRotation = Quaternion.Euler(angle, 0f, 0f);
    }
}