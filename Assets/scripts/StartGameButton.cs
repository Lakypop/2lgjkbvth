using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameButton : MonoBehaviour
{
    public void LoadLevelScene()
    {
        SceneManager.LoadScene("forest");
    }
}