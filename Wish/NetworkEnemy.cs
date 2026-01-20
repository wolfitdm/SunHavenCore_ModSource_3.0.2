// Decompiled with JetBrains decompiler
// Type: Wish.NetworkEnemy
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Mirror;
using Mirror.RemoteCalls;
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NetworkEnemy : NetworkBehaviour
{
  private EnemyAI enemy;
  [SyncVar]
  public short scene;
  [SyncVar]
  public Direction facingDirection;
  [SyncVar]
  public AIState aiState;
  [SyncVar]
  public Vector2 targetVelocity;
  [SyncVar]
  public byte animation;
  [SyncVar]
  public ushort id;

  private void Awake()
  {
    this.enemy = this.GetComponent<EnemyAI>();
    if (GameManager.Multiplayer)
    {
      this.enemy.onReceiveDamage += (UnityAction<DamageInfo>) (x => this.CmdReceiveDamage(x, Player.Instance.ID));
      EnemyAI enemy = this.enemy;
      enemy.onDisable = enemy.onDisable + new UnityAction(this.RequestTransferOwnership);
    }
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) this.enemy || !GameManager.Multiplayer)
      return;
    this.enemy.IsOwner = this.hasAuthority;
    if (SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) this.scene))
      this.enemy.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) this.scene].sceneName;
    if (this.hasAuthority)
    {
      if (this.enemy.FacingDirection != this.facingDirection)
        this.CmdUpdateFacingDirection(this.enemy.FacingDirection);
      if (this.enemy.AIState != this.aiState)
        this.CmdUpdateAIState(this.enemy.AIState);
      if (this.enemy.targetVelocity != this.targetVelocity)
        this.CmdUpdateTargetVelocity(this.enemy.targetVelocity);
      if (this.enemy.animation != (int) this.animation)
        this.CmdUpdateAnimation((byte) this.enemy.animation);
      int num;
      if (!SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this.enemy.Scene, out num) || num == (int) this.scene)
        return;
      this.CmdUpdateScene((short) SceneSettingsManager.Instance.sceneIndexDictionary[this.enemy.Scene]);
    }
    else
    {
      this.enemy.animation = (int) this.animation;
      this.enemy.SetAIState(this.aiState);
      this.enemy.targetVelocity = this.targetVelocity;
      this.enemy.FacingDirection = this.facingDirection;
    }
  }

  private void OnDestroy() => NetworkServer.Destroy(this.gameObject);

  public override void OnStartClient()
  {
    this.enemy.SetID(this.id);
    UnityAction<ushort, AI> onAiInitialized = AI.onAIInitialized;
    if (onAiInitialized == null)
      return;
    onAiInitialized(this.id, (AI) this.enemy);
  }

  [Command(channel = 1, requiresAuthority = false)]
  private void CmdUpdateFacingDirection(Direction direction)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    GeneratedNetworkCode._Write_Direction((NetworkWriter) writer, direction);
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdUpdateFacingDirection(Direction)", (NetworkWriter) writer, 1, false);
    NetworkWriterPool.Return(writer);
  }

  public void HandleDirectionChange(Direction oldValue, Direction newValue)
  {
    if (this.hasAuthority)
      return;
    this.enemy.FacingDirection = newValue;
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdUpdateScene(short scene)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteShort(scene);
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdUpdateScene(System.Int16)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public void HandleSceneChange(short oldValue, short newValue)
  {
    if (this.hasAuthority || !SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) newValue))
      return;
    this.enemy.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) newValue].sceneName;
  }

  [Command(channel = 1, requiresAuthority = false)]
  private void CmdUpdateTargetVelocity(Vector2 targetVelocity)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2(targetVelocity);
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdUpdateTargetVelocity(UnityEngine.Vector2)", (NetworkWriter) writer, 1, false);
    NetworkWriterPool.Return(writer);
  }

  public void HandleTargetVelocityChange(Vector2 oldValue, Vector2 newValue)
  {
    if (this.hasAuthority)
      return;
    this.enemy.targetVelocity = newValue;
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdUpdateAnimation(byte animation)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    NetworkWriterExtensions.WriteByte(writer, animation);
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdUpdateAnimation(System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public void HandleAnimationChange(byte oldValue, byte newValue)
  {
    if (this.hasAuthority)
      return;
    this.enemy.animation = (int) this.animation;
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdUpdateAIState(AIState aiState)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    GeneratedNetworkCode._Write_Wish\u002EAIState((NetworkWriter) writer, aiState);
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdUpdateAIState(Wish.AIState)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public void HandleAIStateChange(AIState oldValue, AIState newValue)
  {
    if (this.hasAuthority)
      return;
    Debug.Log((object) ("Set AI State " + newValue.ToString()));
    this.enemy.SetAIState(newValue);
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdReceiveDamage(DamageInfo damageInfo, int player)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    GeneratedNetworkCode._Write_Wish\u002EDamageInfo((NetworkWriter) writer, damageInfo);
    writer.WriteInt(player);
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdReceiveDamage(Wish.DamageInfo,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc]
  public void RpcReceiveDamage(
    float damage,
    Vector3 hitPoint,
    Vector3 direction,
    float knockback,
    byte damageType,
    bool stun,
    bool crit,
    int player)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteFloat(damage);
    writer.WriteVector3(hitPoint);
    writer.WriteVector3(direction);
    writer.WriteFloat(knockback);
    NetworkWriterExtensions.WriteByte(writer, damageType);
    writer.WriteBool(stun);
    writer.WriteBool(crit);
    writer.WriteInt(player);
    this.SendRPCInternal("System.Void Wish.NetworkEnemy::RpcReceiveDamage(System.Single,UnityEngine.Vector3,UnityEngine.Vector3,System.Single,System.Byte,System.Boolean,System.Boolean,System.Int32)", (NetworkWriter) writer, 0, true);
    NetworkWriterPool.Return(writer);
  }

  public void RequestTransferOwnership()
  {
    if (!this.hasAuthority)
      return;
    this.CmdTransferOwnership();
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdTransferOwnership()
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    this.SendCommandInternal("System.Void Wish.NetworkEnemy::CmdTransferOwnership()", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void MirrorProcessed()
  {
  }

  public short Networkscene
  {
    get => this.scene;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<short>(value, ref this.scene, 1UL, (Action<short, short>) null);
    }
  }

  public Direction NetworkfacingDirection
  {
    get => this.facingDirection;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Direction>(value, ref this.facingDirection, 2UL, (Action<Direction, Direction>) null);
    }
  }

  public AIState NetworkaiState
  {
    get => this.aiState;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<AIState>(value, ref this.aiState, 4UL, (Action<AIState, AIState>) null);
    }
  }

  public Vector2 NetworktargetVelocity
  {
    get => this.targetVelocity;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Vector2>(value, ref this.targetVelocity, 8UL, (Action<Vector2, Vector2>) null);
    }
  }

  public byte Networkanimation
  {
    get => this.animation;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<byte>(value, ref this.animation, 16UL /*0x10*/, (Action<byte, byte>) null);
    }
  }

  public ushort Networkid
  {
    get => this.id;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<ushort>(value, ref this.id, 32UL /*0x20*/, (Action<ushort, ushort>) null);
    }
  }

  protected void UserCode_CmdUpdateFacingDirection__Direction(Direction direction)
  {
    this.NetworkfacingDirection = direction;
  }

  protected static void InvokeUserCode_CmdUpdateFacingDirection__Direction(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateFacingDirection called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdUpdateFacingDirection__Direction(GeneratedNetworkCode._Read_Direction(reader));
  }

  protected void UserCode_CmdUpdateScene__Int16(short scene) => this.Networkscene = scene;

  protected static void InvokeUserCode_CmdUpdateScene__Int16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateScene called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdUpdateScene__Int16(reader.ReadShort());
  }

  protected void UserCode_CmdUpdateTargetVelocity__Vector2(Vector2 targetVelocity)
  {
    this.NetworktargetVelocity = targetVelocity;
  }

  protected static void InvokeUserCode_CmdUpdateTargetVelocity__Vector2(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateTargetVelocity called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdUpdateTargetVelocity__Vector2(reader.ReadVector2());
  }

  protected void UserCode_CmdUpdateAnimation__Byte(byte animation)
  {
    this.Networkanimation = animation;
  }

  protected static void InvokeUserCode_CmdUpdateAnimation__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateAnimation called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdUpdateAnimation__Byte(NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdUpdateAIState__AIState(AIState aiState)
  {
    this.NetworkaiState = aiState;
  }

  protected static void InvokeUserCode_CmdUpdateAIState__AIState(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateAIState called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdUpdateAIState__AIState(GeneratedNetworkCode._Read_Wish\u002EAIState(reader));
  }

  protected void UserCode_CmdReceiveDamage__DamageInfo__Int32(DamageInfo damageInfo, int player)
  {
    this.RpcReceiveDamage(damageInfo.damage, damageInfo.hitPoint, damageInfo.direction, damageInfo.knockBack, (byte) damageInfo.damageType, damageInfo.stun, damageInfo.crit, player);
  }

  protected static void InvokeUserCode_CmdReceiveDamage__DamageInfo__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdReceiveDamage called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdReceiveDamage__DamageInfo__Int32(GeneratedNetworkCode._Read_Wish\u002EDamageInfo(reader), reader.ReadInt());
  }

  protected void UserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32(
    float damage,
    Vector3 hitPoint,
    Vector3 direction,
    float knockback,
    byte damageType,
    bool stun,
    bool crit,
    int player)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(player, out networkGamePlayer))
      return;
    Player player1 = networkGamePlayer.player;
    if (!((UnityEngine.Object) player1 != (UnityEngine.Object) Player.Instance))
      return;
    this.enemy.SendDamage(damage, hitPoint, direction, knockback, (DamageType) damageType, stun, crit, player1.transform, this.hasAuthority, (int) NetworkLobbyManager.Instance.GamePlayers[player].scene == (int) ScenePortalManager.ActiveSceneIndex);
  }

  protected static void InvokeUserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcReceiveDamage called on server.");
    else
      ((NetworkEnemy) obj).UserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32(reader.ReadFloat(), reader.ReadVector3(), reader.ReadVector3(), reader.ReadFloat(), NetworkReaderExtensions.ReadByte(reader), reader.ReadBool(), reader.ReadBool(), reader.ReadInt());
  }

  protected void UserCode_CmdTransferOwnership()
  {
    foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
    {
      if (this.connectionToClient != networkGamePlayer.connectionToClient && (int) networkGamePlayer.scene == (int) (short) SceneSettingsManager.Instance.sceneIndexDictionary[this.enemy.Scene])
      {
        this.netIdentity.RemoveClientAuthority();
        this.netIdentity.AssignClientAuthority(networkGamePlayer.connectionToClient);
        return;
      }
    }
    NetworkServer.Destroy(this.gameObject);
  }

  protected static void InvokeUserCode_CmdTransferOwnership(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdTransferOwnership called on client.");
    else
      ((NetworkEnemy) obj).UserCode_CmdTransferOwnership();
  }

  static NetworkEnemy()
  {
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdUpdateFacingDirection(Direction)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdUpdateFacingDirection__Direction), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdUpdateScene(System.Int16)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdUpdateScene__Int16), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdUpdateTargetVelocity(UnityEngine.Vector2)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdUpdateTargetVelocity__Vector2), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdUpdateAnimation(System.Byte)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdUpdateAnimation__Byte), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdUpdateAIState(Wish.AIState)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdUpdateAIState__AIState), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdReceiveDamage(Wish.DamageInfo,System.Int32)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdReceiveDamage__DamageInfo__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::CmdTransferOwnership()", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_CmdTransferOwnership), false);
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkEnemy), "System.Void Wish.NetworkEnemy::RpcReceiveDamage(System.Single,UnityEngine.Vector3,UnityEngine.Vector3,System.Single,System.Byte,System.Boolean,System.Boolean,System.Int32)", new RemoteCallDelegate(NetworkEnemy.InvokeUserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32));
  }

  public override bool SerializeSyncVars(NetworkWriter writer, bool forceAll)
  {
    bool flag = base.SerializeSyncVars(writer, forceAll);
    if (forceAll)
    {
      writer.WriteShort(this.scene);
      GeneratedNetworkCode._Write_Direction(writer, this.facingDirection);
      GeneratedNetworkCode._Write_Wish\u002EAIState(writer, this.aiState);
      writer.WriteVector2(this.targetVelocity);
      NetworkWriterExtensions.WriteByte(writer, this.animation);
      writer.WriteUShort(this.id);
      return true;
    }
    writer.WriteULong(this.syncVarDirtyBits);
    if (((long) this.syncVarDirtyBits & 1L) != 0L)
    {
      writer.WriteShort(this.scene);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 2L) != 0L)
    {
      GeneratedNetworkCode._Write_Direction(writer, this.facingDirection);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 4L) != 0L)
    {
      GeneratedNetworkCode._Write_Wish\u002EAIState(writer, this.aiState);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 8L) != 0L)
    {
      writer.WriteVector2(this.targetVelocity);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 16L /*0x10*/) != 0L)
    {
      NetworkWriterExtensions.WriteByte(writer, this.animation);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 32L /*0x20*/) != 0L)
    {
      writer.WriteUShort(this.id);
      flag = true;
    }
    return flag;
  }

  public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
  {
    base.DeserializeSyncVars(reader, initialState);
    if (initialState)
    {
      this.GeneratedSyncVarDeserialize<short>(ref this.scene, (Action<short, short>) null, reader.ReadShort());
      this.GeneratedSyncVarDeserialize<Direction>(ref this.facingDirection, (Action<Direction, Direction>) null, GeneratedNetworkCode._Read_Direction(reader));
      this.GeneratedSyncVarDeserialize<AIState>(ref this.aiState, (Action<AIState, AIState>) null, GeneratedNetworkCode._Read_Wish\u002EAIState(reader));
      this.GeneratedSyncVarDeserialize<Vector2>(ref this.targetVelocity, (Action<Vector2, Vector2>) null, reader.ReadVector2());
      this.GeneratedSyncVarDeserialize<byte>(ref this.animation, (Action<byte, byte>) null, NetworkReaderExtensions.ReadByte(reader));
      this.GeneratedSyncVarDeserialize<ushort>(ref this.id, (Action<ushort, ushort>) null, reader.ReadUShort());
    }
    else
    {
      long num = (long) reader.ReadULong();
      if ((num & 1L) != 0L)
        this.GeneratedSyncVarDeserialize<short>(ref this.scene, (Action<short, short>) null, reader.ReadShort());
      if ((num & 2L) != 0L)
        this.GeneratedSyncVarDeserialize<Direction>(ref this.facingDirection, (Action<Direction, Direction>) null, GeneratedNetworkCode._Read_Direction(reader));
      if ((num & 4L) != 0L)
        this.GeneratedSyncVarDeserialize<AIState>(ref this.aiState, (Action<AIState, AIState>) null, GeneratedNetworkCode._Read_Wish\u002EAIState(reader));
      if ((num & 8L) != 0L)
        this.GeneratedSyncVarDeserialize<Vector2>(ref this.targetVelocity, (Action<Vector2, Vector2>) null, reader.ReadVector2());
      if ((num & 16L /*0x10*/) != 0L)
        this.GeneratedSyncVarDeserialize<byte>(ref this.animation, (Action<byte, byte>) null, NetworkReaderExtensions.ReadByte(reader));
      if ((num & 32L /*0x20*/) == 0L)
        return;
      this.GeneratedSyncVarDeserialize<ushort>(ref this.id, (Action<ushort, ushort>) null, reader.ReadUShort());
    }
  }
}
