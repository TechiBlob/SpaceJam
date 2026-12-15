using UnityEngine;
using UnityEngine.SceneManagement;
public class dispatch : MonoBehaviour
{
    public void toTitle()
    {
        SceneManager.LoadScene(0);
        healthUIScript.health = 100;
    }
    public void toGame()
    {
        SceneManager.LoadScene(1);
        healthUIScript.health = 100;
    }
    public void quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
