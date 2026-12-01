using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public static int unlockedLevels = 1;
    public static int selectedLevel = 0;
    public static bool guantlet;
    public static bool seenTutorial = false;
    public static int health = 5;
    public static int quickThought = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        } else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
