using UnityEngine;

public class SphereShape : Shape
{
    public float bounceHeight = 1f;

    public override void MoveShape(float dt)
    {
        // Bounces up/down with a sine
        Vector3 p = transform.position;
        p.y = Mathf.Sin(Time.time * Speed * Mathf.Deg2Rad) * bounceHeight;
        transform.position = p;
    }
}
