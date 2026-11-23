using UnityEngine;

public class ApplicationMain : MonoBehaviour 
{
    void Start()
    {
        // Initialize singletons
        _ = DataBridge.Instance;
        _ = DataLogger.Instance;
    }
}