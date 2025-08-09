using UnityEngine;
using UnityEngine.SceneManagement; // for SceneManager
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Assign your shape instances in the Inspector")]
    public Shape[] shapes;

    [Header("UI References")]
    public Button restartButton; // assign in Inspector

    private bool gameStopped = false;

    void Start()
    {
        if (restartButton != null)
            restartButton.gameObject.SetActive(false); // hide on start
    }

    void Update()
    {
        if (gameStopped) return; // stop updates when stopped

        float dt = Time.deltaTime;

        foreach (var s in shapes)
        {
            if (s == null) continue;
            s.MoveShape(dt);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            RecolorAll();
        }
    }

    public void StopGame()
    {
        gameStopped = true;
        Debug.Log("Game stopped!");

        foreach (var s in shapes)
        {
            if (s == null) continue;
            s.Speed = 0f;
        }

        if (restartButton != null)
            restartButton.gameObject.SetActive(true); // show restart button
    }

    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void RecolorAll()
    {
        foreach (var s in shapes)
        {
            if (!s) continue;
            var c = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.6f, 1f);
            s.ChangeColor(c);
        }
    }
}
