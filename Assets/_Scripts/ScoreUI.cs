using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class ScoreUI : MonoBehaviour
{
    private TMP_Text text;
    private string format;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        format = text.text;
    }

    private void Start()
    {
        GM.Instance.OnScoreChanged += UpdateText;
        UpdateText(GM.Instance.Score);
    }

    private void OnDestroy()
    {
        if (GM.Instance != null)
            GM.Instance.OnScoreChanged -= UpdateText;
    }

    private void UpdateText(int score) =>
        text.text = string.Format(format, score);
}