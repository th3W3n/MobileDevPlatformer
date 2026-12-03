using UnityEngine;

public class MenuUI : MonoBehaviour
{
    [SerializeField] private string mainMenuLevel = "Start";
    [SerializeField] private string firstLevel = "Play1";
    [SerializeField] private GameObject[] panels;

    private void Start()
    {
        if (panels.Length > 0)
            ShowPanel(panels[0]);
    }


    public void ShowPanelBtn(GameObject _panel)
    {
        GM.Instance.SoundManager.PlaySFX(AudioName.BUTTON);
        ShowPanel(_panel);
    }
    public void StartGameBtn()
    {
        GM.Instance.SoundManager.PlaySFX(AudioName.BUTTON);
        GM.Instance.Score = 0;
        GM.Instance.SceneManager.LoadScene(firstLevel);
    }
    public void MainMenuBtn()
    {
        GM.Instance.SoundManager.PlaySFX(AudioName.BUTTON);
        GM.Instance.SceneManager.LoadScene(mainMenuLevel);
    }


    private void ShowPanel(GameObject _panel)
    {
        foreach (var panel in panels)
            panel.SetActive(false);
        _panel.SetActive(true);
    }
}
