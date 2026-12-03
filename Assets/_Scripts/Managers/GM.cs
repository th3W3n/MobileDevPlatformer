using System;
using UnityEngine;

public class GM : MonoBehaviour
{
    public static GM Instance { get; private set; }

    public SoundManager SoundManager { get; private set; }
    public SceneManager SceneManager { get; private set; }
    public int HighScore { get; set; }
    private int score;
    public int Score
    {
        get => score;
        set
        {
            score = value;
            OnScoreChanged?.Invoke(score);
        }
    }

    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SoundManager = GetComponentInChildren<SoundManager>();
        SceneManager = GetComponentInChildren<SceneManager>();
        Score = 0;
    }
}
