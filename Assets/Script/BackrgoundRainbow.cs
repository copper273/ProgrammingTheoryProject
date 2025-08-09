using UnityEngine;

public class BackgroundRainbow : MonoBehaviour
{
    public Camera cam;
    public float speed = 0.2f; // color cycle speed

    void Start()
    {
        if (cam == null)
            cam = Camera.main;
    }

    void Update()
    {
        // Hue cycles from 0 to 1, loops automatically
        float hue = Mathf.Repeat(Time.time * speed, 1f);
        Color color = Color.HSVToRGB(hue, 1f, 1f); // full saturation & brightness
        cam.backgroundColor = color;
    }
}
