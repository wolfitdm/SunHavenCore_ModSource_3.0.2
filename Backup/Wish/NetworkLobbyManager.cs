// Decompiled with JetBrains decompiler
// Type: Wish.NetworkLobbyManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class NetworkLobbyManager : NetworkManager
{
  [Header("Game")]
  [SerializeField]
  private NetworkGamePlayer gamePlayerPrefab;
  [SerializeField]
  private NetworkWorld networkWorldPrefab;

  public static NetworkLobbyManager Instance => (NetworkLobbyManager) NetworkManager.singleton;

  public NetworkWorld NetworkWorld { get; set; }

  public static event Action OnClientConnected;

  public static event Action OnClientDisconnected;

  public static event Action<NetworkConnection> OnServerReadied;

  public static event Action OnServerStopped;

  public Dictionary<int, NetworkGamePlayer> GamePlayers { get; } = new Dictionary<int, NetworkGamePlayer>();

  public override void OnStartServer()
  {
    this.GamePlayers.Clear();
    NetworkServer.RegisterHandler<PlayerFinishedLoadingMessage>(new Action<NetworkConnectionToClient, PlayerFinishedLoadingMessage>(this.OnPlayerFinishedLoading));
    NetworkServer.RegisterHandler<PlayerInitializedMessage>(new Action<NetworkConnectionToClient, PlayerInitializedMessage>(this.OnPlayerInitialized));
    NetworkServer.RegisterHandler<PlayerEnteredWorld>(new Action<NetworkConnectionToClient, PlayerEnteredWorld>(this.OnPlayerEnteredWorld));
    NetworkServer.Spawn(UnityEngine.Object.Instantiate<NetworkWorld>(this.networkWorldPrefab).gameObject);
  }

  [ContextMenu("Register Prefabs")]
  private void RegisterPrefabs()
  {
    this.spawnPrefabs.Clear();
    this.spawnPrefabs.AddRange((IEnumerable<GameObject>) ((IEnumerable<GameObject>) Resources.LoadAll<GameObject>("Items/Enemies/Prefabs")).ToList<GameObject>());
  }

  private void OnPlayerFinishedLoading(
    NetworkConnectionToClient conn,
    PlayerFinishedLoadingMessage msg)
  {
    this.StartCoroutine(this.WaitToLoadWorldRoutine(conn));
  }

  private IEnumerator WaitToLoadWorldRoutine(NetworkConnectionToClient conn)
  {
    Debug.Log((object) ("Sending world data to player:" + conn.connectionId.ToString()));
    while (!(bool) (UnityEngine.Object) Player.Instance)
      yield return (object) null;
    if (conn.connectionId != 0)
    {
      try
      {
        SingletonBehaviour<GameSave>.Instance.SaveGame();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
      WorldData currentWorld = SingletonBehaviour<GameSave>.Instance.CurrentWorld;
      foreach (KeyValuePair<short, Dictionary<DecorationKey, DecorationPositionData>> keyValuePair1 in currentWorld.Decorations.ToList<KeyValuePair<short, Dictionary<DecorationKey, DecorationPositionData>>>())
      {
        short key = keyValuePair1.Key;
        foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair2 in keyValuePair1.Value.ToList<KeyValuePair<DecorationKey, DecorationPositionData>>())
        {
          if (keyValuePair2.Value.id <= 0)
            currentWorld.Decorations[key].Remove(keyValuePair2.Key);
        }
      }
      byte[] bytes = MemoryPackSerializer.Serialize<WorldData>(in currentWorld);
      int length = bytes.Length;
      Debug.Log((object) ("Original Length: " + length.ToString()));
      byte[] numArray = SaveLoadingSystem.CompressBytes(bytes);
      length = numArray.Length;
      Debug.Log((object) ("Compressed Length: " + length.ToString()));
      conn.Send<WorldDataMessage>(new WorldDataMessage()
      {
        worldData = numArray
      });
    }
    else
      SingletonBehaviour<GameSave>.Instance.LoadedWorld = SingletonBehaviour<GameSave>.Instance.CurrentWorld;
    NetworkServer.SetClientReady(conn);
  }

  private void OnPlayerInitialized(NetworkConnectionToClient conn, PlayerInitializedMessage msg)
  {
    this.SpawnPlayer(conn);
  }

  private void OnPlayerEnteredWorld(NetworkConnectionToClient conn, PlayerEnteredWorld msg)
  {
    this.StartCoroutine(this.WaitForPlayersReadyThenSendInitialData());
  }

  private IEnumerator WaitForPlayersReadyThenSendInitialData()
  {
    yield return (object) new WaitForFixedUpdate();
    yield return (object) new WaitForSeconds(0.1f);
    foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in this.GamePlayers)
    {
      if ((UnityEngine.Object) gamePlayer.Value != (UnityEngine.Object) null && gamePlayer.Value.isFullyInitialized)
        gamePlayer.Value.RPCSetInitialData();
    }
  }

  public override void OnStartClient()
  {
    NetworkClient.RegisterHandler<WorldDataMessage>(new Action<WorldDataMessage>(this.OnWorldDataMessage));
  }

  private void OnWorldDataMessage(WorldDataMessage msg)
  {
    Debug.Log((object) "Received world data from host.");
    SingletonBehaviour<GameSave>.Instance.LoadedWorld = MemoryPackSerializer.Deserialize<WorldData>(ReadOnlySpan<byte>.op_Implicit(SaveLoadingSystem.DecompressBytes(msg.worldData)));
  }

  public void SpawnPlayer(NetworkConnectionToClient conn)
  {
    NetworkGamePlayer networkGamePlayer = UnityEngine.Object.Instantiate<NetworkGamePlayer>(this.gamePlayerPrefab);
    NetworkServer.AddPlayerForConnection(conn, networkGamePlayer.gameObject);
  }

  public override void OnServerDisconnect(NetworkConnectionToClient conn)
  {
    if ((UnityEngine.Object) conn.identity != (UnityEngine.Object) null)
    {
      Debug.Log((object) ("OnServerDisconnect: " + conn.identity.name));
      NetworkGamePlayer component = conn.identity.GetComponent<NetworkGamePlayer>();
      this.GamePlayers.Remove((int) conn.identity.netId);
      if ((UnityEngine.Object) component.player.PlayerPet != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) component.player.PlayerPet.gameObject);
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    }
    base.OnServerDisconnect(conn);
  }

  public override void OnStopServer()
  {
    Action onServerStopped = NetworkLobbyManager.OnServerStopped;
    if (onServerStopped != null)
      onServerStopped();
    Debug.Log((object) nameof (OnStopServer));
    foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in this.GamePlayers)
    {
      Debug.Log((object) ("Destroying from OnStopServer: " + gamePlayer.Value.gameObject.name));
      DestroyUtilities.DestroyDebug((UnityEngine.Object) gamePlayer.Value.gameObject);
    }
    this.GamePlayers.Clear();
  }

  public override void OnClientDisconnect()
  {
    base.OnClientDisconnect();
    Debug.Log((object) nameof (OnClientDisconnect));
    foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in this.GamePlayers)
    {
      Debug.Log((object) ("Destroying from ClientDisconnect: " + gamePlayer.Value.gameObject.name));
      DestroyUtilities.DestroyDebug((UnityEngine.Object) gamePlayer.Value.gameObject);
    }
    this.GamePlayers.Clear();
    UIHandler.ExitGameImmediate();
  }

  public void StartGame() => MainMenuController.Instance.PlayGame();

  public override void OnServerReady(NetworkConnectionToClient conn)
  {
    base.OnServerReady(conn);
    Action<NetworkConnection> onServerReadied = NetworkLobbyManager.OnServerReadied;
    if (onServerReadied == null)
      return;
    onServerReadied((NetworkConnection) conn);
  }
}
