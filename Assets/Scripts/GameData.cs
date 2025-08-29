using UnityEngine;

public class GameData : MonoBehaviour
{

    public static GameData instance;

    public int endCount = 0;
    public int goal = 5;
    public int level = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null) instance = this;
        
    }
}
