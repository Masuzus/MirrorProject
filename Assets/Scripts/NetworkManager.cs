using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    [Header("Network Settings")]
    public bool isMultiplayer = false;
    public string networkAddress = "localhost";
    public int maxConnections = 4;
    
    public static NetworkManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (isMultiplayer)
        {
            Debug.Log("Multiplayer mode enabled. Install Mirror package for full networking.");
        }
    }
    
    public void StartHost()
    {
        if (isMultiplayer)
        {
            Debug.Log("Starting host... (requires Mirror package)");
        }
    }
    
    public void StartClient()
    {
        if (isMultiplayer)
        {
            Debug.Log("Starting client... (requires Mirror package)");
        }
    }
    
    public void StopServer()
    {
        if (isMultiplayer)
        {
            Debug.Log("Stopping server... (requires Mirror package)");
        }
    }
}