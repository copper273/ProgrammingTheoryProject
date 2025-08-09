using UnityEngine;

public class CubeShape : Shape
{
    public override void MoveShape(float dt)
    {
        // Rotates around Y
        transform.Rotate(Vector3.up * Speed * dt, Space.World);
    }
}
