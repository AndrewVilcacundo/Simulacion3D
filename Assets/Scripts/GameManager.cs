using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int lives = 3;
    public int score = 0;

    public TMP_Text scoreText;
    public TMP_Text livesText;

    public PacmanMovement pacman;
    public List<GhostMovement> ghosts = new List<GhostMovement>();

    private Vector3 pacmanStartPos;
    private List<Vector3> ghostStartPos = new List<Vector3>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        pacmanStartPos = pacman.transform.position;

        foreach (GhostMovement g in ghosts)
        {
            ghostStartPos.Add(g.transform.position);
        }

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void PlayerHit()
    {
        if (pacman.isPowered) return;

        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        ResetPositions();
    }

    void ResetPositions()
    {
        pacman.ResetPacman(pacmanStartPos);

        for (int i = 0; i < ghosts.Count; i++)
        {
            ghosts[i].ResetGhost(ghostStartPos[i]);
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}
