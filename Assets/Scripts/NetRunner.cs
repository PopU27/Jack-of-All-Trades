using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class NetRunner : MonoBehaviour, INetworkRunnerCallbacks
{
    private int totalPlayers;
    [SerializeField] private NetworkPrefabRef _playerPrefab;
    [Space]
    [SerializeField] private GameObject sessionJoinPanel;
    [SerializeField] private GameObject loadingPanel;
    [Space]
    [SerializeField] private Button host;
    [SerializeField] private Button join;
    [SerializeField] private TMP_InputField sessionName;
    private Dictionary<PlayerRef, NetworkObject> _spawnedCharacters = new Dictionary<PlayerRef, NetworkObject>();
    [SerializeField]
    private NetworkRunner _runner;
    void Start()
    {
        sessionName.characterLimit = 128;

        sessionJoinPanel.SetActive(true);

        host.onClick.AddListener(HostClicked);
        join.onClick.AddListener(() => JoinClicked(null));
    }

    async void StartGame(GameMode mode, string session)
    {
        _runner.ProvideInput = true;

        var scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);
        var sceneInfo = new NetworkSceneInfo();
        if (scene.IsValid)
        {
            sceneInfo.AddSceneRef(scene, LoadSceneMode.Additive);
        }
        await _runner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = session,
            Scene = scene,
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>(),
            PlayerCount = 4
        });
        Debug.Log($"Joined session {sessionName.text}.");
        loadingPanel.SetActive(false);
    }

    public void HostClicked()
    {
        if (sessionName.text != null && !string.IsNullOrWhiteSpace(sessionName.text) && sessionName.text.Length >= 2)
        {
            sessionJoinPanel.SetActive(false);
            loadingPanel.SetActive(true);
            StartGame(GameMode.Host, sessionName.text);
        }
        else
        {
            Debug.LogWarning("Session Name is invalid!");
        }
    }

    public void JoinClicked(string session = null)
    {
        if (session == null)
            session = sessionName.text;
        
        if (session != null && !string.IsNullOrWhiteSpace(session)  && sessionName.text.Length >= 2)
        {
            sessionJoinPanel.SetActive(false);
            loadingPanel.SetActive(true);
            StartGame(GameMode.Client, session);
        }
        else
        {
            Debug.LogWarning("Session Name is invalid!");
        }
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer)
        {
            int tempPlayNum = _spawnedCharacters.Count;
            Vector3 spawnRotation = new Vector3(15, tempPlayNum * 90, 0);

            Vector3[] spawnPositions = new Vector3[]
            {
                new Vector3(0, 1.5f, -1.8f), // Player 0
                new Vector3(-1.8f, 1.5f, 0),  // Player 1
                new Vector3(0, 1.5f, 1.8f),  // Player 2
                new Vector3(1.8f, 1.5f, 0)   // Player 3
            };

            Vector3 spawnPosition = tempPlayNum < spawnPositions.Length ? spawnPositions[tempPlayNum] : new Vector3(-400, 3, -3);

            Debug.Log($"Player {tempPlayNum} joined at position {spawnPosition}");
            NetworkObject networkPlayerObject = runner.Spawn(_playerPrefab, spawnPosition, Quaternion.Euler(spawnRotation), player);
            networkPlayerObject.GetComponent<Player>().playerNum = tempPlayNum;
            runner.SetPlayerObject(player, networkPlayerObject);

            _spawnedCharacters.Add(player, networkPlayerObject);
        }
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (_spawnedCharacters.TryGetValue(player, out NetworkObject networkObject))
        {
            runner.Despawn(networkObject);
            _spawnedCharacters.Remove(player);
        }
    }

    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        Debug.Log($"Disconnected from session. Reason: {shutdownReason}");

        sessionJoinPanel.SetActive(true);
    }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }
    //public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }

    void INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        Debug.Log($"Disconnected from server. Reason: {reason}");
    }

    void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner)
    {
        Debug.Log("Connected to server successfully.");
    }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
        throw new NotImplementedException();
    }
}
