// Decompiled with JetBrains decompiler
// Type: Wish.NetworkGamePlayer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Mirror;
using Mirror.RemoteCalls;
using PSS;
using QFSW.QC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class NetworkGamePlayer : NetworkBehaviour
{
  public Player player;
  [SyncVar(hook = "HandleDirectionChange")]
  public Direction facingDirection;
  [SyncVar(hook = "HandleTargetVelocityChange")]
  public Vector3 targetVelocity;
  [SyncVar(hook = "HandleInputChange")]
  public Vector2 input;
  [SyncVar(hook = "HandleGroundedChange")]
  public bool grounded;
  [SyncVar(hook = "HandleSceneChange")]
  public short scene;
  [SyncVar(hook = "HandleEmoteChange")]
  public byte emote;
  [SyncVar(hook = "HandleCompleteOvernightChange")]
  public bool completeOvernight;
  [SyncVar(hook = "HandleSleepingChange")]
  public bool sleeping;
  [SyncVar(hook = "HandleAbleToSleepChange")]
  public bool ableToSleep;
  [SyncVar]
  public string playerName;
  [SyncVar]
  public sbyte partyState;
  [SyncVar(hook = "HandleReadyStateChange")]
  public bool isFullyInitialized;
  public readonly SyncDictionary<int, int> multiplayerNodes = new SyncDictionary<int, int>();
  public readonly SyncDictionary<int, int> levels = new SyncDictionary<int, int>();
  private NetworkLobbyManager room;
  protected bool initialized;
  private bool loadingMount;

  public event Action<int> OnSceneChanged;

  private NetworkLobbyManager Room
  {
    get
    {
      return (UnityEngine.Object) this.room != (UnityEngine.Object) null ? this.room : (this.room = NetworkManager.singleton as NetworkLobbyManager);
    }
  }

  private bool SameScene
  {
    get
    {
      return this.scene > (short) 0 && (int) this.scene == (int) ScenePortalManager.ActiveSceneIndex && !SingletonBehaviour<DayCycle>.Instance.MiddleOfNight;
    }
  }

  private void Awake() => UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);

  public void HandleReadyStateChange(bool oldValue, bool newValue)
  {
    if (!(!this.hasAuthority & newValue) || !this.initialized)
      return;
    this.StartCoroutine(this.DelayedSetInitialData());
  }

  private IEnumerator DelayedSetInitialData()
  {
    yield return (object) new WaitForSeconds(0.1f);
    if (this.IsPlayerFullyReady())
      this.SetInitialData();
  }

  private bool IsPlayerFullyReady()
  {
    return this.initialized && (UnityEngine.Object) this.player != (UnityEngine.Object) null && (UnityEngine.Object) this.player.PlayerInventory != (UnityEngine.Object) null && this.player.PlayerInventory.Items != null && this.player.PlayerInventory.Items.Count > 0 && (UnityEngine.Object) SingletonBehaviour<GameSave>.Instance != (UnityEngine.Object) null && SingletonBehaviour<GameSave>.Instance.CurrentSave != null;
  }

  public void Initialize()
  {
    this.player.ID = (int) this.netIdentity.netId;
    this.player.onChangeMount += new UnityAction<int>(this.CmdChangeMount);
    this.player.onSetPet += new UnityAction<PetItem>(this.SendSpawnPet);
    this.player.onSetSpell1 += (UnityAction<ushort>) (id => this.CmdUpdateUseItem(id, (byte) 1));
    this.player.onSetSpell2 += (UnityAction<ushort>) (id => this.CmdUpdateUseItem(id, (byte) 2));
    this.player.onSetSpell3 += (UnityAction<ushort>) (id => this.CmdUpdateUseItem(id, (byte) 3));
    this.player.onSetSpell4 += (UnityAction<ushort>) (id => this.CmdUpdateUseItem(id, (byte) 4));
    this.player.onSetUseItem += (UnityAction<ushort>) (id => this.CmdUpdateUseItem(id, (byte) 0));
    Player.useEvent += (UnityAction<Vector2, byte[]>) ((pos, meta) => this.CmdUseEvent(pos, meta, (byte) 0));
    Player.spell1Event += (UnityAction<Vector2, byte[]>) ((pos, meta) => this.CmdUseEvent(pos, meta, (byte) 1));
    Player.spell2Event += (UnityAction<Vector2, byte[]>) ((pos, meta) => this.CmdUseEvent(pos, meta, (byte) 2));
    Player.spell3Event += (UnityAction<Vector2, byte[]>) ((pos, meta) => this.CmdUseEvent(pos, meta, (byte) 3));
    Player.spell4Event += (UnityAction<Vector2, byte[]>) ((pos, meta) => this.CmdUseEvent(pos, meta, (byte) 4));
    GameManager.onDecorationMetaUpdated += new UnityAction<Vector3Int, short, byte[]>(this.CmdDecorationMetaUpdated);
    TileManager.onFarm += new UnityAction<Vector2Int, short, byte>(this.CmdSendFarmTile);
    TileManager.onPlaceTile += new UnityAction<Vector2Int, short, byte>(this.CmdPlaceTile);
    Axe.onAxeHit += new UnityAction<Vector3Int, Vector2, short, bool>(this.CmdAxeHit);
    Pickaxe.onPickaxeHit += new UnityAction<Vector3Int, Vector2, short, bool>(this.CmdPickaxeHit);
    Player.onAirSkip += new UnityAction(this.CmdFlashJump);
    AnimalSpawnItem.onCreateAnimal += new UnityAction<AnimalPositionData>(this.CreateAnimal);
    PetSpawnItem.onCreatePet += new UnityAction<PetPositionData>(this.CreatePet);
    NPCManager.onDeletePet += new UnityAction<PetPositionData>(this.DeletePet);
    NPCManager.onDeleteAnimal += new UnityAction<AnimalPositionData>(this.DeleteAnimal);
    Animal.onAnimalEvent += new UnityAction<AnimalPositionData, AnimalEventType>(this.AnimalEvent);
    Pet.onPetEvent += new UnityAction<PetPositionData, AnimalEventType>(this.PetEvent);
    ForageTree.onShakeTree += new UnityAction<Vector3Int, short, byte[]>(this.CmdShakeTree);
    QuantumConsole.Instance.onSentText += new UnityAction<string>(this.SendPlayerChatMessage);
    SkillNode.onSetSkillNode += new UnityAction<int, int>(this.CmdSkillNodeActive);
    CharacterData.onLevelUp += new UnityAction<ProfessionType, int>(this.SetLevel);
    this.initialized = true;
  }

  [ClientRpc]
  public void RPCSetInitialData()
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RPCSetInitialData()", (NetworkWriter) writer, 0, true);
    NetworkWriterPool.Return(writer);
  }

  public void SetInitialData()
  {
    if (!this.IsPlayerFullyReady())
    {
      Debug.LogWarning((object) $"Player {this.netId} not fully ready for SetInitialData, skipping");
    }
    else
    {
      try
      {
        this.CmdUpdateUseItem((ushort) this.player.Item, (byte) 0);
        this.CmdUpdateUseItem((ushort) this.player.Spell1Item, (byte) 1);
        this.CmdUpdateUseItem((ushort) this.player.Spell2Item, (byte) 2);
        this.CmdUpdateUseItem((ushort) this.player.Spell3Item, (byte) 3);
        this.CmdUpdateUseItem((ushort) this.player.Spell4Item, (byte) 4);
        this.SendSpawnPet((bool) (UnityEngine.Object) this.player.PlayerPet ? this.player.PlayerPet.petItem : new PetItem(-1));
        ushort hat = 0;
        ushort chest = 0;
        ushort pants = 0;
        ushort gloves = 0;
        ushort back = 0;
        try
        {
          hat = this.player.PlayerInventory.GetArmorID(ArmorType.Hat);
          chest = this.player.PlayerInventory.GetArmorID(ArmorType.Chest);
          pants = this.player.PlayerInventory.GetArmorID(ArmorType.Pants);
          gloves = this.player.PlayerInventory.GetArmorID(ArmorType.Gloves);
          back = this.player.PlayerInventory.GetArmorID(ArmorType.Back);
        }
        catch (Exception ex)
        {
          Debug.LogWarning((object) $"Failed to get armor IDs for player {this.netId}: {ex.Message}");
        }
        this.CmdUpdateStyle(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StyleDataAsString(), hat, chest, pants, gloves, back);
        this.CmdSetRace(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race);
        this.CmdChatMessage($"{SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName} {ScriptLocalization.Connect}ed!");
        this.CmdJoinNotification(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName);
        this.CmdSetPlayerName(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Error in SetInitialData for player {this.netId}: {ex.Message}");
      }
    }
  }

  public void SendInitialSkillNodesAndLevels()
  {
    foreach (SkillNode[] skillNodeArray in Player.Instance.GetComponentInChildren<Skills>()._professionNodeDictionary.Values)
    {
      foreach (SkillNode skillNode in skillNodeArray)
      {
        if ((bool) (UnityEngine.Object) skillNode && skillNode.multiplayer && skillNode.active)
          this.CmdSkillNodeActive(skillNode.nodeName.GetStableHashCode(), skillNode.NodeAmount);
      }
    }
    foreach (KeyValuePair<ProfessionType, Profession> profession in GameSave.CurrentCharacter.Professions)
      this.SetLevel(profession.Key, profession.Value.level);
  }

  public override void OnStartClient()
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    if (!GameManager.Multiplayer)
      return;
    if (this.hasAuthority)
    {
      if (!GameManager.initialized)
      {
        GameManager.onGameManagerInitialized += (UnityAction) (() =>
        {
          this.player.InitializeAsOwner(true);
          this.StartCoroutine(this.WaitForFullInitializationThenSendData());
        });
      }
      else
      {
        this.player.InitializeAsOwner(true);
        this.StartCoroutine(this.WaitForFullInitializationThenSendData());
      }
      this.Initialize();
      NetworkClient.connection.Send<PlayerEnteredWorld>(new PlayerEnteredWorld());
    }
    else
      this.player.InitializeAsClient();
    this.Room.GamePlayers.Add((int) this.netIdentity.netId, this);
  }

  private IEnumerator WaitForFullInitializationThenSendData()
  {
    yield return (object) new WaitForFixedUpdate();
    yield return (object) new WaitForFixedUpdate();
    while (!this.IsPlayerFullyReady())
      yield return (object) new WaitForFixedUpdate();
    this.NetworkisFullyInitialized = true;
    this.SetInitialData();
    this.SendInitialSkillNodesAndLevels();
  }

  public override void OnStopClient()
  {
    if (!GameManager.Multiplayer)
      return;
    this.Room.GamePlayers.Remove((int) this.netId);
    Debug.Log((object) "Stopped Client");
  }

  private void OnDestroy() => Debug.Log((object) "Destroyed");

  private void Update()
  {
    if (!GameManager.Multiplayer)
      return;
    if (this.hasAuthority)
    {
      if (this.player.facingDirection != this.facingDirection)
        this.CmdUpdateFacingDirection(this.player.facingDirection);
      if (this.player.targetVelocity != this.targetVelocity)
        this.CmdUpdateTargetVelocity((Vector2) this.player.targetVelocity);
      if (Utilities.FixedFrameCount() % 50 == 2)
        this.CmdUpdateStyle(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StyleDataAsString(), this.player.PlayerInventory.GetArmorID(ArmorType.Hat), this.player.PlayerInventory.GetArmorID(ArmorType.Chest), this.player.PlayerInventory.GetArmorID(ArmorType.Pants), this.player.PlayerInventory.GetArmorID(ArmorType.Gloves), this.player.PlayerInventory.GetArmorID(ArmorType.Back));
      if (this.player.input != this.input)
        this.CmdUpdateInput(this.player.input);
      if (this.player.Grounded != this.grounded)
        this.CmdUpdateGrounded(this.player.Grounded);
      short scene = Cutscene.InInstancedCustcene || this.player.InMineCart ? (short) -1 : ScenePortalManager.ActiveSceneIndex;
      if ((int) scene != (int) this.scene)
        this.CmdUpdateScene(scene);
      if ((int) this.player.partyState != (int) this.partyState)
        this.CmdUpdatePartyState(this.player.partyState);
      if ((int) this.player.emote != (int) this.emote)
        this.CmdUpdateEmote(this.player.emote);
      if (this.player.CompleteOvernight != this.completeOvernight)
        this.CmdCompleteOvernight(this.player.CompleteOvernight);
      if (this.player.Sleeping != this.sleeping)
        this.CmdSleeping(this.player.Sleeping);
      if (this.player.ReadyToSleep == this.ableToSleep)
        return;
      this.CmdAbleToSleep(this.player.ReadyToSleep);
    }
    else
    {
      this.player.SetGraphicsActive(this.SameScene);
      if (!(bool) (UnityEngine.Object) this.player.PlayerPet)
        return;
      this.player.PlayerPet.Graphics.gameObject.SetActive(this.SameScene);
    }
  }

  [Mirror.Command(channel = 1)]
  private void CmdUpdateFacingDirection(Direction direction)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    GeneratedNetworkCode._Write_Direction((NetworkWriter) writer, direction);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateFacingDirection(Direction)", (NetworkWriter) writer, 1);
    NetworkWriterPool.Return(writer);
  }

  public void HandleDirectionChange(Direction oldValue, Direction newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.facingDirection = newValue;
  }

  [Mirror.Command(channel = 1)]
  private void CmdUpdateTargetVelocity(Vector2 vel)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2(vel);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateTargetVelocity(UnityEngine.Vector2)", (NetworkWriter) writer, 1);
    NetworkWriterPool.Return(writer);
  }

  public void HandleTargetVelocityChange(Vector3 oldValue, Vector3 newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.targetVelocity = newValue;
  }

  [Mirror.Command(channel = 1)]
  private void CmdUpdateStyle(
    string style,
    ushort hat,
    ushort chest,
    ushort pants,
    ushort gloves,
    ushort back)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(style);
    writer.WriteUShort(hat);
    writer.WriteUShort(chest);
    writer.WriteUShort(pants);
    writer.WriteUShort(gloves);
    writer.WriteUShort(back);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateStyle(System.String,System.UInt16,System.UInt16,System.UInt16,System.UInt16,System.UInt16)", (NetworkWriter) writer, 1);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcStyleChange(
    string style,
    ushort hat,
    ushort chest,
    ushort pants,
    ushort gloves,
    ushort back)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(style);
    writer.WriteUShort(hat);
    writer.WriteUShort(chest);
    writer.WriteUShort(pants);
    writer.WriteUShort(gloves);
    writer.WriteUShort(back);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcStyleChange(System.String,System.UInt16,System.UInt16,System.UInt16,System.UInt16,System.UInt16)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 1)]
  private void CmdUpdateInput(Vector2 input)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2(input);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateInput(UnityEngine.Vector2)", (NetworkWriter) writer, 1);
    NetworkWriterPool.Return(writer);
  }

  public void HandleInputChange(Vector2 oldValue, Vector2 newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.input = newValue;
  }

  [Mirror.Command(channel = 1)]
  private void CmdUpdateGrounded(bool grounded)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBool(grounded);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateGrounded(System.Boolean)", (NetworkWriter) writer, 1);
    NetworkWriterPool.Return(writer);
  }

  public void HandleGroundedChange(bool oldValue, bool newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.Grounded = newValue;
  }

  [Mirror.Command(channel = 0)]
  private void CmdUpdateScene(short scene)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteShort(scene);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateScene(System.Int16)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  public void HandleSceneChange(short oldValue, short newValue)
  {
    Action<int> onSceneChanged = this.OnSceneChanged;
    if (onSceneChanged == null)
      return;
    onSceneChanged((int) newValue);
  }

  [Mirror.Command(channel = 0)]
  private void CmdUpdatePartyState(sbyte bossState)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteSByte(bossState);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdatePartyState(System.SByte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdUpdateEmote(byte emote)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    NetworkWriterExtensions.WriteByte(writer, emote);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateEmote(System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  public void HandleEmoteChange(byte oldValue, byte newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.emote = newValue;
  }

  [Mirror.Command(channel = 0)]
  private void CmdCompleteOvernight(bool completeOvernightSleep)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBool(completeOvernightSleep);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdCompleteOvernight(System.Boolean)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  public void HandleCompleteOvernightChange(bool oldValue, bool newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.CompleteOvernight = newValue;
  }

  [Mirror.Command(channel = 0)]
  private void CmdSleeping(bool sleeping)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBool(sleeping);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSleeping(System.Boolean)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  public void HandleSleepingChange(bool oldValue, bool newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.Sleeping = newValue;
  }

  [Mirror.Command(channel = 0)]
  private void CmdAbleToSleep(bool ableToSleep)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBool(ableToSleep);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdAbleToSleep(System.Boolean)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  public void HandleAbleToSleepChange(bool oldValue, bool newValue)
  {
    if (this.hasAuthority)
      return;
    this.player.AbleToSleep = newValue;
  }

  [Mirror.Command(channel = 0)]
  public void CmdUpdateUseItem(ushort itemID, byte index)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteUShort(itemID);
    NetworkWriterExtensions.WriteByte(writer, index);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUpdateUseItem(System.UInt16,System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcUpdateUseItem(ushort itemID, byte index)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteUShort(itemID);
    NetworkWriterExtensions.WriteByte(writer, index);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcUpdateUseItem(System.UInt16,System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  public void CmdUseEvent(Vector2 position, byte[] meta, byte index)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2(position);
    writer.WriteBytesAndSize(meta);
    NetworkWriterExtensions.WriteByte(writer, index);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdUseEvent(UnityEngine.Vector2,System.Byte[],System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcUseEvent(Vector2 position, byte[] meta, byte index)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2(position);
    writer.WriteBytesAndSize(meta);
    NetworkWriterExtensions.WriteByte(writer, index);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcUseEvent(UnityEngine.Vector2,System.Byte[],System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public void SendSpawnPet(PetItem petItem)
  {
    this.CmdSpawnPet(ZeroFormatterSerializer.Serialize<PetItem>(petItem));
  }

  [Mirror.Command(channel = 0)]
  private void CmdSpawnPet(byte[] petItem)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petItem);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSpawnPet(System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RPCSpawnPet(byte[] petItem)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petItem);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RPCSpawnPet(System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdChangeMount(int mountID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(mountID);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdChangeMount(System.Int32)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RPCChangeMount(short mount)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteShort(mount);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RPCChangeMount(System.Int16)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdDecorationMetaUpdated(Vector3Int pos, short scene, byte[] meta)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(pos);
    writer.WriteShort(scene);
    writer.WriteBytesAndSize(meta);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdDecorationMetaUpdated(UnityEngine.Vector3Int,System.Int16,System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcDecorationMetaUpdated(Vector3Int pos, short scene, byte[] meta)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(pos);
    writer.WriteShort(scene);
    writer.WriteBytesAndSize(meta);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcDecorationMetaUpdated(UnityEngine.Vector3Int,System.Int16,System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdSendFarmTile(Vector2Int position, short scene, byte tileType)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2Int(position);
    writer.WriteShort(scene);
    NetworkWriterExtensions.WriteByte(writer, tileType);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSendFarmTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcSendFarmTile(Vector2Int position, short scene, byte tileType)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2Int(position);
    writer.WriteShort(scene);
    NetworkWriterExtensions.WriteByte(writer, tileType);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcSendFarmTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdPlaceTile(Vector2Int position, short scene, byte tileType)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2Int(position);
    writer.WriteShort(scene);
    NetworkWriterExtensions.WriteByte(writer, tileType);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdPlaceTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcPlaceTile(Vector2Int position, short scene, byte tileType)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector2Int(position);
    writer.WriteShort(scene);
    NetworkWriterExtensions.WriteByte(writer, tileType);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcPlaceTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdAxeHit(Vector3Int position, Vector2 power, short scene, bool crit)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(position);
    writer.WriteVector2(power);
    writer.WriteShort(scene);
    writer.WriteBool(crit);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdAxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcAxeHit(Vector3Int position, Vector2 power, short scene, bool crit)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(position);
    writer.WriteVector2(power);
    writer.WriteShort(scene);
    writer.WriteBool(crit);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcAxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdPickaxeHit(Vector3Int position, Vector2 power, short scene, bool crit)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(position);
    writer.WriteVector2(power);
    writer.WriteShort(scene);
    writer.WriteBool(crit);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdPickaxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcPickaxeHit(Vector3Int position, Vector2 power, short scene, bool crit)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(position);
    writer.WriteVector2(power);
    writer.WriteShort(scene);
    writer.WriteBool(crit);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcPickaxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdFlashJump()
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdFlashJump()", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcFlashJump()
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcFlashJump()", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void CreateAnimal(AnimalPositionData animalData)
  {
    this.CmdCreateAnimal(ZeroFormatterSerializer.Serialize<AnimalPositionData>(animalData));
  }

  [Mirror.Command(channel = 0)]
  private void CmdCreateAnimal(byte[] animalData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(animalData);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdCreateAnimal(System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcCreateAnimal(byte[] animalData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(animalData);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcCreateAnimal(System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void CreatePet(PetPositionData petData)
  {
    this.CmdCreatePet(ZeroFormatterSerializer.Serialize<PetPositionData>(petData));
  }

  [Mirror.Command(channel = 0)]
  private void CmdCreatePet(byte[] petData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petData);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdCreatePet(System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcCreatePet(byte[] petData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petData);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcCreatePet(System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void DeleteAnimal(AnimalPositionData animalData)
  {
    this.CmdDeleteAnimal(ZeroFormatterSerializer.Serialize<AnimalPositionData>(animalData));
  }

  [Mirror.Command(channel = 0)]
  private void CmdDeleteAnimal(byte[] animalData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(animalData);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdDeleteAnimal(System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcDeleteAnimal(byte[] animalData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(animalData);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcDeleteAnimal(System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void DeletePet(PetPositionData petData)
  {
    this.CmdDeletePet(ZeroFormatterSerializer.Serialize<PetPositionData>(petData));
  }

  [Mirror.Command(channel = 0)]
  private void CmdDeletePet(byte[] petData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petData);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdDeletePet(System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcDeletePet(byte[] petData)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petData);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcDeletePet(System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void AnimalEvent(AnimalPositionData animalPositionData, AnimalEventType eventType)
  {
    this.CmdAnimalEvent(ZeroFormatterSerializer.Serialize<AnimalPositionData>(animalPositionData), (byte) eventType);
  }

  [Mirror.Command(channel = 0)]
  private void CmdAnimalEvent(byte[] animalPositionData, byte eventType)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(animalPositionData);
    NetworkWriterExtensions.WriteByte(writer, eventType);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdAnimalEvent(System.Byte[],System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcAnimalEvent(byte[] animalData, byte animalEvent)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(animalData);
    NetworkWriterExtensions.WriteByte(writer, animalEvent);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcAnimalEvent(System.Byte[],System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void PetEvent(PetPositionData petPositionData, AnimalEventType eventType)
  {
    this.CmdPetEvent(ZeroFormatterSerializer.Serialize<PetPositionData>(petPositionData), (byte) eventType);
  }

  [Mirror.Command(channel = 0)]
  private void CmdPetEvent(byte[] petPositionData, byte eventType)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petPositionData);
    NetworkWriterExtensions.WriteByte(writer, eventType);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdPetEvent(System.Byte[],System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcPetEvent(byte[] petData, byte animalEvent)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteBytesAndSize(petData);
    NetworkWriterExtensions.WriteByte(writer, animalEvent);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcPetEvent(System.Byte[],System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdShakeTree(Vector3Int position, short scene, byte[] meta)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(position);
    writer.WriteShort(scene);
    writer.WriteBytesAndSize(meta);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdShakeTree(UnityEngine.Vector3Int,System.Int16,System.Byte[])", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcShakeTree(Vector3Int position, short scene, byte[] meta)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteVector3Int(position);
    writer.WriteShort(scene);
    writer.WriteBytesAndSize(meta);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcShakeTree(UnityEngine.Vector3Int,System.Int16,System.Byte[])", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void SendPlayerChatMessage(string message)
  {
    this.CmdPlayerChatMessage(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName, message);
  }

  [Mirror.Command(channel = 0)]
  private void CmdPlayerChatMessage(string name, string message)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(name);
    writer.WriteString(message);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdPlayerChatMessage(System.String,System.String)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = true)]
  private void RpcPlayerChatMessage(string characterName, string message)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(characterName);
    writer.WriteString(message);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcPlayerChatMessage(System.String,System.String)", (NetworkWriter) writer, 0, true);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdChatMessage(string message)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(message);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdChatMessage(System.String)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcChatMessage(string message)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(message);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcChatMessage(System.String)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdJoinNotification(string message)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(message);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdJoinNotification(System.String)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcJoinNotificatoin(string message)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(message);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcJoinNotificatoin(System.String)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  private void CmdSetPlayerName(string playerName)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteString(playerName);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSetPlayerName(System.String)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0, requiresAuthority = false)]
  private void CmdSkillNodeActive(int node, int active)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(node);
    writer.WriteInt(active);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSkillNodeActive(System.Int32,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  private void SetLevel(ProfessionType profession, int level)
  {
    this.CmdSetLevel((int) profession, level);
  }

  [Mirror.Command(channel = 0, requiresAuthority = false)]
  private void CmdSetLevel(int profession, int level)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(profession);
    writer.WriteInt(level);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSetLevel(System.Int32,System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [Mirror.Command(channel = 0)]
  public void CmdSetRace(byte race)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    NetworkWriterExtensions.WriteByte(writer, race);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdSetRace(System.Byte)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcSetRace(byte race)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    NetworkWriterExtensions.WriteByte(writer, race);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcSetRace(System.Byte)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public void AddEXP(ProfessionType professionType, float amount)
  {
    this.CmdAddEXP((byte) professionType, amount);
  }

  [Mirror.Command(channel = 0)]
  public void CmdAddEXP(byte professionType, float amount)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    NetworkWriterExtensions.WriteByte(writer, professionType);
    writer.WriteFloat(amount);
    this.SendCommandInternal("System.Void Wish.NetworkGamePlayer::CmdAddEXP(System.Byte,System.Single)", (NetworkWriter) writer, 0);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc(includeOwner = false)]
  public void RpcAddEXP(byte professionType, float amount)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    NetworkWriterExtensions.WriteByte(writer, professionType);
    writer.WriteFloat(amount);
    this.SendRPCInternal("System.Void Wish.NetworkGamePlayer::RpcAddEXP(System.Byte,System.Single)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  public NetworkGamePlayer()
  {
    this.InitSyncObject((SyncObject) this.multiplayerNodes);
    this.InitSyncObject((SyncObject) this.levels);
  }

  private void MirrorProcessed()
  {
  }

  public Direction NetworkfacingDirection
  {
    get => this.facingDirection;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Direction>(value, ref this.facingDirection, 1UL, new Action<Direction, Direction>(this.HandleDirectionChange));
    }
  }

  public Vector3 NetworktargetVelocity
  {
    get => this.targetVelocity;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Vector3>(value, ref this.targetVelocity, 2UL, new Action<Vector3, Vector3>(this.HandleTargetVelocityChange));
    }
  }

  public Vector2 Networkinput
  {
    get => this.input;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Vector2>(value, ref this.input, 4UL, new Action<Vector2, Vector2>(this.HandleInputChange));
    }
  }

  public bool Networkgrounded
  {
    get => this.grounded;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<bool>(value, ref this.grounded, 8UL, new Action<bool, bool>(this.HandleGroundedChange));
    }
  }

  public short Networkscene
  {
    get => this.scene;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<short>(value, ref this.scene, 16UL /*0x10*/, new Action<short, short>(this.HandleSceneChange));
    }
  }

  public byte Networkemote
  {
    get => this.emote;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<byte>(value, ref this.emote, 32UL /*0x20*/, new Action<byte, byte>(this.HandleEmoteChange));
    }
  }

  public bool NetworkcompleteOvernight
  {
    get => this.completeOvernight;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<bool>(value, ref this.completeOvernight, 64UL /*0x40*/, new Action<bool, bool>(this.HandleCompleteOvernightChange));
    }
  }

  public bool Networksleeping
  {
    get => this.sleeping;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<bool>(value, ref this.sleeping, 128UL /*0x80*/, new Action<bool, bool>(this.HandleSleepingChange));
    }
  }

  public bool NetworkableToSleep
  {
    get => this.ableToSleep;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<bool>(value, ref this.ableToSleep, 256UL /*0x0100*/, new Action<bool, bool>(this.HandleAbleToSleepChange));
    }
  }

  public string NetworkplayerName
  {
    get => this.playerName;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<string>(value, ref this.playerName, 512UL /*0x0200*/, (Action<string, string>) null);
    }
  }

  public sbyte NetworkpartyState
  {
    get => this.partyState;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<sbyte>(value, ref this.partyState, 1024UL /*0x0400*/, (Action<sbyte, sbyte>) null);
    }
  }

  public bool NetworkisFullyInitialized
  {
    get => this.isFullyInitialized;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<bool>(value, ref this.isFullyInitialized, 2048UL /*0x0800*/, new Action<bool, bool>(this.HandleReadyStateChange));
    }
  }

  protected void UserCode_RPCSetInitialData() => this.SetInitialData();

  protected static void InvokeUserCode_RPCSetInitialData(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RPCSetInitialData called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RPCSetInitialData();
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
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateFacingDirection__Direction(GeneratedNetworkCode._Read_Direction(reader));
  }

  protected void UserCode_CmdUpdateTargetVelocity__Vector2(Vector2 vel)
  {
    this.NetworktargetVelocity = (Vector3) vel;
  }

  protected static void InvokeUserCode_CmdUpdateTargetVelocity__Vector2(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateTargetVelocity called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateTargetVelocity__Vector2(reader.ReadVector2());
  }

  protected void UserCode_CmdUpdateStyle__String__UInt16__UInt16__UInt16__UInt16__UInt16(
    string style,
    ushort hat,
    ushort chest,
    ushort pants,
    ushort gloves,
    ushort back)
  {
    this.RpcStyleChange(style, hat, chest, pants, gloves, back);
  }

  protected static void InvokeUserCode_CmdUpdateStyle__String__UInt16__UInt16__UInt16__UInt16__UInt16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateStyle called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateStyle__String__UInt16__UInt16__UInt16__UInt16__UInt16(reader.ReadString(), reader.ReadUShort(), reader.ReadUShort(), reader.ReadUShort(), reader.ReadUShort(), reader.ReadUShort());
  }

  protected void UserCode_RpcStyleChange__String__UInt16__UInt16__UInt16__UInt16__UInt16(
    string style,
    ushort hat,
    ushort chest,
    ushort pants,
    ushort gloves,
    ushort back)
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<CharacterClothingStyles>.Instance || !(bool) (UnityEngine.Object) this.player || !(bool) (UnityEngine.Object) this.player.AnimationLayers)
      return;
    SingletonBehaviour<CharacterClothingStyles>.Instance.SetCharacterStyles(this.player.AnimationLayers, style);
    this.player.AnimationLayers.EquipArmor(ArmorType.Hat, (int) hat);
    this.player.AnimationLayers.EquipArmor(ArmorType.Chest, (int) chest);
    this.player.AnimationLayers.EquipArmor(ArmorType.Pants, (int) pants);
    this.player.AnimationLayers.EquipArmor(ArmorType.Gloves, (int) gloves);
    this.player.AnimationLayers.EquipArmor(ArmorType.Back, (int) back);
    this.player.AnimationLayers.LateUpdate();
  }

  protected static void InvokeUserCode_RpcStyleChange__String__UInt16__UInt16__UInt16__UInt16__UInt16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcStyleChange called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcStyleChange__String__UInt16__UInt16__UInt16__UInt16__UInt16(reader.ReadString(), reader.ReadUShort(), reader.ReadUShort(), reader.ReadUShort(), reader.ReadUShort(), reader.ReadUShort());
  }

  protected void UserCode_CmdUpdateInput__Vector2(Vector2 input) => this.Networkinput = input;

  protected static void InvokeUserCode_CmdUpdateInput__Vector2(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateInput called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateInput__Vector2(reader.ReadVector2());
  }

  protected void UserCode_CmdUpdateGrounded__Boolean(bool grounded)
  {
    this.Networkgrounded = grounded;
  }

  protected static void InvokeUserCode_CmdUpdateGrounded__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateGrounded called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateGrounded__Boolean(reader.ReadBool());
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
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateScene__Int16(reader.ReadShort());
  }

  protected void UserCode_CmdUpdatePartyState__SByte(sbyte bossState)
  {
    this.NetworkpartyState = bossState;
  }

  protected static void InvokeUserCode_CmdUpdatePartyState__SByte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdatePartyState called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdatePartyState__SByte(reader.ReadSByte());
  }

  protected void UserCode_CmdUpdateEmote__Byte(byte emote) => this.Networkemote = emote;

  protected static void InvokeUserCode_CmdUpdateEmote__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateEmote called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateEmote__Byte(NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdCompleteOvernight__Boolean(bool completeOvernightSleep)
  {
    this.NetworkcompleteOvernight = completeOvernightSleep;
  }

  protected static void InvokeUserCode_CmdCompleteOvernight__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdCompleteOvernight called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdCompleteOvernight__Boolean(reader.ReadBool());
  }

  protected void UserCode_CmdSleeping__Boolean(bool sleeping) => this.Networksleeping = sleeping;

  protected static void InvokeUserCode_CmdSleeping__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSleeping called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSleeping__Boolean(reader.ReadBool());
  }

  protected void UserCode_CmdAbleToSleep__Boolean(bool ableToSleep)
  {
    this.NetworkableToSleep = ableToSleep;
  }

  protected static void InvokeUserCode_CmdAbleToSleep__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAbleToSleep called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdAbleToSleep__Boolean(reader.ReadBool());
  }

  protected void UserCode_CmdUpdateUseItem__UInt16__Byte(ushort itemID, byte index)
  {
    this.RpcUpdateUseItem(itemID, index);
  }

  protected static void InvokeUserCode_CmdUpdateUseItem__UInt16__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUpdateUseItem called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUpdateUseItem__UInt16__Byte(reader.ReadUShort(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcUpdateUseItem__UInt16__Byte(ushort itemID, byte index)
  {
    if (index == (byte) 0)
      this.player.SetUseItem(itemID, 0, false);
    else
      this.player.SetSpell(itemID, (int) index, false);
  }

  protected static void InvokeUserCode_RpcUpdateUseItem__UInt16__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcUpdateUseItem called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcUpdateUseItem__UInt16__Byte(reader.ReadUShort(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdUseEvent__Vector2__Byte\u005B\u005D__Byte(
    Vector2 position,
    byte[] meta,
    byte index)
  {
    this.RpcUseEvent(position, meta, index);
  }

  protected static void InvokeUserCode_CmdUseEvent__Vector2__Byte\u005B\u005D__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdUseEvent called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdUseEvent__Vector2__Byte\u005B\u005D__Byte(reader.ReadVector2(), reader.ReadBytesAndSize(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcUseEvent__Vector2__Byte\u005B\u005D__Byte(
    Vector2 position,
    byte[] meta,
    byte index)
  {
    if (!this.SameScene)
      return;
    switch (index)
    {
      case 0:
        this.player.UseItem?.ReceiveUseEvent(position, meta);
        break;
      case 1:
        this.player.Spell1?.ReceiveUseEvent(position, meta);
        break;
      case 2:
        this.player.Spell2?.ReceiveUseEvent(position, meta);
        break;
      case 3:
        this.player.Spell3?.ReceiveUseEvent(position, meta);
        break;
      case 4:
        this.player.Spell4?.ReceiveUseEvent(position, meta);
        break;
    }
  }

  protected static void InvokeUserCode_RpcUseEvent__Vector2__Byte\u005B\u005D__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcUseEvent called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcUseEvent__Vector2__Byte\u005B\u005D__Byte(reader.ReadVector2(), reader.ReadBytesAndSize(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdSpawnPet__Byte\u005B\u005D(byte[] petItem)
  {
    this.RPCSpawnPet(petItem);
  }

  protected static void InvokeUserCode_CmdSpawnPet__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSpawnPet called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSpawnPet__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_RPCSpawnPet__Byte\u005B\u005D(byte[] petItem)
  {
    SingletonBehaviour<PetManager>.Instance.SpawnPet(this.player, ZeroFormatterSerializer.Deserialize<PetItem>(petItem));
  }

  protected static void InvokeUserCode_RPCSpawnPet__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RPCSpawnPet called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RPCSpawnPet__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdChangeMount__Int32(int mountID)
  {
    this.RPCChangeMount((short) mountID);
  }

  protected static void InvokeUserCode_CmdChangeMount__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdChangeMount called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdChangeMount__Int32(reader.ReadInt());
  }

  protected void UserCode_RPCChangeMount__Int16(short mount)
  {
    int mountID = (int) mount;
    if (mountID == 0)
    {
      this.player.UnMount();
      this.loadingMount = false;
    }
    else
    {
      this.loadingMount = true;
      Database.GetData<ItemData>(mountID, (Action<ItemData>) (data =>
      {
        if (!this.loadingMount)
          return;
        if ((UnityEngine.Object) data.useItem != (UnityEngine.Object) null && data.useItem is MountWhistle useItem2)
        {
          this.player.ChangeMount(useItem2.mount, mountID);
          this.player.SummonMount();
        }
        this.loadingMount = false;
      }));
    }
  }

  protected static void InvokeUserCode_RPCChangeMount__Int16(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RPCChangeMount called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RPCChangeMount__Int16(reader.ReadShort());
  }

  protected void UserCode_CmdDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D(
    Vector3Int pos,
    short scene,
    byte[] meta)
  {
    this.RpcDecorationMetaUpdated(pos, scene, meta);
  }

  protected static void InvokeUserCode_CmdDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdDecorationMetaUpdated called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D(reader.ReadVector3Int(), reader.ReadShort(), reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D(
    Vector3Int pos,
    short scene,
    byte[] meta)
  {
    SingletonBehaviour<GameManager>.Instance.UpdateDecorationMetaFromRPC(pos, (int) scene, meta);
  }

  protected static void InvokeUserCode_RpcDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcDecorationMetaUpdated called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D(reader.ReadVector3Int(), reader.ReadShort(), reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdSendFarmTile__Vector2Int__Int16__Byte(
    Vector2Int position,
    short scene,
    byte tileType)
  {
    this.RpcSendFarmTile(position, scene, tileType);
  }

  protected static void InvokeUserCode_CmdSendFarmTile__Vector2Int__Int16__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSendFarmTile called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSendFarmTile__Vector2Int__Int16__Byte(reader.ReadVector2Int(), reader.ReadShort(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcSendFarmTile__Vector2Int__Int16__Byte(
    Vector2Int position,
    short scene,
    byte tileType)
  {
    SingletonBehaviour<TileManager>.Instance.SetFarmTileFromRPC(position, scene, (FarmingTileInfo) tileType);
  }

  protected static void InvokeUserCode_RpcSendFarmTile__Vector2Int__Int16__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcSendFarmTile called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcSendFarmTile__Vector2Int__Int16__Byte(reader.ReadVector2Int(), reader.ReadShort(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdPlaceTile__Vector2Int__Int16__Byte(
    Vector2Int position,
    short scene,
    byte tileType)
  {
    this.RpcPlaceTile(position, scene, tileType);
  }

  protected static void InvokeUserCode_CmdPlaceTile__Vector2Int__Int16__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdPlaceTile called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdPlaceTile__Vector2Int__Int16__Byte(reader.ReadVector2Int(), reader.ReadShort(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcPlaceTile__Vector2Int__Int16__Byte(
    Vector2Int position,
    short scene,
    byte tileType)
  {
    SingletonBehaviour<TileManager>.Instance.SetTileFromRPC(position, scene, (TileInfo) tileType);
  }

  protected static void InvokeUserCode_RpcPlaceTile__Vector2Int__Int16__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcPlaceTile called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcPlaceTile__Vector2Int__Int16__Byte(reader.ReadVector2Int(), reader.ReadShort(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdAxeHit__Vector3Int__Vector2__Int16__Boolean(
    Vector3Int position,
    Vector2 power,
    short scene,
    bool crit)
  {
    this.RpcAxeHit(position, power, scene, crit);
  }

  protected static void InvokeUserCode_CmdAxeHit__Vector3Int__Vector2__Int16__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAxeHit called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdAxeHit__Vector3Int__Vector2__Int16__Boolean(reader.ReadVector3Int(), reader.ReadVector2(), reader.ReadShort(), reader.ReadBool());
  }

  protected void UserCode_RpcAxeHit__Vector3Int__Vector2__Int16__Boolean(
    Vector3Int position,
    Vector2 power,
    short scene,
    bool crit)
  {
    Tree tree;
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex && SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Tree>(position, out tree))
    {
      double num = (double) tree.Hit(power.x, this.transform.position, crit, false);
    }
    Wood wood;
    if ((int) scene != (int) ScenePortalManager.ActiveSceneIndex || !SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Wood>(position, out wood))
      return;
    wood.Hit(power.x, power.y, crit, false);
  }

  protected static void InvokeUserCode_RpcAxeHit__Vector3Int__Vector2__Int16__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAxeHit called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcAxeHit__Vector3Int__Vector2__Int16__Boolean(reader.ReadVector3Int(), reader.ReadVector2(), reader.ReadShort(), reader.ReadBool());
  }

  protected void UserCode_CmdPickaxeHit__Vector3Int__Vector2__Int16__Boolean(
    Vector3Int position,
    Vector2 power,
    short scene,
    bool crit)
  {
    this.RpcPickaxeHit(position, power, scene, crit);
  }

  protected static void InvokeUserCode_CmdPickaxeHit__Vector3Int__Vector2__Int16__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdPickaxeHit called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdPickaxeHit__Vector3Int__Vector2__Int16__Boolean(reader.ReadVector3Int(), reader.ReadVector2(), reader.ReadShort(), reader.ReadBool());
  }

  protected void UserCode_RpcPickaxeHit__Vector3Int__Vector2__Int16__Boolean(
    Vector3Int position,
    Vector2 power,
    short scene,
    bool crit)
  {
    Rock rock;
    if ((int) scene != (int) ScenePortalManager.ActiveSceneIndex || !SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Rock>(position, out rock))
      return;
    rock.Hit(power.x, power.y, crit, false);
  }

  protected static void InvokeUserCode_RpcPickaxeHit__Vector3Int__Vector2__Int16__Boolean(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcPickaxeHit called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcPickaxeHit__Vector3Int__Vector2__Int16__Boolean(reader.ReadVector3Int(), reader.ReadVector2(), reader.ReadShort(), reader.ReadBool());
  }

  protected void UserCode_CmdFlashJump() => this.RpcFlashJump();

  protected static void InvokeUserCode_CmdFlashJump(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdFlashJump called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdFlashJump();
  }

  protected void UserCode_RpcFlashJump()
  {
    if (!this.SameScene)
      return;
    this.player.AirSkip(0);
  }

  protected static void InvokeUserCode_RpcFlashJump(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcFlashJump called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcFlashJump();
  }

  protected void UserCode_CmdCreateAnimal__Byte\u005B\u005D(byte[] animalData)
  {
    this.RpcCreateAnimal(animalData);
  }

  protected static void InvokeUserCode_CmdCreateAnimal__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdCreateAnimal called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdCreateAnimal__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcCreateAnimal__Byte\u005B\u005D(byte[] animalData)
  {
    SingletonBehaviour<GameSave>.Instance.CreateAnimal(ZeroFormatterSerializer.Deserialize<AnimalPositionData>(animalData));
  }

  protected static void InvokeUserCode_RpcCreateAnimal__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcCreateAnimal called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcCreateAnimal__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdCreatePet__Byte\u005B\u005D(byte[] petData)
  {
    this.RpcCreatePet(petData);
  }

  protected static void InvokeUserCode_CmdCreatePet__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdCreatePet called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdCreatePet__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcCreatePet__Byte\u005B\u005D(byte[] petData)
  {
    SingletonBehaviour<GameSave>.Instance.CreatePet(ZeroFormatterSerializer.Deserialize<PetPositionData>(petData), fromLocal: false);
  }

  protected static void InvokeUserCode_RpcCreatePet__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcCreatePet called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcCreatePet__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdDeleteAnimal__Byte\u005B\u005D(byte[] animalData)
  {
    this.RpcDeleteAnimal(animalData);
  }

  protected static void InvokeUserCode_CmdDeleteAnimal__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdDeleteAnimal called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdDeleteAnimal__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcDeleteAnimal__Byte\u005B\u005D(byte[] animalData)
  {
    SingletonBehaviour<NPCManager>.Instance.DeleteAnimal(ZeroFormatterSerializer.Deserialize<AnimalPositionData>(animalData).uniqueID, false);
  }

  protected static void InvokeUserCode_RpcDeleteAnimal__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcDeleteAnimal called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcDeleteAnimal__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdDeletePet__Byte\u005B\u005D(byte[] petData)
  {
    this.RpcDeletePet(petData);
  }

  protected static void InvokeUserCode_CmdDeletePet__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdDeletePet called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdDeletePet__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcDeletePet__Byte\u005B\u005D(byte[] petData)
  {
    SingletonBehaviour<NPCManager>.Instance.DeletePet(ZeroFormatterSerializer.Deserialize<PetPositionData>(petData).uniqueID, false);
  }

  protected static void InvokeUserCode_RpcDeletePet__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcDeletePet called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcDeletePet__Byte\u005B\u005D(reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdAnimalEvent__Byte\u005B\u005D__Byte(
    byte[] animalPositionData,
    byte eventType)
  {
    this.RpcAnimalEvent(animalPositionData, eventType);
  }

  protected static void InvokeUserCode_CmdAnimalEvent__Byte\u005B\u005D__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAnimalEvent called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdAnimalEvent__Byte\u005B\u005D__Byte(reader.ReadBytesAndSize(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcAnimalEvent__Byte\u005B\u005D__Byte(
    byte[] animalData,
    byte animalEvent)
  {
    AnimalPositionData animalPositionData = ZeroFormatterSerializer.Deserialize<AnimalPositionData>(animalData);
    Animal animal = SingletonBehaviour<NPCManager>.Instance.GetAnimal(animalPositionData.uniqueID);
    if (!(bool) (UnityEngine.Object) animal)
      return;
    animal.SendPetEvent((AnimalEventType) animalEvent, animalPositionData.name, animalPositionData);
  }

  protected static void InvokeUserCode_RpcAnimalEvent__Byte\u005B\u005D__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAnimalEvent called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcAnimalEvent__Byte\u005B\u005D__Byte(reader.ReadBytesAndSize(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdPetEvent__Byte\u005B\u005D__Byte(
    byte[] petPositionData,
    byte eventType)
  {
    this.RpcPetEvent(petPositionData, eventType);
  }

  protected static void InvokeUserCode_CmdPetEvent__Byte\u005B\u005D__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdPetEvent called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdPetEvent__Byte\u005B\u005D__Byte(reader.ReadBytesAndSize(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcPetEvent__Byte\u005B\u005D__Byte(byte[] petData, byte animalEvent)
  {
    PetPositionData petPositionData = ZeroFormatterSerializer.Deserialize<PetPositionData>(petData);
    Pet pet = SingletonBehaviour<NPCManager>.Instance.GetPet(petPositionData.uniqueID);
    if (!(bool) (UnityEngine.Object) pet)
      return;
    pet.SendPetEvent((AnimalEventType) animalEvent, petPositionData.name);
  }

  protected static void InvokeUserCode_RpcPetEvent__Byte\u005B\u005D__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcPetEvent called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcPetEvent__Byte\u005B\u005D__Byte(reader.ReadBytesAndSize(), NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdShakeTree__Vector3Int__Int16__Byte\u005B\u005D(
    Vector3Int position,
    short scene,
    byte[] meta)
  {
    this.RpcShakeTree(position, scene, meta);
  }

  protected static void InvokeUserCode_CmdShakeTree__Vector3Int__Int16__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdShakeTree called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdShakeTree__Vector3Int__Int16__Byte\u005B\u005D(reader.ReadVector3Int(), reader.ReadShort(), reader.ReadBytesAndSize());
  }

  protected void UserCode_RpcShakeTree__Vector3Int__Int16__Byte\u005B\u005D(
    Vector3Int position,
    short scene,
    byte[] meta)
  {
    ForageTree forageTree;
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex && SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<ForageTree>(position, out forageTree))
    {
      forageTree.Shake(false);
      forageTree.SetMeta(new DecorationPositionData()
      {
        meta = meta
      });
    }
    else
      SingletonBehaviour<GameSave>.Instance.CurrentWorld.UpdateMeta((int) scene, position.x, position.y, position.z, meta);
  }

  protected static void InvokeUserCode_RpcShakeTree__Vector3Int__Int16__Byte\u005B\u005D(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcShakeTree called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcShakeTree__Vector3Int__Int16__Byte\u005B\u005D(reader.ReadVector3Int(), reader.ReadShort(), reader.ReadBytesAndSize());
  }

  protected void UserCode_CmdPlayerChatMessage__String__String(string name, string message)
  {
    this.RpcPlayerChatMessage(name, message);
  }

  protected static void InvokeUserCode_CmdPlayerChatMessage__String__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdPlayerChatMessage called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdPlayerChatMessage__String__String(reader.ReadString(), reader.ReadString());
  }

  protected void UserCode_RpcPlayerChatMessage__String__String(string characterName, string message)
  {
    this.player.DisplayChatBubble(message);
    this.player.SendChatMessage(characterName, message);
  }

  protected static void InvokeUserCode_RpcPlayerChatMessage__String__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcPlayerChatMessage called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcPlayerChatMessage__String__String(reader.ReadString(), reader.ReadString());
  }

  protected void UserCode_CmdChatMessage__String(string message) => this.RpcChatMessage(message);

  protected static void InvokeUserCode_CmdChatMessage__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdChatMessage called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdChatMessage__String(reader.ReadString());
  }

  protected void UserCode_RpcChatMessage__String(string message)
  {
    QuantumConsole.Instance.LogPlayerText(message);
  }

  protected static void InvokeUserCode_RpcChatMessage__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcChatMessage called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcChatMessage__String(reader.ReadString());
  }

  protected void UserCode_CmdJoinNotification__String(string message)
  {
    this.RpcJoinNotificatoin(message);
  }

  protected static void InvokeUserCode_CmdJoinNotification__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdJoinNotification called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdJoinNotification__String(reader.ReadString());
  }

  protected void UserCode_RpcJoinNotificatoin__String(string message)
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<NotificationStack>.Instance)
      return;
    this.StartCoroutine(SingletonBehaviour<NotificationStack>.Instance.PlayerJoinedNotification(message));
  }

  protected static void InvokeUserCode_RpcJoinNotificatoin__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcJoinNotificatoin called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcJoinNotificatoin__String(reader.ReadString());
  }

  protected void UserCode_CmdSetPlayerName__String(string playerName)
  {
    this.NetworkplayerName = playerName;
  }

  protected static void InvokeUserCode_CmdSetPlayerName__String(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetPlayerName called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSetPlayerName__String(reader.ReadString());
  }

  protected void UserCode_CmdSkillNodeActive__Int32__Int32(int node, int active)
  {
    int num1;
    int num2 = this.multiplayerNodes.TryGetValue(node, out num1) ? num1 : 0;
    this.multiplayerNodes[node] = Mathf.Max(0, num2 + active);
  }

  protected static void InvokeUserCode_CmdSkillNodeActive__Int32__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSkillNodeActive called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSkillNodeActive__Int32__Int32(reader.ReadInt(), reader.ReadInt());
  }

  protected void UserCode_CmdSetLevel__Int32__Int32(int profession, int level)
  {
    this.levels[profession] = level;
  }

  protected static void InvokeUserCode_CmdSetLevel__Int32__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetLevel called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSetLevel__Int32__Int32(reader.ReadInt(), reader.ReadInt());
  }

  protected void UserCode_CmdSetRace__Byte(byte race) => this.RpcSetRace(race);

  protected static void InvokeUserCode_CmdSetRace__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdSetRace called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdSetRace__Byte(NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_RpcSetRace__Byte(byte race) => this.player.AnimationLayers.race = race;

  protected static void InvokeUserCode_RpcSetRace__Byte(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcSetRace called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcSetRace__Byte(NetworkReaderExtensions.ReadByte(reader));
  }

  protected void UserCode_CmdAddEXP__Byte__Single(byte professionType, float amount)
  {
    this.RpcAddEXP(professionType, amount);
  }

  protected static void InvokeUserCode_CmdAddEXP__Byte__Single(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdAddEXP called on client.");
    else
      ((NetworkGamePlayer) obj).UserCode_CmdAddEXP__Byte__Single(NetworkReaderExtensions.ReadByte(reader), reader.ReadFloat());
  }

  protected void UserCode_RpcAddEXP__Byte__Single(byte professionType, float amount)
  {
    this.player.AddEXP((ProfessionType) professionType, amount);
  }

  protected static void InvokeUserCode_RpcAddEXP__Byte__Single(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RpcAddEXP called on server.");
    else
      ((NetworkGamePlayer) obj).UserCode_RpcAddEXP__Byte__Single(NetworkReaderExtensions.ReadByte(reader), reader.ReadFloat());
  }

  static NetworkGamePlayer()
  {
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateFacingDirection(Direction)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateFacingDirection__Direction), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateTargetVelocity(UnityEngine.Vector2)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateTargetVelocity__Vector2), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateStyle(System.String,System.UInt16,System.UInt16,System.UInt16,System.UInt16,System.UInt16)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateStyle__String__UInt16__UInt16__UInt16__UInt16__UInt16), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateInput(UnityEngine.Vector2)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateInput__Vector2), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateGrounded(System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateGrounded__Boolean), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateScene(System.Int16)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateScene__Int16), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdatePartyState(System.SByte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdatePartyState__SByte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateEmote(System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateEmote__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdCompleteOvernight(System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdCompleteOvernight__Boolean), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSleeping(System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSleeping__Boolean), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdAbleToSleep(System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdAbleToSleep__Boolean), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUpdateUseItem(System.UInt16,System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUpdateUseItem__UInt16__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdUseEvent(UnityEngine.Vector2,System.Byte[],System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdUseEvent__Vector2__Byte\u005B\u005D__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSpawnPet(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSpawnPet__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdChangeMount(System.Int32)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdChangeMount__Int32), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdDecorationMetaUpdated(UnityEngine.Vector3Int,System.Int16,System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSendFarmTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSendFarmTile__Vector2Int__Int16__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdPlaceTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdPlaceTile__Vector2Int__Int16__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdAxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdAxeHit__Vector3Int__Vector2__Int16__Boolean), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdPickaxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdPickaxeHit__Vector3Int__Vector2__Int16__Boolean), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdFlashJump()", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdFlashJump), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdCreateAnimal(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdCreateAnimal__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdCreatePet(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdCreatePet__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdDeleteAnimal(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdDeleteAnimal__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdDeletePet(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdDeletePet__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdAnimalEvent(System.Byte[],System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdAnimalEvent__Byte\u005B\u005D__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdPetEvent(System.Byte[],System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdPetEvent__Byte\u005B\u005D__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdShakeTree(UnityEngine.Vector3Int,System.Int16,System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdShakeTree__Vector3Int__Int16__Byte\u005B\u005D), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdPlayerChatMessage(System.String,System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdPlayerChatMessage__String__String), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdChatMessage(System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdChatMessage__String), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdJoinNotification(System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdJoinNotification__String), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSetPlayerName(System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSetPlayerName__String), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSkillNodeActive(System.Int32,System.Int32)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSkillNodeActive__Int32__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSetLevel(System.Int32,System.Int32)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSetLevel__Int32__Int32), false);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdSetRace(System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdSetRace__Byte), true);
    RemoteProcedureCalls.RegisterCommand(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::CmdAddEXP(System.Byte,System.Single)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_CmdAddEXP__Byte__Single), true);
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RPCSetInitialData()", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RPCSetInitialData));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcStyleChange(System.String,System.UInt16,System.UInt16,System.UInt16,System.UInt16,System.UInt16)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcStyleChange__String__UInt16__UInt16__UInt16__UInt16__UInt16));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcUpdateUseItem(System.UInt16,System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcUpdateUseItem__UInt16__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcUseEvent(UnityEngine.Vector2,System.Byte[],System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcUseEvent__Vector2__Byte\u005B\u005D__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RPCSpawnPet(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RPCSpawnPet__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RPCChangeMount(System.Int16)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RPCChangeMount__Int16));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcDecorationMetaUpdated(UnityEngine.Vector3Int,System.Int16,System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcDecorationMetaUpdated__Vector3Int__Int16__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcSendFarmTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcSendFarmTile__Vector2Int__Int16__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcPlaceTile(UnityEngine.Vector2Int,System.Int16,System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcPlaceTile__Vector2Int__Int16__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcAxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcAxeHit__Vector3Int__Vector2__Int16__Boolean));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcPickaxeHit(UnityEngine.Vector3Int,UnityEngine.Vector2,System.Int16,System.Boolean)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcPickaxeHit__Vector3Int__Vector2__Int16__Boolean));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcFlashJump()", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcFlashJump));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcCreateAnimal(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcCreateAnimal__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcCreatePet(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcCreatePet__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcDeleteAnimal(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcDeleteAnimal__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcDeletePet(System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcDeletePet__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcAnimalEvent(System.Byte[],System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcAnimalEvent__Byte\u005B\u005D__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcPetEvent(System.Byte[],System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcPetEvent__Byte\u005B\u005D__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcShakeTree(UnityEngine.Vector3Int,System.Int16,System.Byte[])", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcShakeTree__Vector3Int__Int16__Byte\u005B\u005D));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcPlayerChatMessage(System.String,System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcPlayerChatMessage__String__String));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcChatMessage(System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcChatMessage__String));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcJoinNotificatoin(System.String)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcJoinNotificatoin__String));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcSetRace(System.Byte)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcSetRace__Byte));
    RemoteProcedureCalls.RegisterRpc(typeof (NetworkGamePlayer), "System.Void Wish.NetworkGamePlayer::RpcAddEXP(System.Byte,System.Single)", new RemoteCallDelegate(NetworkGamePlayer.InvokeUserCode_RpcAddEXP__Byte__Single));
  }

  public override bool SerializeSyncVars(NetworkWriter writer, bool forceAll)
  {
    bool flag = base.SerializeSyncVars(writer, forceAll);
    if (forceAll)
    {
      GeneratedNetworkCode._Write_Direction(writer, this.facingDirection);
      writer.WriteVector3(this.targetVelocity);
      writer.WriteVector2(this.input);
      writer.WriteBool(this.grounded);
      writer.WriteShort(this.scene);
      NetworkWriterExtensions.WriteByte(writer, this.emote);
      writer.WriteBool(this.completeOvernight);
      writer.WriteBool(this.sleeping);
      writer.WriteBool(this.ableToSleep);
      writer.WriteString(this.playerName);
      writer.WriteSByte(this.partyState);
      writer.WriteBool(this.isFullyInitialized);
      return true;
    }
    writer.WriteULong(this.syncVarDirtyBits);
    if (((long) this.syncVarDirtyBits & 1L) != 0L)
    {
      GeneratedNetworkCode._Write_Direction(writer, this.facingDirection);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 2L) != 0L)
    {
      writer.WriteVector3(this.targetVelocity);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 4L) != 0L)
    {
      writer.WriteVector2(this.input);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 8L) != 0L)
    {
      writer.WriteBool(this.grounded);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 16L /*0x10*/) != 0L)
    {
      writer.WriteShort(this.scene);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 32L /*0x20*/) != 0L)
    {
      NetworkWriterExtensions.WriteByte(writer, this.emote);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 64L /*0x40*/) != 0L)
    {
      writer.WriteBool(this.completeOvernight);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 128L /*0x80*/) != 0L)
    {
      writer.WriteBool(this.sleeping);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 256L /*0x0100*/) != 0L)
    {
      writer.WriteBool(this.ableToSleep);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 512L /*0x0200*/) != 0L)
    {
      writer.WriteString(this.playerName);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 1024L /*0x0400*/) != 0L)
    {
      writer.WriteSByte(this.partyState);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 2048L /*0x0800*/) != 0L)
    {
      writer.WriteBool(this.isFullyInitialized);
      flag = true;
    }
    return flag;
  }

  public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
  {
    base.DeserializeSyncVars(reader, initialState);
    if (initialState)
    {
      this.GeneratedSyncVarDeserialize<Direction>(ref this.facingDirection, new Action<Direction, Direction>(this.HandleDirectionChange), GeneratedNetworkCode._Read_Direction(reader));
      this.GeneratedSyncVarDeserialize<Vector3>(ref this.targetVelocity, new Action<Vector3, Vector3>(this.HandleTargetVelocityChange), reader.ReadVector3());
      this.GeneratedSyncVarDeserialize<Vector2>(ref this.input, new Action<Vector2, Vector2>(this.HandleInputChange), reader.ReadVector2());
      this.GeneratedSyncVarDeserialize<bool>(ref this.grounded, new Action<bool, bool>(this.HandleGroundedChange), reader.ReadBool());
      this.GeneratedSyncVarDeserialize<short>(ref this.scene, new Action<short, short>(this.HandleSceneChange), reader.ReadShort());
      this.GeneratedSyncVarDeserialize<byte>(ref this.emote, new Action<byte, byte>(this.HandleEmoteChange), NetworkReaderExtensions.ReadByte(reader));
      this.GeneratedSyncVarDeserialize<bool>(ref this.completeOvernight, new Action<bool, bool>(this.HandleCompleteOvernightChange), reader.ReadBool());
      this.GeneratedSyncVarDeserialize<bool>(ref this.sleeping, new Action<bool, bool>(this.HandleSleepingChange), reader.ReadBool());
      this.GeneratedSyncVarDeserialize<bool>(ref this.ableToSleep, new Action<bool, bool>(this.HandleAbleToSleepChange), reader.ReadBool());
      this.GeneratedSyncVarDeserialize<string>(ref this.playerName, (Action<string, string>) null, reader.ReadString());
      this.GeneratedSyncVarDeserialize<sbyte>(ref this.partyState, (Action<sbyte, sbyte>) null, reader.ReadSByte());
      this.GeneratedSyncVarDeserialize<bool>(ref this.isFullyInitialized, new Action<bool, bool>(this.HandleReadyStateChange), reader.ReadBool());
    }
    else
    {
      long num = (long) reader.ReadULong();
      if ((num & 1L) != 0L)
        this.GeneratedSyncVarDeserialize<Direction>(ref this.facingDirection, new Action<Direction, Direction>(this.HandleDirectionChange), GeneratedNetworkCode._Read_Direction(reader));
      if ((num & 2L) != 0L)
        this.GeneratedSyncVarDeserialize<Vector3>(ref this.targetVelocity, new Action<Vector3, Vector3>(this.HandleTargetVelocityChange), reader.ReadVector3());
      if ((num & 4L) != 0L)
        this.GeneratedSyncVarDeserialize<Vector2>(ref this.input, new Action<Vector2, Vector2>(this.HandleInputChange), reader.ReadVector2());
      if ((num & 8L) != 0L)
        this.GeneratedSyncVarDeserialize<bool>(ref this.grounded, new Action<bool, bool>(this.HandleGroundedChange), reader.ReadBool());
      if ((num & 16L /*0x10*/) != 0L)
        this.GeneratedSyncVarDeserialize<short>(ref this.scene, new Action<short, short>(this.HandleSceneChange), reader.ReadShort());
      if ((num & 32L /*0x20*/) != 0L)
        this.GeneratedSyncVarDeserialize<byte>(ref this.emote, new Action<byte, byte>(this.HandleEmoteChange), NetworkReaderExtensions.ReadByte(reader));
      if ((num & 64L /*0x40*/) != 0L)
        this.GeneratedSyncVarDeserialize<bool>(ref this.completeOvernight, new Action<bool, bool>(this.HandleCompleteOvernightChange), reader.ReadBool());
      if ((num & 128L /*0x80*/) != 0L)
        this.GeneratedSyncVarDeserialize<bool>(ref this.sleeping, new Action<bool, bool>(this.HandleSleepingChange), reader.ReadBool());
      if ((num & 256L /*0x0100*/) != 0L)
        this.GeneratedSyncVarDeserialize<bool>(ref this.ableToSleep, new Action<bool, bool>(this.HandleAbleToSleepChange), reader.ReadBool());
      if ((num & 512L /*0x0200*/) != 0L)
        this.GeneratedSyncVarDeserialize<string>(ref this.playerName, (Action<string, string>) null, reader.ReadString());
      if ((num & 1024L /*0x0400*/) != 0L)
        this.GeneratedSyncVarDeserialize<sbyte>(ref this.partyState, (Action<sbyte, sbyte>) null, reader.ReadSByte());
      if ((num & 2048L /*0x0800*/) == 0L)
        return;
      this.GeneratedSyncVarDeserialize<bool>(ref this.isFullyInitialized, new Action<bool, bool>(this.HandleReadyStateChange), reader.ReadBool());
    }
  }
}
