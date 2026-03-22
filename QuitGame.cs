using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class QuitGame : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("QuitGame script is attached and running.");
    }

    public void CloseGame()
    {
        Debug.Log("Closing game...");

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
