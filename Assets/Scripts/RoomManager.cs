using UnityEngine;
using System.Collections.Generic;

public class RoomManager : MonoBehaviour
{
    public GameObject playerPrefab; // Assign your "Lego Party" character prefab here
    
    // This dictionary keeps track of who is in the game
    private Dictionary<string, GameObject> activePlayers = new Dictionary<string, GameObject>();

    public void ProcessMessage(PlayerAction action)
    {
        // 1. If we haven't seen this player before, spawn them!
        if (!activePlayers.ContainsKey(action.playerId))
        {
            SpawnNewPlayer(action.playerId);
        }

        // 2. Route the command to the correct character
        GameObject playerObj = activePlayers[action.playerId];
        var controller = playerObj.GetComponent<PlayerController>(); // Your movement script

        if (action.command == "JUMP")
        {
            controller.TriggerJump();
        }
    }

    void SpawnNewPlayer(string id)
    {
        Debug.Log($"New Player Joined: {id}");
        
        // Spawn at a random location or next available slot
        Vector3 spawnPos = new Vector3(activePlayers.Count * 2.0f, 0, 0);
        GameObject newPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        
        // Optional: Name the object for easy debugging in the hierarchy
        newPlayer.name = "Player_" + id;
        
        activePlayers.Add(id, newPlayer);
    }
}