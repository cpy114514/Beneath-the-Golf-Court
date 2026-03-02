using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName;

    public void LoadScene()
    {
        Time.timeScale = 1f;  // ∑¿÷π‘›Õ£∫Û√ªª÷∏¥
        SceneManager.LoadScene(sceneName);
    }
}