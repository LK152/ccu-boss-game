using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class LanRoomPlayer : NetworkBehaviour
{
    public static readonly List<LanRoomPlayer> instances = new();
    public static event Action OnAnyPlayerChanged;

    [SyncVar(hook = nameof(OnPlayerNameChanged))]     public string playerName;
    [SyncVar(hook = nameof(OnCharacterIndexChanged))] public int characterIndex;
    [SyncVar(hook = nameof(OnIsReadyChanged))]        public bool isReady;
    [SyncVar(hook = nameof(OnIsHostChanged))]          public bool isHost;
    [SyncVar(hook = nameof(OnRoomDifficultyChanged))] public int roomDifficulty = 1;

    private void OnPlayerNameChanged(string _, string __)    => OnAnyPlayerChanged?.Invoke();
    private void OnCharacterIndexChanged(int _, int __)      => OnAnyPlayerChanged?.Invoke();
    private void OnIsReadyChanged(bool _, bool __)           => OnAnyPlayerChanged?.Invoke();
    private void OnIsHostChanged(bool _, bool __)             => OnAnyPlayerChanged?.Invoke();
    private void OnRoomDifficultyChanged(int _, int __)      => OnAnyPlayerChanged?.Invoke();

    public override void OnStartClient()
    {
        instances.RemoveAll(p => p == null);
        if (!instances.Contains(this)) instances.Add(this);
        OnAnyPlayerChanged?.Invoke();

        if (isOwned)
            CmdSetName(PlayerPrefs.GetString("PlayerName", "Player"));
    }

    public override void OnStopClient()
    {
        instances.Remove(this);
        OnAnyPlayerChanged?.Invoke();
    }

    [Command] public void CmdSetName(string name)     => playerName = name;
    [Command] public void CmdSetCharacter(int index) => characterIndex = index;
    [Command] public void CmdSetReady(bool ready)    => isReady = ready;
    [Command] public void CmdSetDifficulty(int d)
    {
        if (!isHost) return;
        roomDifficulty = Mathf.Clamp(d, 0, 2);
    }
}
