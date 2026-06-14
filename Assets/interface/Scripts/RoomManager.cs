using System.Collections.Generic;
using Mirror;
using Mirror.Discovery;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject roomLobbyPanel;
    [SerializeField] private GameObject createRoomPanel;
    [SerializeField] private GameObject joinRoomPanel;

    [Header("RoomLobby")]
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button joinRoomButton;
    [SerializeField] private Button backToLobbyButton;

    [Header("CreateRoom")]
    [SerializeField] private TMP_InputField roomNameInput;
    [SerializeField] private Button confirmCreateButton;
    [SerializeField] private Button backFromCreateButton;

    [Header("JoinRoom")]
    [SerializeField] private Transform serverListParent;
    [SerializeField] private GameObject serverEntryPrefab;
    [SerializeField] private Button backFromJoinButton;
    [SerializeField] private TMP_InputField directIpInput;
    [SerializeField] private Button directJoinButton;

    private readonly Dictionary<long, RoomServerResponse> discoveredServers = new();
    private readonly List<GameObject> serverEntries = new();

    private void Start()
    {
        createRoomButton.onClick.AddListener(ShowCreateRoom);
        joinRoomButton.onClick.AddListener(ShowJoinPanel);
        backToLobbyButton.onClick.AddListener(() => SceneLoader.LoadLobby());

        confirmCreateButton.onClick.AddListener(OnCreateRoom);
        backFromCreateButton.onClick.AddListener(ShowRoomLobby);

        backFromJoinButton.onClick.AddListener(OnLeaveJoinPanel);
        if (directJoinButton != null)
            directJoinButton.onClick.AddListener(OnDirectJoin);

        ShowRoomLobby();
    }

    private void ShowPanel(GameObject target)
    {
        roomLobbyPanel.SetActive(target == roomLobbyPanel);
        createRoomPanel.SetActive(target == createRoomPanel);
        joinRoomPanel.SetActive(target == joinRoomPanel);
    }

    private void ShowRoomLobby() => ShowPanel(roomLobbyPanel);
    private void ShowCreateRoom() => ShowPanel(createRoomPanel);

    private void ShowJoinPanel()
    {
        ShowPanel(joinRoomPanel);
        ClearServerList();
        discoveredServers.Clear();
        LanLobby.singleton.OnServerDiscovered += OnServerDiscovered;
        LanLobby.singleton.StartSearching();
    }

    private void OnLeaveJoinPanel()
    {
        LanLobby.singleton.OnServerDiscovered -= OnServerDiscovered;
        LanLobby.singleton.StopSearching();
        ShowRoomLobby();
    }

    private void OnCreateRoom()
    {
        if (string.IsNullOrWhiteSpace(roomNameInput.text)) return;

        LanLobby.singleton.roomName = roomNameInput.text;

        NetworkCharacterSpawner spawner = (NetworkCharacterSpawner)NetworkManager.singleton;
        spawner.isSinglePlayer = false;
        spawner.StartHost();
        spawner.ServerChangeScene("InRoomScene");
        LanLobby.singleton.StartHosting();
    }

    private void OnServerDiscovered(RoomServerResponse response)
    {
        if (discoveredServers.ContainsKey(response.serverId)) return;
        discoveredServers[response.serverId] = response;
        AddServerEntry(response);
    }

    private void AddServerEntry(RoomServerResponse response)
    {
        GameObject entry = Instantiate(serverEntryPrefab, serverListParent);
        serverEntries.Add(entry);

        TextMeshProUGUI label = entry.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
            label.text = string.IsNullOrEmpty(response.roomName) ? response.uri.Host : response.roomName;

        Button btn = entry.GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(() =>
            {
                LanLobby.singleton.OnServerDiscovered -= OnServerDiscovered;
                LanLobby.singleton.JoinServer(response);
            });
    }

    private void OnDirectJoin()
    {
        string ip = directIpInput != null ? directIpInput.text.Trim() : "";
        if (string.IsNullOrEmpty(ip)) return;
        if (NetworkClient.active) return;

        LanLobby.singleton.OnServerDiscovered -= OnServerDiscovered;
        LanLobby.singleton.StopSearching();

        NetworkCharacterSpawner spawner = (NetworkCharacterSpawner)NetworkManager.singleton;
        spawner.networkAddress = ip;
        spawner.StartClient();
    }

    private void ClearServerList()
    {
        foreach (GameObject entry in serverEntries)
            Destroy(entry);
        serverEntries.Clear();
    }
}
