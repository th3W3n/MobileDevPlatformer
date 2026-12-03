using UnityEngine;
using UScene = UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public void LoadScene(string sceneName) =>
        UScene.SceneManager.LoadScene(sceneName);

    public void LoadNextScene() =>
        UScene.SceneManager.LoadScene(UScene.SceneManager.GetActiveScene().buildIndex + 1);
}