[System.Serializable]
public class PlayerAction
{
    public string roomCode;
    public string playerId;
    public string command; // e.g., "JUMP", "VOTE_A"
    public string payload; // Extra data like text or coordinates
}