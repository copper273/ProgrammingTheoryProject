using UnityEngine;

public class CylinderShape : Shape
{
    public float slideDistance = 2f;

    public override void MoveShape(float dt)
    {
        // Slides left/right with a sine
        Vector3 p = transform.position;
        p.x = Mathf.Sin(Time.time * Speed * Mathf.Deg2Rad) * slideDistance;
        transform.position = p;
    }
}
