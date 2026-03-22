using UnityEngine;

public class GameReset : MonoBehaviour
{
    [SerializeField] private bool resetOnStart = false;

    void Start()
    {
        if (!resetOnStart)
        {
            return;
        }

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
