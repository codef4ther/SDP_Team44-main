using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuControl : MonoBehaviour
{
    // Menu Actions
    public void onMenuClick()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
        Nuwa.motionReset();
    }

    public void onMovementClick()
    {
        SceneManager.LoadScene("Movement Main", LoadSceneMode.Single);
    }

    public void onDataLoggerClick()
    {
        SceneManager.LoadScene("Data Logger Menu", LoadSceneMode.Single);
    }
}
