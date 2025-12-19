using UnityEngine;
using NativeWebSocket;

public class NetworkManager : MonoBehaviour
{
    WebSocket _websocket;

    async void Start()
    {
        // Replace with your server URL (Local or Cloud)
        _websocket = new WebSocket("ws://localhost:3000");

        _websocket.OnOpen += () => Debug.Log("Connected to Relay Server!");
        
        _websocket.OnMessage += (bytes) =>
        {
            // Convert bytes to string
            var message = System.Text.Encoding.UTF8.GetString(bytes);
            PlayerAction action = JsonUtility.FromJson<PlayerAction>(message);
            
            HandlePlayerInput(action);
        };

        await _websocket.Connect();
    }

    void Update()
    {
        #if !UNITY_WEBGL || UNITY_EDITOR
            _websocket.DispatchMessageQueue();
        #endif
    }

    void HandlePlayerInput(PlayerAction action)
    {
        // This is where your minigame logic starts
        Debug.Log($"Player {action.playerId} sent command: {action.command}");
        
        if (action.command == "MOVE") {
            // Logic to move a player character in Unity
        }
    }

    private async void OnApplicationQuit()
    {
        await _websocket.Close();
    }
}