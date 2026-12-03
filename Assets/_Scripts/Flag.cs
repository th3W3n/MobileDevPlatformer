using UnityEngine;

public class Flag : MonoBehaviour
{
    [SerializeField] private bool isFirstFlag;
    [SerializeField] private bool isLastFlag;

    private Animator ac;
    private Collider2D col;

    private void Awake()
    {
        ac = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
    }

    public void SetReached()
    {
        if (!isFirstFlag)
            GM.Instance.SoundManager.PlaySFX(AudioName.FLAG);
        ac.SetBool("isReached", true);
        col.enabled = false;

        if (isLastFlag)
            GM.Instance.SceneManager.LoadNextScene();
    }
}