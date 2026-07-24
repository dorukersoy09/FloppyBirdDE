using UnityEngine;

public class DontDestroyManager : MonoBehaviour
{
    public static DontDestroyManager Instance;

    private void Awake()
    {
        /*if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }*/
        DontDestroyOnLoad(gameObject);
        Debug.Log("GameManager is alive");
    }
}