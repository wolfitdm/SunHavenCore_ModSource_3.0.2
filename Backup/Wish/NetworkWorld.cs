// Decompiled with JetBrains decompiler
// Type: Wish.NetworkWorld
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using Mirror;
using Mirror.RemoteCalls;
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NetworkWorld : NetworkBehaviour
{
  [SyncVar]
  public Vector2Int day;
  public readonly SyncDictionary<int, AnimalSyncData> animalPositions = new SyncDictionary<int, AnimalSyncData>();
  public UnityAction<ushort> onAcceptFunctionRequest;
  private bool initialized;

  private void Awake() => Debug.Log((object) "Spawning in network world");

  private void Start()
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    NetworkLobbyManager.Instance.NetworkWorld = this;
  }

  public override void OnStartClient()
  {
    base.OnStartClient();
    if (!GameManager.Multiplayer)
      return;
    this.Initialize();
  }

  public void Initialize()
  {
    if (this.initialized)
      return;
    GameSave.onSetProgressBoolWorldFromRPC += new UnityAction<string, bool>(this.CmdSetProgressBoolWorldRPC);
    GameSave.onSetProgressFloatWorldFromRPC += new UnityAction<string, float>(this.CmdSetProgressFloatWorldRPC);
    GameSave.onSetProgressIntWorldFromRPC += new UnityAction<string, int>(this.CmdSetProgressIntWorldRPC);
    GameSave.onSetProgressStringWorldFromRPC += new UnityAction<string, string>(this.CmdSetProgressStringWorldRPC);
    GameSave.onAddCoins += new UnityAction<Vector3Int, int, MoneySource>(this.CmdAddCoinsRPC);
    GameSave.onAddOrbs += new UnityAction<Vector3Int, int, MoneySource>(this.CmdAddOrbsRPC);
    GameSave.onAddTickets += new UnityAction<Vector3Int, int, MoneySource>(this.CmdAddTicketsRPC);
    GameManager.onDecorationPlaced += new UnityAction<SerializedVector4Int, int, short, byte[]>(this.PlaceDecoration);
    GameManager.onDecorationDeleted += new UnityAction<Vector3Int, Vector2Int, short>(this.DeleteDecoration);
    Debug.Log((object) "Initializing network world");
    this.initialized = true;
  }

  private void Update()
  {
    if (!this.initialized || !(bool) (UnityEngine.Object) SingletonBehaviour<DayCycle>.Instance)
      return;
    if (this.isServer)
    {
      DateTime time = SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;
      int hour = time.Hour;
      time = SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;
      int minute = time.Minute;
      this.Networkday = new Vector2Int(hour, minute);
    }
    else
    {
      if (!SingletonBehaviour<DayCycle>.Instance.IncrementTime || Cutscene.Active || Cutscene.WithinMultipartCutscene || SingletonBehaviour<DayCycle>.Instance.DayEnding)
        return;
      WorldData currentWorld = SingletonBehaviour<GameSave>.Instance.CurrentWorld;
      DateTime dateTime = SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;
      int year = dateTime.Year;
      dateTime = SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;
      int month = dateTime.Month;
      dateTime = SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;
      int day = dateTime.Day;
      int x = this.day.x;
      int y = this.day.y;
      dateTime = new DateTime(year, month, day, x, y, 0, DateTimeKind.Utc);
      DateTime universalTime = dateTime.ToUniversalTime();
      currentWorld.time = universalTime;
    }
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdSetProgressBoolWorldRPC(string progress, bool value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteBool(value);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSetProgressBoolWorldRPC(System.String,System.Boolean)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcSetProgressBoolWorldRPC(string progress, bool value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteBool(value);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcSetProgressBoolWorldRPC(System.String,System.Boolean)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdSetProgressFloatWorldRPC(string progress, float value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteFloat(value);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSetProgressFloatWorldRPC(System.String,System.Single)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcSetProgressFloatWorldRPC(string progress, float value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteFloat(value);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcSetProgressFloatWorldRPC(System.String,System.Single)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdSetProgressStringWorldRPC(string progress, string value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteString(value);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSetProgressStringWorldRPC(System.String,System.String)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcSetProgressStringWorldRPC(string progress, string value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteString(value);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcSetProgressStringWorldRPC(System.String,System.String)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdSetProgressIntWorldRPC(string progress, int value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteInt(value);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSetProgressIntWorldRPC(System.String,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcSetProgressIntWorldRPC(string progress, int value)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(progress);
    writer.WriteInt(value);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcSetProgressIntWorldRPC(System.String,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdAddCoinsRPC(Vector3Int data, int amount, MoneySource source)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(data);
    writer.WriteInt(amount);
    GeneratedNetworkCode._Write_Wish\u002EMoneySource((NetworkWriter) writer, source);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdAddCoinsRPC(UnityEngine.Vector3Int,System.Int32,Wish.MoneySource)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcAddCoinsRPC(
    int playerID,
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    writer.WriteInt(amount);
    writer.WriteInt(itemID);
    writer.WriteInt(itemAmount);
    GeneratedNetworkCode._Write_Wish\u002EMoneySource((NetworkWriter) writer, source);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcAddCoinsRPC(System.Int32,System.Int32,System.Int32,System.Int32,Wish.MoneySource)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdAddOrbsRPC(Vector3Int data, int amount, MoneySource source)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(data);
    writer.WriteInt(amount);
    GeneratedNetworkCode._Write_Wish\u002EMoneySource((NetworkWriter) writer, source);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdAddOrbsRPC(UnityEngine.Vector3Int,System.Int32,Wish.MoneySource)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcAddOrbsRPC(
    int playerID,
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    writer.WriteInt(amount);
    writer.WriteInt(itemID);
    writer.WriteInt(itemAmount);
    GeneratedNetworkCode._Write_Wish\u002EMoneySource((NetworkWriter) writer, source);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcAddOrbsRPC(System.Int32,System.Int32,System.Int32,System.Int32,Wish.MoneySource)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdAddTicketsRPC(Vector3Int data, int amount, MoneySource source)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(data);
    writer.WriteInt(amount);
    GeneratedNetworkCode._Write_Wish\u002EMoneySource((NetworkWriter) writer, source);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdAddTicketsRPC(UnityEngine.Vector3Int,System.Int32,Wish.MoneySource)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcAddTicketsRPC(
    int playerID,
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    writer.WriteInt(amount);
    writer.WriteInt(itemID);
    writer.WriteInt(itemAmount);
    GeneratedNetworkCode._Write_Wish\u002EMoneySource((NetworkWriter) writer, source);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcAddTicketsRPC(System.Int32,System.Int32,System.Int32,System.Int32,Wish.MoneySource)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdRequestFunction(
    ushort requestID,
    string request,
    NetworkConnectionToClient sender = null)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteUShort(requestID);
    writer.WriteString(request);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdRequestFunction(System.UInt16,System.String,Mirror.NetworkConnectionToClient)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [TargetRpc]
  public void RpcAcceptFunctionRequest(NetworkConnection target, ushort args)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteUShort(args);
    this.SendTargetRPCInternal(target, "System.Void Wish.NetworkWorld::RpcAcceptFunctionRequest(Mirror.NetworkConnection,System.UInt16)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [Command(requiresAuthority = false)]
  public void CmdSpawnPickup(
    float x,
    float y,
    byte[] item,
    ushort amount,
    bool homeIn,
    float homeInDelay,
    byte bounceAnimation,
    float pickupTime,
    float spawnForce,
    int playerID,
    short scene)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteFloat(x);
    writer.WriteFloat(y);
    writer.WriteBytesAndSize(item);
    writer.WriteUShort(amount);
    writer.WriteBool(homeIn);
    writer.WriteFloat(homeInDelay);
    NetworkWriterExtensions.WriteByte(writer, bounceAnimation);
    writer.WriteFloat(pickupTime);
    writer.WriteFloat(spawnForce);
    writer.WriteInt(playerID);
    writer.WriteShort(scene);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSpawnPickup(System.Single,System.Single,System.Byte[],System.UInt16,System.Boolean,System.Single,System.Byte,System.Single,System.Single,System.Int32,System.Int16)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(requiresAuthority = false)]
  public void CmdSpawnBoss(
    string enemyName,
    Vector3 position,
    short scene,
    NetworkConnectionToClient sender = null)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(enemyName);
    writer.WriteVector3(position);
    writer.WriteShort(scene);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSpawnBoss(System.String,UnityEngine.Vector3,System.Int16,Mirror.NetworkConnectionToClient)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(requiresAuthority = false)]
  public void CmdSpawnEnemy(
    string enemyName,
    Vector3 position,
    ushort spawnerID,
    short scene,
    NetworkConnectionToClient sender = null)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(enemyName);
    writer.WriteVector3(position);
    writer.WriteUShort(spawnerID);
    writer.WriteShort(scene);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdSpawnEnemy(System.String,UnityEngine.Vector3,System.UInt16,System.Int16,Mirror.NetworkConnectionToClient)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void PlaceDecoration(SerializedVector4Int pos, int id, short scene, byte[] meta)
  {
    this.CmdPlaceDecoration((short) pos.x, (short) pos.y, (short) pos.z, (byte) pos.w, id, scene, meta, Player.Instance.ID);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdPlaceDecoration(
    short x,
    short y,
    short z,
    byte variation,
    int id,
    short scene,
    byte[] meta,
    int playerID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteShort(x);
    writer.WriteShort(y);
    writer.WriteShort(z);
    NetworkWriterExtensions.WriteByte(writer, variation);
    writer.WriteInt(id);
    writer.WriteShort(scene);
    writer.WriteBytesAndSize(meta);
    writer.WriteInt(playerID);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdPlaceDecoration(System.Int16,System.Int16,System.Int16,System.Byte,System.Int32,System.Int16,System.Byte[],System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcPlaceDecoration(
    short x,
    short y,
    short z,
    byte variation,
    int id,
    short scene,
    byte[] meta,
    int playerID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteShort(x);
    writer.WriteShort(y);
    writer.WriteShort(z);
    NetworkWriterExtensions.WriteByte(writer, variation);
    writer.WriteInt(id);
    writer.WriteShort(scene);
    writer.WriteBytesAndSize(meta);
    writer.WriteInt(playerID);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcPlaceDecoration(System.Int16,System.Int16,System.Int16,System.Byte,System.Int32,System.Int16,System.Byte[],System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void DeleteDecoration(Vector3Int pos, Vector2Int size, short scene)
  {
    this.CmdDeleteDecoration(pos, size, scene, Player.Instance.ID);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdDeleteDecoration(Vector3Int pos, Vector2Int size, short scene, int playerID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(pos);
    writer.WriteVector2Int(size);
    writer.WriteShort(scene);
    writer.WriteInt(playerID);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdDeleteDecoration(UnityEngine.Vector3Int,UnityEngine.Vector2Int,System.Int16,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcDeleteDecoration(Vector3Int pos, Vector2Int size, short scene, int playerID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(pos);
    writer.WriteVector2Int(size);
    writer.WriteShort(scene);
    writer.WriteInt(playerID);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RpcDeleteDecoration(UnityEngine.Vector3Int,UnityEngine.Vector2Int,System.Int16,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdStartPartyEvent(int playerID, int partyEvent)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    writer.WriteInt(partyEvent);
    this.SendCommandInternal("System.Void Wish.NetworkWorld::CmdStartPartyEvent(System.Int32,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RPCStartPartyEvent(int playerID, int partyEvent)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    writer.WriteInt(partyEvent);
    this.SendRPCInternal("System.Void Wish.NetworkWorld::RPCStartPartyEvent(System.Int32,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public NetworkWorld() => this.InitSyncObject((SyncObject) this.animalPositions);

  private void MirrorProcessed()
  {
  }

  public Vector2Int Networkday
  {
    get => this.day;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Vector2Int>(value, ref this.day, 1UL, (Action<Vector2Int, Vector2Int>) null);
    }
  }

  protected void UserCode_CmdSetProgressBoolWorldRPC__String__Boolean(string progress, bool value)
  {
    this.RpcSetProgressBoolWorldRPC(progress, value);
  }

  protected static void InvokeUserCode_CmdSetProgressBoolWorldRPC__String__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetProgressBoolWorldRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSetProgressBoolWorldRPC__String__Boolean(reader.ReadString(), reader.ReadBool());
  }

  protected void UserCode_RpcSetProgressBoolWorldRPC__String__Boolean(string progress, bool value)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(progress, value, false);
  }

  protected static void InvokeUserCode_RpcSetProgressBoolWorldRPC__String__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcSetProgressBoolWorldRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcSetProgressBoolWorldRPC__String__Boolean(reader.ReadString(), reader.ReadBool());
  }

  protected void UserCode_CmdSetProgressFloatWorldRPC__String__Single(string progress, float value)
  {
    this.RpcSetProgressFloatWorldRPC(progress, value);
  }

  protected static void InvokeUserCode_CmdSetProgressFloatWorldRPC__String__Single(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetProgressFloatWorldRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSetProgressFloatWorldRPC__String__Single(reader.ReadString(), reader.ReadFloat());
  }

  protected void UserCode_RpcSetProgressFloatWorldRPC__String__Single(string progress, float value)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressFloatWorld(progress, value, false);
  }

  protected static void InvokeUserCode_RpcSetProgressFloatWorldRPC__String__Single(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcSetProgressFloatWorldRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcSetProgressFloatWorldRPC__String__Single(reader.ReadString(), reader.ReadFloat());
  }

  protected void UserCode_CmdSetProgressStringWorldRPC__String__String(
    string progress,
    string value)
  {
    this.RpcSetProgressStringWorldRPC(progress, value);
  }

  protected static void InvokeUserCode_CmdSetProgressStringWorldRPC__String__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetProgressStringWorldRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSetProgressStringWorldRPC__String__String(reader.ReadString(), reader.ReadString());
  }

  protected void UserCode_RpcSetProgressStringWorldRPC__String__String(
    string progress,
    string value)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressStringWorld(progress, value, false);
  }

  protected static void InvokeUserCode_RpcSetProgressStringWorldRPC__String__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcSetProgressStringWorldRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcSetProgressStringWorldRPC__String__String(reader.ReadString(), reader.ReadString());
  }

  protected void UserCode_CmdSetProgressIntWorldRPC__String__Int32(string progress, int value)
  {
    this.RpcSetProgressIntWorldRPC(progress, value);
  }

  protected static void InvokeUserCode_CmdSetProgressIntWorldRPC__String__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetProgressIntWorldRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSetProgressIntWorldRPC__String__Int32(reader.ReadString(), reader.ReadInt());
  }

  protected void UserCode_RpcSetProgressIntWorldRPC__String__Int32(string progress, int value)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(progress, value, false);
  }

  protected static void InvokeUserCode_RpcSetProgressIntWorldRPC__String__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcSetProgressIntWorldRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcSetProgressIntWorldRPC__String__Int32(reader.ReadString(), reader.ReadInt());
  }

  protected void UserCode_CmdAddCoinsRPC__Vector3Int__Int32__MoneySource(
    Vector3Int data,
    int amount,
    MoneySource source)
  {
    this.RpcAddCoinsRPC(data.x, data.y, data.z, amount, source);
  }

  protected static void InvokeUserCode_CmdAddCoinsRPC__Vector3Int__Int32__MoneySource(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAddCoinsRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdAddCoinsRPC__Vector3Int__Int32__MoneySource(reader.ReadVector3Int(), reader.ReadInt(), GeneratedNetworkCode._Read_Wish\u002EMoneySource(reader));
  }

  protected void UserCode_RpcAddCoinsRPC__Int32__Int32__Int32__Int32__MoneySource(
    int playerID,
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer) || !(bool) (UnityEngine.Object) networkGamePlayer || (UnityEngine.Object) networkGamePlayer.player == (UnityEngine.Object) Player.Instance)
      return;
    SingletonBehaviour<GameSave>.Instance.AddCoins(playerID, amount, itemID, itemAmount, source, false);
    if (amount > 0)
      UIHandler.Instance.endOfDayScreen.RegisterMoney(GoldType.Gold, amount, itemID, itemAmount, source);
    if ((int) networkGamePlayer.scene != (int) ScenePortalManager.ActiveSceneIndex)
      return;
    FloatingTextManager.Instance.SpawnFloatingGoldText(amount, networkGamePlayer.player.transform.position + new Vector3(0.0f, 3f, 0.0f));
  }

  protected static void InvokeUserCode_RpcAddCoinsRPC__Int32__Int32__Int32__Int32__MoneySource(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAddCoinsRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcAddCoinsRPC__Int32__Int32__Int32__Int32__MoneySource(reader.ReadInt(), reader.ReadInt(), reader.ReadInt(), reader.ReadInt(), GeneratedNetworkCode._Read_Wish\u002EMoneySource(reader));
  }

  protected void UserCode_CmdAddOrbsRPC__Vector3Int__Int32__MoneySource(
    Vector3Int data,
    int amount,
    MoneySource source)
  {
    this.RpcAddOrbsRPC(data.x, data.y, data.z, amount, source);
  }

  protected static void InvokeUserCode_CmdAddOrbsRPC__Vector3Int__Int32__MoneySource(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAddOrbsRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdAddOrbsRPC__Vector3Int__Int32__MoneySource(reader.ReadVector3Int(), reader.ReadInt(), GeneratedNetworkCode._Read_Wish\u002EMoneySource(reader));
  }

  protected void UserCode_RpcAddOrbsRPC__Int32__Int32__Int32__Int32__MoneySource(
    int playerID,
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer) || !(bool) (UnityEngine.Object) networkGamePlayer || (UnityEngine.Object) networkGamePlayer.player == (UnityEngine.Object) Player.Instance)
      return;
    SingletonBehaviour<GameSave>.Instance.AddOrbs(playerID, amount, itemID, itemAmount, source, false);
    if (amount > 0)
      UIHandler.Instance.endOfDayScreen.RegisterMoney(GoldType.Orbs, amount, itemID, itemAmount, source);
    if ((int) networkGamePlayer.scene != (int) ScenePortalManager.ActiveSceneIndex)
      return;
    FloatingTextManager.Instance.SpawnFloatingOrbsText(amount, networkGamePlayer.player.transform.position + new Vector3(0.0f, 3f, 0.0f));
  }

  protected static void InvokeUserCode_RpcAddOrbsRPC__Int32__Int32__Int32__Int32__MoneySource(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAddOrbsRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcAddOrbsRPC__Int32__Int32__Int32__Int32__MoneySource(reader.ReadInt(), reader.ReadInt(), reader.ReadInt(), reader.ReadInt(), GeneratedNetworkCode._Read_Wish\u002EMoneySource(reader));
  }

  protected void UserCode_CmdAddTicketsRPC__Vector3Int__Int32__MoneySource(
    Vector3Int data,
    int amount,
    MoneySource source)
  {
    this.RpcAddTicketsRPC(data.x, data.y, data.z, amount, source);
  }

  protected static void InvokeUserCode_CmdAddTicketsRPC__Vector3Int__Int32__MoneySource(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAddTicketsRPC called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdAddTicketsRPC__Vector3Int__Int32__MoneySource(reader.ReadVector3Int(), reader.ReadInt(), GeneratedNetworkCode._Read_Wish\u002EMoneySource(reader));
  }

  protected void UserCode_RpcAddTicketsRPC__Int32__Int32__Int32__Int32__MoneySource(
    int playerID,
    int amount,
    int itemID,
    int itemAmount,
    MoneySource source)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer) || !(bool) (UnityEngine.Object) networkGamePlayer || (UnityEngine.Object) networkGamePlayer.player == (UnityEngine.Object) Player.Instance)
      return;
    SingletonBehaviour<GameSave>.Instance.AddTickets(playerID, amount, itemID, itemAmount, source, false);
    if (amount > 0)
      UIHandler.Instance.endOfDayScreen.RegisterMoney(GoldType.Tickets, amount, itemID, itemAmount, source);
    if ((int) networkGamePlayer.scene != (int) ScenePortalManager.ActiveSceneIndex)
      return;
    FloatingTextManager.Instance.SpawnFloatingTicketsText(amount, networkGamePlayer.player.transform.position + new Vector3(0.0f, 3f, 0.0f));
  }

  protected static void InvokeUserCode_RpcAddTicketsRPC__Int32__Int32__Int32__Int32__MoneySource(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAddTicketsRPC called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcAddTicketsRPC__Int32__Int32__Int32__Int32__MoneySource(reader.ReadInt(), reader.ReadInt(), reader.ReadInt(), reader.ReadInt(), GeneratedNetworkCode._Read_Wish\u002EMoneySource(reader));
  }

  protected void UserCode_CmdRequestFunction__UInt16__String__NetworkConnectionToClient(
    ushort requestID,
    string request,
    NetworkConnectionToClient sender)
  {
    if (!this.isServer || requestID != (ushort) 1 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(request))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(request, true);
    this.RpcAcceptFunctionRequest((NetworkConnection) sender, requestID);
  }

  protected static void InvokeUserCode_CmdRequestFunction__UInt16__String__NetworkConnectionToClient(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdRequestFunction called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdRequestFunction__UInt16__String__NetworkConnectionToClient(reader.ReadUShort(), reader.ReadString(), senderConnection);
  }

  protected void UserCode_RpcAcceptFunctionRequest__NetworkConnection__UInt16(
    NetworkConnection target,
    ushort args)
  {
    UnityAction<ushort> acceptFunctionRequest = this.onAcceptFunctionRequest;
    if (acceptFunctionRequest == null)
      return;
    acceptFunctionRequest(args);
  }

  protected static void InvokeUserCode_RpcAcceptFunctionRequest__NetworkConnection__UInt16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "TargetRPC RpcAcceptFunctionRequest called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcAcceptFunctionRequest__NetworkConnection__UInt16(NetworkClient.connection, reader.ReadUShort());
  }

  protected void UserCode_CmdSpawnPickup__Single__Single__Byte\u005B\u005D__UInt16__Boolean__Single__Byte__Single__Single__Int32__Int16(
    float x,
    float y,
    byte[] item,
    ushort amount,
    bool homeIn,
    float homeInDelay,
    byte bounceAnimation,
    float pickupTime,
    float spawnForce,
    int playerID,
    short scene)
  {
    NetworkServer.Spawn(Pickup.SpawnInternal(x, y, 0.0f, MemoryPackSerializer.Deserialize<Item>(ReadOnlySpan<byte>.op_Implicit(item)), (int) amount, homeIn, homeInDelay, (Pickup.BounceAnimation) bounceAnimation, pickupTime, spawnForce, playerID, scene).gameObject);
  }

  protected static void InvokeUserCode_CmdSpawnPickup__Single__Single__Byte\u005B\u005D__UInt16__Boolean__Single__Byte__Single__Single__Int32__Int16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSpawnPickup called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSpawnPickup__Single__Single__Byte\u005B\u005D__UInt16__Boolean__Single__Byte__Single__Single__Int32__Int16(reader.ReadFloat(), reader.ReadFloat(), reader.ReadBytesAndSize(), reader.ReadUShort(), reader.ReadBool(), reader.ReadFloat(), NetworkReaderExtensions.ReadByte(reader), reader.ReadFloat(), reader.ReadFloat(), reader.ReadInt(), reader.ReadShort());
  }

  protected void UserCode_CmdSpawnBoss__String__Vector3__Int16__NetworkConnectionToClient(
    string enemyName,
    Vector3 position,
    short scene,
    NetworkConnectionToClient sender)
  {
    Boss boss = BossManager.Instance.SpawnBossOnServer(enemyName, position, scene);
    NetworkServer.Spawn(boss.gameObject);
    boss.GetComponent<NetworkIdentity>().AssignClientAuthority(sender);
  }

  protected static void InvokeUserCode_CmdSpawnBoss__String__Vector3__Int16__NetworkConnectionToClient(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSpawnBoss called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSpawnBoss__String__Vector3__Int16__NetworkConnectionToClient(reader.ReadString(), reader.ReadVector3(), reader.ReadShort(), senderConnection);
  }

  protected void UserCode_CmdSpawnEnemy__String__Vector3__UInt16__Int16__NetworkConnectionToClient(
    string enemyName,
    Vector3 position,
    ushort spawnerID,
    short scene,
    NetworkConnectionToClient sender)
  {
    EnemyAI enemyAi = EnemyManager.Instance.SpawnEnemyOnServer(enemyName, position, spawnerID, scene);
    NetworkServer.Spawn(enemyAi.gameObject);
    enemyAi.GetComponent<NetworkIdentity>().AssignClientAuthority(sender);
  }

  protected static void InvokeUserCode_CmdSpawnEnemy__String__Vector3__UInt16__Int16__NetworkConnectionToClient(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSpawnEnemy called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdSpawnEnemy__String__Vector3__UInt16__Int16__NetworkConnectionToClient(reader.ReadString(), reader.ReadVector3(), reader.ReadUShort(), reader.ReadShort(), senderConnection);
  }

  protected void UserCode_CmdPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32(
    short x,
    short y,
    short z,
    byte variation,
    int id,
    short scene,
    byte[] meta,
    int playerID)
  {
    this.RpcPlaceDecoration(x, y, z, variation, id, scene, meta, playerID);
  }

  protected static void InvokeUserCode_CmdPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdPlaceDecoration called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32(reader.ReadShort(), reader.ReadShort(), reader.ReadShort(), NetworkReaderExtensions.ReadByte(reader), reader.ReadInt(), reader.ReadShort(), reader.ReadBytesAndSize(), reader.ReadInt());
  }

  protected void UserCode_RpcPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32(
    short x,
    short y,
    short z,
    byte variation,
    int id,
    short scene,
    byte[] meta,
    int playerID)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer) || !(bool) (UnityEngine.Object) networkGamePlayer || (UnityEngine.Object) networkGamePlayer.player == (UnityEngine.Object) Player.Instance)
      return;
    GameManager.SetDecorationFromRPC(new Vector3Int((int) x, (int) y, (int) z), variation, id, (int) scene, meta);
  }

  protected static void InvokeUserCode_RpcPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcPlaceDecoration called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32(reader.ReadShort(), reader.ReadShort(), reader.ReadShort(), NetworkReaderExtensions.ReadByte(reader), reader.ReadInt(), reader.ReadShort(), reader.ReadBytesAndSize(), reader.ReadInt());
  }

  protected void UserCode_CmdDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32(
    Vector3Int pos,
    Vector2Int size,
    short scene,
    int playerID)
  {
    this.RpcDeleteDecoration(pos, size, scene, playerID);
  }

  protected static void InvokeUserCode_CmdDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdDeleteDecoration called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32(reader.ReadVector3Int(), reader.ReadVector2Int(), reader.ReadShort(), reader.ReadInt());
  }

  protected void UserCode_RpcDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32(
    Vector3Int pos,
    Vector2Int size,
    short scene,
    int playerID)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer) || !(bool) (UnityEngine.Object) networkGamePlayer || (UnityEngine.Object) networkGamePlayer.player == (UnityEngine.Object) Player.Instance)
      return;
    SingletonBehaviour<GameManager>.Instance.DeleteDecorationFromRPC(pos, size, (int) scene);
  }

  protected static void InvokeUserCode_RpcDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcDeleteDecoration called on server.");
    else
      ((NetworkWorld) obj).UserCode_RpcDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32(reader.ReadVector3Int(), reader.ReadVector2Int(), reader.ReadShort(), reader.ReadInt());
  }

  protected void UserCode_CmdStartPartyEvent__Int32__Int32(int playerID, int partyEvent)
  {
    this.RPCStartPartyEvent(playerID, partyEvent);
  }

  protected static void InvokeUserCode_CmdStartPartyEvent__Int32__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdStartPartyEvent called on client.");
    else
      ((NetworkWorld) obj).UserCode_CmdStartPartyEvent__Int32__Int32(reader.ReadInt(), reader.ReadInt());
  }

  protected void UserCode_RPCStartPartyEvent__Int32__Int32(int playerID, int partyEvent)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer) || !(bool) (UnityEngine.Object) networkGamePlayer || (UnityEngine.Object) networkGamePlayer.player == (UnityEngine.Object) Player.Instance)
      return;
    Action action = (Action) null;
    string str = "";
    switch (partyEvent)
    {
      case 1:
        str = "Someone has begun the Slime Boss.\nWould you like to join?";
        action = (Action) (() =>
        {
          Player.Instance.CancelOutOfEverythingAndPrepareForCutscene();
          Player.Instance.partyState = (sbyte) -partyEvent;
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(119.625f, 89.62579f), "ForestG", (UnityAction) (() =>
          {
            SlimeBossCutscene objectOfType = UnityEngine.Object.FindObjectOfType<SlimeBossCutscene>();
            if (!(bool) (UnityEngine.Object) objectOfType || objectOfType == null)
              return;
            objectOfType.Begin();
          }));
        });
        break;
      case 2:
        str = "Someone has begun the Arena.\nWould you like to join?";
        action = (Action) (() =>
        {
          Player.Instance.CancelOutOfEverythingAndPrepareForCutscene();
          Player.Instance.partyState = (sbyte) -partyEvent;
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(149.25f, 259.8618f), "Arena", (UnityAction) (() =>
          {
            ArenaBossStartCutscene objectOfType = UnityEngine.Object.FindObjectOfType<ArenaBossStartCutscene>();
            if (!(bool) (UnityEngine.Object) objectOfType)
              return;
            objectOfType.start = true;
            objectOfType?.Begin();
          }));
        });
        break;
    }
    Action<string, Action> onStartPartyEvent = GlobalEvents.OnStartPartyEvent;
    if (onStartPartyEvent == null)
      return;
    onStartPartyEvent(str, action);
  }

  protected static void InvokeUserCode_RPCStartPartyEvent__Int32__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RPCStartPartyEvent called on server.");
    else
      ((NetworkWorld) obj).UserCode_RPCStartPartyEvent__Int32__Int32(reader.ReadInt(), reader.ReadInt());
  }

  static NetworkWorld()
  {
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSetProgressBoolWorldRPC(System.String,System.Boolean)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSetProgressBoolWorldRPC__String__Boolean), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSetProgressFloatWorldRPC(System.String,System.Single)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSetProgressFloatWorldRPC__String__Single), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSetProgressStringWorldRPC(System.String,System.String)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSetProgressStringWorldRPC__String__String), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSetProgressIntWorldRPC(System.String,System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSetProgressIntWorldRPC__String__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdAddCoinsRPC(UnityEngine.Vector3Int,System.Int32,Wish.MoneySource)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdAddCoinsRPC__Vector3Int__Int32__MoneySource), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdAddOrbsRPC(UnityEngine.Vector3Int,System.Int32,Wish.MoneySource)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdAddOrbsRPC__Vector3Int__Int32__MoneySource), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdAddTicketsRPC(UnityEngine.Vector3Int,System.Int32,Wish.MoneySource)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdAddTicketsRPC__Vector3Int__Int32__MoneySource), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdRequestFunction(System.UInt16,System.String,Mirror.NetworkConnectionToClient)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdRequestFunction__UInt16__String__NetworkConnectionToClient), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSpawnPickup(System.Single,System.Single,System.Byte[],System.UInt16,System.Boolean,System.Single,System.Byte,System.Single,System.Single,System.Int32,System.Int16)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSpawnPickup__Single__Single__Byte\u005B\u005D__UInt16__Boolean__Single__Byte__Single__Single__Int32__Int16), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSpawnBoss(System.String,UnityEngine.Vector3,System.Int16,Mirror.NetworkConnectionToClient)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSpawnBoss__String__Vector3__Int16__NetworkConnectionToClient), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdSpawnEnemy(System.String,UnityEngine.Vector3,System.UInt16,System.Int16,Mirror.NetworkConnectionToClient)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdSpawnEnemy__String__Vector3__UInt16__Int16__NetworkConnectionToClient), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdPlaceDecoration(System.Int16,System.Int16,System.Int16,System.Byte,System.Int32,System.Int16,System.Byte[],System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdDeleteDecoration(UnityEngine.Vector3Int,UnityEngine.Vector2Int,System.Int16,System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::CmdStartPartyEvent(System.Int32,System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_CmdStartPartyEvent__Int32__Int32), false);
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcSetProgressBoolWorldRPC(System.String,System.Boolean)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcSetProgressBoolWorldRPC__String__Boolean));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcSetProgressFloatWorldRPC(System.String,System.Single)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcSetProgressFloatWorldRPC__String__Single));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcSetProgressStringWorldRPC(System.String,System.String)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcSetProgressStringWorldRPC__String__String));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcSetProgressIntWorldRPC(System.String,System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcSetProgressIntWorldRPC__String__Int32));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcAddCoinsRPC(System.Int32,System.Int32,System.Int32,System.Int32,Wish.MoneySource)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcAddCoinsRPC__Int32__Int32__Int32__Int32__MoneySource));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcAddOrbsRPC(System.Int32,System.Int32,System.Int32,System.Int32,Wish.MoneySource)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcAddOrbsRPC__Int32__Int32__Int32__Int32__MoneySource));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcAddTicketsRPC(System.Int32,System.Int32,System.Int32,System.Int32,Wish.MoneySource)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcAddTicketsRPC__Int32__Int32__Int32__Int32__MoneySource));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcPlaceDecoration(System.Int16,System.Int16,System.Int16,System.Byte,System.Int32,System.Int16,System.Byte[],System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcPlaceDecoration__Int16__Int16__Int16__Byte__Int32__Int16__Byte\u005B\u005D__Int32));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcDeleteDecoration(UnityEngine.Vector3Int,UnityEngine.Vector2Int,System.Int16,System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcDeleteDecoration__Vector3Int__Vector2Int__Int16__Int32));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RPCStartPartyEvent(System.Int32,System.Int32)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RPCStartPartyEvent__Int32__Int32));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkWorld), "System.Void Wish.NetworkWorld::RpcAcceptFunctionRequest(Mirror.NetworkConnection,System.UInt16)", new RemoteCallDelegate(NetworkWorld.InvokeUserCode_RpcAcceptFunctionRequest__NetworkConnection__UInt16));
  }

  public override bool SerializeSyncVars(NetworkWriter writer, bool forceAll)
  {
    bool flag = base.SerializeSyncVars(writer, forceAll);
    if (forceAll)
    {
      writer.WriteVector2Int(this.day);
      return true;
    }
    writer.WriteULong(this.syncVarDirtyBits);
    if (((long) this.syncVarDirtyBits & 1L) != 0L)
    {
      writer.WriteVector2Int(this.day);
      flag = true;
    }
    return flag;
  }

  public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
  {
    base.DeserializeSyncVars(reader, initialState);
    if (initialState)
    {
      this.GeneratedSyncVarDeserialize<Vector2Int>(ref this.day, (Action<Vector2Int, Vector2Int>) null, reader.ReadVector2Int());
    }
    else
    {
      if (((long) reader.ReadULong() & 1L) == 0L)
        return;
      this.GeneratedSyncVarDeserialize<Vector2Int>(ref this.day, (Action<Vector2Int, Vector2Int>) null, reader.ReadVector2Int());
    }
  }
}
