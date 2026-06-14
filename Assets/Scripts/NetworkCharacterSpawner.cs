using System.Collections.Generic;
using System.Linq;
using Mirror;
using UnityEngine;

public class NetworkCharacterSpawner : NetworkManager
{
    [Header("Character Prefabs (0=Knight 1=Archer 2=Mage 3=Warrior)")]
    public GameObject[] characterPrefabs;

    // Set by caller before StartHost() for the single-player path
    [HideInInspector] public bool isSinglePlayer;
    [HideInInspector] public int singleCharacterIndex;
    [HideInInspector] public int singleDifficulty;

    private readonly Dictionary<int, int> pendingCharacters = new();    // connectionId → charIndex
    private readonly Dictionary<int, string> pendingNames = new();      // connectionId → playerName
    [HideInInspector] public int pendingPlayerCount = 1;

    public void StoreCharacterSelections()
    {
        pendingCharacters.Clear();
        pendingNames.Clear();
        foreach (NetworkConnectionToClient conn in NetworkServer.connections.Values)
        {
            if (conn?.identity == null) continue;
            LanRoomPlayer lrp = conn.identity.GetComponent<LanRoomPlayer>();
            if (lrp != null)
            {
                pendingCharacters[conn.connectionId] = lrp.characterIndex;
                pendingNames[conn.connectionId] = lrp.playerName;
            }
        }
        pendingPlayerCount = pendingCharacters.Count;
    }

    public override void Start()
    {
        base.Start();
        foreach (GameObject prefab in characterPrefabs)
            if (prefab != null && !spawnPrefabs.Contains(prefab))
                spawnPrefabs.Add(prefab);
    }

    // Inspector 的 Player Prefab 欄位設為 LanRoomPlayer prefab
    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        GameObject roomObj = Instantiate(playerPrefab);

        // Set SyncVars before AddPlayerForConnection so the initial spawn message
        // already contains the correct values (avoids a second sync cycle).
        LanRoomPlayer lrp = roomObj.GetComponent<LanRoomPlayer>();
        if (lrp != null)
        {
            lrp.playerName = PlayerPrefs.GetString("PlayerName", "Player");
            lrp.isHost = conn.connectionId == 0;
            if (isSinglePlayer)
                lrp.characterIndex = singleCharacterIndex;
        }

        NetworkServer.AddPlayerForConnection(conn, roomObj);

        if (isSinglePlayer)
        {
            StoreCharacterSelections();
            ServerChangeScene("GameScene");
        }
    }

    // autoCreatePlayer is OFF in Inspector. We send AddPlayerMessage exactly once on connect.
    public override void OnClientConnect()
    {
        if (!NetworkClient.ready) NetworkClient.Ready();
        NetworkClient.Send(new AddPlayerMessage());
    }

    // Re-ready the client for the new scene but do NOT re-send AddPlayerMessage.
    public override void OnClientSceneChanged()
    {
        if (!NetworkClient.ready)
            NetworkClient.Ready();
    }

    public override void OnServerSceneChanged(string sceneName)
    {
        if (sceneName != "GameScene") return;

        foreach (NetworkConnectionToClient conn in NetworkServer.connections.Values.ToList())
        {
            if (!pendingCharacters.TryGetValue(conn.connectionId, out int charIndex)) continue;
            charIndex = Mathf.Clamp(charIndex, 0, characterPrefabs.Length - 1);
            Transform spawnPoint = GetStartPosition();
            Vector3 pos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            Quaternion rot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

            GameObject character = Instantiate(characterPrefabs[charIndex], pos, rot);
            if (pendingNames.TryGetValue(conn.connectionId, out string playerName))
            {
                NetworkPlayerSetup setup = character.GetComponent<NetworkPlayerSetup>();
                if (setup != null) setup.playerDisplayName = playerName;
            }
            NetworkServer.AddPlayerForConnection(conn, character);
        }
        pendingCharacters.Clear();
        pendingNames.Clear();
    }
}
