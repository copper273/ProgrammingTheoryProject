using UnityEngine;

public abstract class Shape : MonoBehaviour
{
    [SerializeField] private float _speed = 90f;      // encapsulated
    [SerializeField] private Color _color = Color.white; // encapsulated
    private Renderer _renderer;

    protected virtual void Awake()
    {
        _renderer = GetComponent<Renderer>();
        ApplyColor(_color);
    }

    // ENCAPSULATION with guarded getters/setters (properties)
    public float Speed
    {
        get => _speed;
        set => _speed = Mathf.Max(0f, value); // no negative speeds
    }

    public Color ShapeColor
    {
        get => _color;
        set { _color = value; ApplyColor(_color); }
    }

    // ABSTRACTION: high-level API the game uses;
    // children hide the movement details behind this
    public abstract void MoveShape(float dt);

    // ABSTRACTION (+ overloading to show polymorphism by method signature):
    public void ChangeColor(Color c) => ShapeColor = c;
    public void ChangeColor(float r, float g, float b, float a = 1f) => ShapeColor = new Color(r, g, b, a);

    protected void ApplyColor(Color c)
    {
        if (_renderer == null) _renderer = GetComponent<Renderer>();
        if (_renderer != null)
        {
            // give this instance its own material so we don't modify shared assets
            if (Application.isPlaying) _renderer.material = new Material(_renderer.material);
            if (_renderer.material.HasProperty("_BaseColor")) _renderer.material.SetColor("_BaseColor", c);
            else if (_renderer.material.HasProperty("_Color")) _renderer.material.SetColor("_Color", c);
        }
    }
}
