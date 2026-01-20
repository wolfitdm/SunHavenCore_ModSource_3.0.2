// Decompiled with JetBrains decompiler
// Type: Wish.NetworkBoss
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

public class NetworkBoss : NetworkBehaviour
{
  private Boss boss;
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
    this.boss = this.GetComponent<Boss>();
    if (GameManager.Multiplayer)
    {
      Boss boss1 = this.boss;
      boss1.onReceiveDamage = boss1.onReceiveDamage + (UnityAction<DamageInfo>) (x => this.CmdReceiveDamage(x, Player.Instance.ID));
      Boss boss2 = this.boss;
      boss2.onDisable = boss2.onDisable + new UnityAction(this.RequestTransferOwnership);
      this.boss.OnAttack += new UnityAction<int, byte[]>(this.CmdAttack);
      this.boss.OnBossChangeState += new UnityAction(this.CmdChangePhase);
      this.boss.maxHealth = this.boss.Health * this.boss.NumberOfPlayersMultiplier();
      this.boss.currentHealth = this.boss.maxHealth;
    }
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) this.boss || !GameManager.Multiplayer)
      return;
    this.boss.IsOwner = this.hasAuthority;
    if (SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) this.scene))
      this.boss.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) this.scene].sceneName;
    if (this.hasAuthority)
    {
      int num;
      if (!SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this.boss.Scene, out num) || num == (int) this.scene)
        return;
      this.CmdUpdateScene((short) SceneSettingsManager.Instance.sceneIndexDictionary[this.boss.Scene]);
    }
    else
    {
      this.boss.animation = (int) this.animation;
      this.boss.SetAIState(this.aiState);
      this.boss.targetVelocity = this.targetVelocity;
      this.boss.FacingDirection = this.facingDirection;
    }
  }

  private void OnDestroy() => NetworkServer.Destroy(this.gameObject);

  public override void OnStartClient()
  {
    this.boss = this.GetComponent<Boss>();
    UnityAction<ushort, AI> onAiInitialized = AI.onAIInitialized;
    if (onAiInitialized == null)
      return;
    onAiInitialized((ushort) this.boss.partyEventID, (AI) this.boss);
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdUpdateScene(short scene)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteShort(scene);
    this.SendCommandInternal("System.Void Wish.NetworkBoss::CmdUpdateScene(System.Int16)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdReceiveDamage(DamageInfo damageInfo, int player)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    GeneratedNetworkCode._Write_Wish\u002EDamageInfo((NetworkWriter) writer, damageInfo);
    writer.WriteInt(player);
    this.SendCommandInternal("System.Void Wish.NetworkBoss::CmdReceiveDamage(Wish.DamageInfo,System.Int32)", (NetworkWriter) writer, 0, false);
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
    this.SendRPCInternal("System.Void Wish.NetworkBoss::RpcReceiveDamage(System.Single,UnityEngine.Vector3,UnityEngine.Vector3,System.Single,System.Byte,System.Boolean,System.Boolean,System.Int32)", (NetworkWriter) writer, 0, true);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdAttack(int attack, byte[] meta)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(attack);
    writer.WriteBytesAndSize(meta);
    this.SendCommandInternal("System.Void Wish.NetworkBoss::CmdAttack(System.Int32,System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcAttack(int attack, byte[] meta)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(attack);
    writer.WriteBytesAndSize(meta);
    this.SendRPCInternal("System.Void Wish.NetworkBoss::RpcAttack(System.Int32,System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Command(channel = 0, requiresAuthority = false)]
  public void CmdChangePhase()
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    this.SendCommandInternal("System.Void Wish.NetworkBoss::CmdChangePhase()", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcChangePhase()
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    this.SendRPCInternal("System.Void Wish.NetworkBoss::RpcChangePhase()", (NetworkWriter) writer, 0, false);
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
    this.SendCommandInternal("System.Void Wish.NetworkBoss::CmdTransferOwnership()", (NetworkWriter) writer, 0, false);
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

  protected void UserCode_CmdUpdateScene__Int16(short scene) => this.Networkscene = scene;

  protected static void InvokeUserCode_CmdUpdateScene__Int16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateScene called on client.");
    else
      ((NetworkBoss) obj).UserCode_CmdUpdateScene__Int16(reader.ReadShort());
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
      ((NetworkBoss) obj).UserCode_CmdReceiveDamage__DamageInfo__Int32(GeneratedNetworkCode._Read_Wish\u002EDamageInfo(reader), reader.ReadInt());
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
    this.boss.SendDamage(damage, hitPoint, direction, knockback, (DamageType) damageType, stun, crit, player1.transform, this.hasAuthority, (int) NetworkLobbyManager.Instance.GamePlayers[player].scene == (int) ScenePortalManager.ActiveSceneIndex);
  }

  protected static void InvokeUserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcReceiveDamage called on server.");
    else
      ((NetworkBoss) obj).UserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32(reader.ReadFloat(), reader.ReadVector3(), reader.ReadVector3(), reader.ReadFloat(), NetworkReaderExtensions.ReadByte(reader), reader.ReadBool(), reader.ReadBool(), reader.ReadInt());
  }

  protected void UserCode_CmdAttack__Int32__Byte\u005B\u005D(int attack, byte[] meta)
  {
    this.RpcAttack(attack, meta);
  }

  protected static void InvokeUserCode_CmdAttack__Int32__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAttack called on client.");
    else
      ((NetworkBoss) obj).UserCode_CmdAttack__Int32__Byte\u005B\u005D(reader.ReadInt(), reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcAttack__Int32__Byte\u005B\u005D(int attack, byte[] meta)
  {
    this.boss.BossAttack(attack, ref meta);
  }

  protected static void InvokeUserCode_RpcAttack__Int32__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAttack called on server.");
    else
      ((NetworkBoss) obj).UserCode_RpcAttack__Int32__Byte\u005B\u005D(reader.ReadInt(), reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdChangePhase() => this.RpcChangePhase();

  protected static void InvokeUserCode_CmdChangePhase(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdChangePhase called on client.");
    else
      ((NetworkBoss) obj).UserCode_CmdChangePhase();
  }

  protected void UserCode_RpcChangePhase() => this.boss.ChangePhase();

  protected static void InvokeUserCode_RpcChangePhase(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcChangePhase called on server.");
    else
      ((NetworkBoss) obj).UserCode_RpcChangePhase();
  }

  protected void UserCode_CmdTransferOwnership()
  {
    Debug.Log((object) ("Attempt to transfer ownership " + this.name));
    foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
    {
      Debug.Log((object) $"Player scene {networkGamePlayer.scene} Boss scene {(ValueType) (short) SceneSettingsManager.Instance.sceneIndexDictionary[this.boss.Scene]}");
      if (this.connectionToClient != networkGamePlayer.connectionToClient && (int) networkGamePlayer.scene == (int) (short) SceneSettingsManager.Instance.sceneIndexDictionary[this.boss.Scene] && Mathf.Abs((int) networkGamePlayer.partyState) == this.boss.partyEventID)
      {
        Debug.Log((object) "Transfered");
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
      ((NetworkBoss) obj).UserCode_CmdTransferOwnership();
  }

  static NetworkBoss()
  {
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::CmdUpdateScene(System.Int16)", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_CmdUpdateScene__Int16), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::CmdReceiveDamage(Wish.DamageInfo,System.Int32)", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_CmdReceiveDamage__DamageInfo__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::CmdAttack(System.Int32,System.Byte[])", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_CmdAttack__Int32__Byte\u005B\u005D), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::CmdChangePhase()", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_CmdChangePhase), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::CmdTransferOwnership()", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_CmdTransferOwnership), false);
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::RpcReceiveDamage(System.Single,UnityEngine.Vector3,UnityEngine.Vector3,System.Single,System.Byte,System.Boolean,System.Boolean,System.Int32)", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_RpcReceiveDamage__Single__Vector3__Vector3__Single__Byte__Boolean__Boolean__Int32));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::RpcAttack(System.Int32,System.Byte[])", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_RpcAttack__Int32__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkBoss), "System.Void Wish.NetworkBoss::RpcChangePhase()", new RemoteCallDelegate(NetworkBoss.InvokeUserCode_RpcChangePhase));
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
