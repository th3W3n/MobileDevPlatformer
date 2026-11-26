using UnityEngine;
using UScene = UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    private int currentSceneIndex;

    private void Start() => currentSceneIndex = 0;

    public void LoadNextScene()
    {
        currentSceneIndex = currentSceneIndex >= 2 ? 0 : currentSceneIndex + 1;
        UScene.SceneManager.LoadScene(currentSceneIndex);
    }

    public void LoadNextScene(UScene.LoadSceneMode mode)
    {
        currentSceneIndex = currentSceneIndex >= 2 ? 0 : currentSceneIndex + 1;
        UScene.SceneManager.LoadScene(currentSceneIndex, mode);
    }
}