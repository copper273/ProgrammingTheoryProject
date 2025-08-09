using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Assign your shape instances in the Inspector")]
    public Shape[] shapes;

    void Update()
    {
        float dt = Time.deltaTime;

        // Call the abstract method — polymorphism chooses the right override
        foreach (var s in shapes)
        {
            if (s == null) continue;
            s.MoveShape(dt);
        }

        // Quick demo controls (not required):
        if (Input.GetKeyDown(KeyCode.C))
        {
            foreach (var s in shapes)
            {
                if (s == null) continue;
                s.ChangeColor(Random.ColorHSV(0f,1f, 0.6f,1f, 0.6f,1f));
            }
        }
        if (Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            foreach (var s in shapes) if (s) s.Speed += 30f;
        }
        if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            foreach (var s in shapes) if (s) s.Speed = Mathf.Max(0f, s.Speed - 30f);
        }
    }
}
