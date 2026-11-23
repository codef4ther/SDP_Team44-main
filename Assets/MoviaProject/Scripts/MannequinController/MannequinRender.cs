using UnityEngine;
using UnityEngine.SceneManagement;

public class MannequinRender : MonoBehaviour
{
  private bool _isLoaded = false;
  // Handles Mannequin Render
  private void Update()
  {
    if (!DataBridge.Instance.isMannequinActive && _isLoaded)
    {
      SceneManager.UnloadSceneAsync("Mannequin_Control");
      _isLoaded = false;
    }
    else if (DataBridge.Instance.isMannequinActive && !_isLoaded)
    {
      SceneManager.LoadScene("Mannequin_Control", LoadSceneMode.Additive);
      _isLoaded = true;
    }
  }
}
