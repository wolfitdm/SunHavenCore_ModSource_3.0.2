// Decompiled with JetBrains decompiler
// Type: Wish.Pickup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MemoryPack;
using Mirror;
using Mirror.RemoteCalls;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Pickup : NetworkBehaviour, IInitializeOnSceneLoad
{
  [SyncVar]
  private Pickup.BounceAnimation bounceAnimation;
  [SyncVar]
  private ushort amount;
  [SyncVar]
  private float pickupTime = 0.3f;
  [SyncVar]
  public short scene;
  public readonly SyncList<byte> itemData = new SyncList<byte>();
  [SyncVar]
  private float duration;
  [SyncVar]
  private Vector2 randomSpawnForce;
  [SyncVar]
  private bool homeIn;
  [SyncVar]
  private float homeInDelay;
  [SyncVar]
  private int playerID;
  private float startTime;
  private bool localOnly;
  private Player player;
  private Rigidbody2D rb;
  private bool goingToPlayer;
  [SerializeField]
  private AudioClip _pickupSound;
  [SerializeField]
  private AudioClip _dropSound;
  [SerializeField]
  private SpriteRenderer meshGenerator;
  public UnityAction OnReachedPlayer;
  private bool dropped;
  private List<Tween> initializationTweens = new List<Tween>();
  private float radius = 3.2f;
  private bool inRange;
  private bool initialized;

  public Item Item { get; private set; }

  private void Awake()
  {
    this.meshGenerator.enabled = false;
    if (!GameSave.Mining.GetNode("Mining3c"))
      return;
    this.radius *= (float) (1.0 + 0.15000000596046448 * (double) GameSave.Mining.GetNodeAmount("Mining3c"));
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    if ((this.scene <= (short) 0 || (int) ScenePortalManager.ActiveSceneIndex == (int) this.scene) && (double) (Player.Instance.Graphics.position - this.transform.position).magnitude < (double) this.radius)
    {
      this.inRange = true;
      if (this.dropped || this.goingToPlayer || (double) Time.time - (double) this.startTime < (double) this.pickupTime || this.bounceAnimation == Pickup.BounceAnimation.Fish || this.Item == null || !(bool) (UnityEngine.Object) Player.Instance || !Player.Instance.Inventory.CanAcceptFullItemStack(this.Item, (int) this.amount))
        return;
      if (GameManager.Multiplayer && !this.localOnly)
      {
        this.CmdGoToPlayer(Player.Instance.ID);
      }
      else
      {
        this.player = Player.Instance;
        this.GoToPlayer();
      }
    }
    else
    {
      if (!this.inRange)
        return;
      this.inRange = false;
      if (!this.dropped)
        return;
      this.dropped = false;
      this.startTime = Time.time;
    }
  }

  public void Initialize() => this.EnablePickup();

  public int Order => 50;

  public override void OnStartClient() => this.InitializePickup();

  public static void SpawnInternal(
    float x,
    float y,
    float z,
    int id,
    int amount = 1,
    bool homeIn = false,
    float homeInDelay = 0.4f,
    Pickup.BounceAnimation bounceAnimation = Pickup.BounceAnimation.Normal,
    float pickupTime = 0.3f,
    float spawnForce = 250f,
    bool localOnly = false,
    int playerID = 0,
    short scene = 0,
    Action<Pickup> onPickupSpawned = null)
  {
    if (!Database.ValidID(id))
      return;
    Database.GetData<ItemData>(id, (Action<ItemData>) (itemData =>
    {
      Pickup pickup = Pickup.SpawnInternal(x, y, z, itemData.GenerateItem(), amount, homeIn, homeInDelay, bounceAnimation, pickupTime, spawnForce, playerID, scene);
      pickup.localOnly = localOnly;
      Action<Pickup> action = onPickupSpawned;
      if (action == null)
        return;
      action(pickup);
    }));
  }

  public static Pickup SpawnInternal(
    float x,
    float y,
    float z,
    Item item,
    int amount = 1,
    bool homeIn = false,
    float homeInDelay = 0.4f,
    Pickup.BounceAnimation bounceAnimation = Pickup.BounceAnimation.Normal,
    float pickupTime = 0.3f,
    float spawnForce = 250f,
    int playerID = 0,
    short scene = 0)
  {
    if (!Database.ValidID(item.ID()))
      return (Pickup) null;
    if (scene == (short) 0)
      scene = ScenePortalManager.ActiveSceneIndex;
    item = item.DeepCloneItem();
    float z1 = SingletonBehaviour<GameManager>.Instance.Depth(new Vector2(x, y));
    Pickup component = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.Pickup, new Vector3(x, y, z1), Quaternion.identity).gameObject.GetComponent<Pickup>();
    component.Networkduration = UnityEngine.Random.Range(0.2f, 0.3f);
    component.NetworkrandomSpawnForce = new Vector2(UnityEngine.Random.Range(-spawnForce, spawnForce), UnityEngine.Random.Range(-spawnForce, spawnForce));
    component.Networkamount = (ushort) amount;
    component.NetworkbounceAnimation = bounceAnimation;
    component.NetworkpickupTime = pickupTime;
    component.Networkscene = scene;
    component.NetworkhomeIn = homeIn;
    component.NetworkhomeInDelay = homeInDelay;
    component.itemData.Clear();
    foreach (byte num in MemoryPackSerializer.Serialize<Item>(in item))
      component.itemData.Add(num);
    component.NetworkplayerID = playerID;
    component.InitializePickup();
    return component;
  }

  public static void Spawn(
    Vector3 position,
    Item item,
    int amount = 1,
    bool homeIn = false,
    float homeInDelay = 0.4f,
    Pickup.BounceAnimation bounceAnimation = Pickup.BounceAnimation.Normal,
    float pickupTime = 0.3f,
    float spawnForce = 250f,
    bool localOnly = false)
  {
    Pickup.Spawn(position.x, position.y, position.z, item, amount, homeIn, homeInDelay, bounceAnimation, pickupTime, spawnForce, localOnly);
  }

  public static void Spawn(
    Vector3 position,
    int id,
    int amount = 1,
    bool homeIn = false,
    float homeInDelay = 0.4f,
    Pickup.BounceAnimation bounceAnimation = Pickup.BounceAnimation.Normal,
    float pickupTime = 0.3f,
    float spawnForce = 250f,
    bool localOnly = false)
  {
    Pickup.Spawn(position.x, position.y, position.z, id, amount, homeIn, homeInDelay, bounceAnimation, pickupTime, spawnForce, localOnly);
  }

  public static void Spawn(
    float x,
    float y,
    float z,
    int id,
    int amount = 1,
    bool homeIn = false,
    float homeInDelay = 0.4f,
    Pickup.BounceAnimation bounceAnimation = Pickup.BounceAnimation.Normal,
    float pickupTime = 0.3f,
    float spawnForce = 250f,
    bool localOnly = false)
  {
    if (!Database.ValidID(id))
      return;
    Database.GetData<ItemData>(id, (Action<ItemData>) (itemData => Pickup.Spawn(x, y, z, itemData.GenerateItem(), amount, homeIn, homeInDelay, bounceAnimation, pickupTime, spawnForce, localOnly)));
  }

  public static void Spawn(
    float x,
    float y,
    float z,
    Item item,
    int amount = 1,
    bool homeIn = false,
    float homeInDelay = 0.4f,
    Pickup.BounceAnimation bounceAnimation = Pickup.BounceAnimation.Normal,
    float pickupTime = 0.3f,
    float spawnForce = 250f,
    bool localOnly = false)
  {
    if (!localOnly && (bool) (UnityEngine.Object) NetworkLobbyManager.Instance && GameManager.Multiplayer)
      NetworkLobbyManager.Instance.NetworkWorld.CmdSpawnPickup(x, y, MemoryPackSerializer.Serialize<Item>(in item), (ushort) amount, homeIn, homeInDelay, (byte) bounceAnimation, pickupTime, spawnForce, Player.Instance.ID, ScenePortalManager.ActiveSceneIndex);
    else
      Pickup.SpawnInternal(x, y, z, item, amount, homeIn, homeInDelay, bounceAnimation, pickupTime, spawnForce, scene: ScenePortalManager.ActiveSceneIndex).localOnly = localOnly;
  }

  public void InitializePickup()
  {
    if (this.initialized)
      return;
    this.Item = MemoryPackSerializer.Deserialize<Item>(ReadOnlySpan<byte>.op_Implicit(this.itemData.ToArray<byte>()));
    if (this.Item == null || !Database.ValidID(this.Item.ID()))
    {
      Debug.Log((object) "Invalid Item");
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
    }
    else
    {
      this.startTime = Time.time;
      Database.GetData<ItemData>(this.Item.ID(), (Action<ItemData>) (data =>
      {
        this.meshGenerator.sprite = this.Item.ID() != 0 ? data.icon : SingletonBehaviour<Prefabs>.Instance.coins;
        this.meshGenerator.enabled = true;
        this.EnablePickup();
        Transform child = this.transform.GetChild(0);
        double num1 = 0.5 - (double) data.icon.pivot.x / 24.0;
        Rect rect = data.icon.rect;
        double x1 = (double) rect.max.x;
        rect = data.icon.rect;
        double x2 = (double) rect.min.x;
        double num2 = x1 - x2;
        Vector3 vector3 = (Vector3) new Vector2((float) (num1 * num2 / -24.0), 0.0f);
        child.localPosition = vector3;
        this.initializationTweens.Clear();
        float z = SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this.transform.position);
        switch (this.bounceAnimation)
        {
          case Pickup.BounceAnimation.Normal:
            this.Networkduration = this.duration * 0.66f;
            this.initializationTweens.Add((Tween) this.transform.DOLocalMoveZ((float) (-(double) this.duration * 3.0), this.duration * 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutQuad).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true));
            this.initializationTweens.Add((Tween) this.transform.DOLocalMoveZ(this.duration * 3f, this.duration * 4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(this.duration * 2f).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true));
            this.rb = this.GetComponent<Rigidbody2D>();
            this.rb.AddForce(this.randomSpawnForce);
            break;
          case Pickup.BounceAnimation.Fall:
            this.initializationTweens.Add((Tween) this.transform.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.0f, -this.transform.localPosition.z + SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this.transform.position)), this.duration * 2f).SetEase<Tweener>(Ease.InQuad));
            this.initializationTweens.Add((Tween) this.transform.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.0f, (float) (-(double) this.duration * 3.0)), this.duration * 2f).SetEase<Tweener>(Ease.OutQuad));
            this.initializationTweens.Add((Tween) this.transform.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.0f, this.duration * 3f), this.duration * 4f).SetEase<Tweener>(Ease.OutBounce).SetDelay<Tweener>(this.duration * 2f).OnComplete<Tweener>((TweenCallback) (() => this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, z))));
            this.rb = this.GetComponent<Rigidbody2D>();
            this.rb.AddForce(new Vector2(this.randomSpawnForce.x, (float) (-(double) Mathf.Abs(this.randomSpawnForce.y / 2f) - 375.0)));
            this.transform.Find("Hitbox").gameObject.SetActive(false);
            break;
        }
        this.initializationTweens.Add((Tween) this.transform.GetChild(0).DOLocalMoveZ(-0.175f, 1.33f).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(UnityEngine.Random.Range(0.0f, 1.33f)).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>());
        if ((int) this.scene == (int) ScenePortalManager.ActiveSceneIndex)
          AudioManager.Instance.PlayOneShot(this._dropSound, this.transform.position, 0.425f);
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject, 600f);
        if (this.homeIn)
        {
          NetworkGamePlayer networkGamePlayer;
          this.player = !GameManager.Multiplayer || !NetworkLobbyManager.Instance.GamePlayers.TryGetValue(this.playerID, out networkGamePlayer) ? Player.Instance : networkGamePlayer.player;
          this.GoToPlayer(this.homeInDelay);
        }
        this.initialized = true;
      }));
    }
  }

  public void GoToPlayer(float delay = 0.0f)
  {
    if (this.goingToPlayer)
      return;
    this.goingToPlayer = true;
    DOVirtual.DelayedCall(delay, (TweenCallback) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this.StartCoroutine(this.goToPlayer());
    }));
  }

  [Command(channel = 0, requiresAuthority = false)]
  private void CmdGoToPlayer(int playerID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    this.SendCommandInternal("System.Void Wish.Pickup::CmdGoToPlayer(System.Int32)", (NetworkWriter) writer, 0, false);
    NetworkWriterPool.Return(writer);
  }

  [ClientRpc]
  private void RPCGoToPlayer(int playerID)
  {
    NetworkWriterPooled writer = NetworkWriterPool.Get();
    writer.WriteInt(playerID);
    this.SendRPCInternal("System.Void Wish.Pickup::RPCGoToPlayer(System.Int32)", (NetworkWriter) writer, 0, true);
    NetworkWriterPool.Return(writer);
  }

  public void DestroyPickup()
  {
    this.transform.GetChild(0).gameObject.SetActive(false);
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      if (GameManager.Multiplayer && (UnityEngine.Object) this.player == (UnityEngine.Object) Player.Instance && (bool) (UnityEngine.Object) this.gameObject)
        NetworkServer.Destroy(this.gameObject);
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
    }));
  }

  public void Drop() => this.dropped = true;

  private IEnumerator goToPlayer()
  {
    Pickup pickup = this;
    List<Collider2D> collider2DList = new List<Collider2D>((IEnumerable<Collider2D>) pickup.GetComponents<Collider2D>());
    collider2DList.AddRange((IEnumerable<Collider2D>) pickup.GetComponentsInChildren<Collider2D>());
    foreach (Behaviour behaviour in collider2DList)
      behaviour.enabled = false;
    foreach (Tween initializationTween in pickup.initializationTweens)
    {
      if (initializationTween != null)
        initializationTween.Kill();
    }
    AudioManager.Instance.PlayOneShot(pickup._pickupSound, pickup.transform.position, 0.22f);
    float distance = 10f;
    int count = 1;
    switch (pickup.bounceAnimation)
    {
      case Pickup.BounceAnimation.Fish:
        DestroyUtilities.DestroyDebug((UnityEngine.Object) pickup.rb);
        pickup.transform.localScale = Vector3.one;
        pickup.transform.position = new Vector3(pickup.transform.position.x, pickup.transform.position.y, pickup.player.Graphics.position.z - 0.0f);
        pickup.transform.DOBlendableLocalMoveBy(new Vector3(pickup.player.Graphics.position.x - pickup.transform.position.x, pickup.player.transform.position.y - pickup.transform.position.y, 0.0f), 0.85f).SetEase<Tweener>(Ease.Linear);
        pickup.transform.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.0f, -2.875f), 0.44625f).SetEase<Tweener>(Ease.OutSine);
        pickup.transform.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.0f, 2f), 0.40375f).SetDelay<Tweener>(0.40375f).SetEase<Tweener>(Ease.InSine);
        if (pickup.player.IsOwner)
        {
          // ISSUE: reference to a compiler-generated method
          DOVirtual.DelayedCall(0.625f, new TweenCallback(pickup.\u003CgoToPlayer\u003Eb__47_0));
        }
        yield return (object) new WaitForSeconds(0.833000064f);
        break;
      default:
        while ((bool) (UnityEngine.Object) pickup.player && (bool) (UnityEngine.Object) pickup.transform && (bool) (UnityEngine.Object) pickup.rb && (bool) (UnityEngine.Object) pickup.gameObject)
        {
          Vector3 vector3 = (Vector3) new Vector2(pickup.player.GraphicsPosition.x - pickup.transform.position.x, pickup.player.GraphicsPosition.y + 0.4f / (float) count - pickup.transform.position.y);
          distance = vector3.magnitude;
          pickup.rb.velocity = (Vector2) (vector3.normalized * (float) (2 + count));
          ++count;
          yield return (object) new WaitForFixedUpdate();
          if ((double) distance <= 0.699999988079071 || count > 30)
            goto label_20;
        }
        pickup.DestroyPickup();
        break;
    }
label_20:
    if ((UnityEngine.Object) pickup.player == (UnityEngine.Object) Player.Instance)
    {
      switch (pickup.Item.ID())
      {
        case 60000:
          Player.Instance.AddMoneyAndRegisterSource((int) pickup.amount, 60101, 1, MoneySource.Exploration, showNotification: true);
          break;
        case 60001:
          Player.Instance.AddOrbsAndRegisterSource((int) pickup.amount, 60001, 1, MoneySource.Exploration, showNotification: true);
          break;
        case 60002:
          Player.Instance.AddTicketsAndRegisterSource((int) pickup.amount, 60002, 1, MoneySource.Exploration, showNotification: true);
          break;
        default:
          pickup.player.Inventory.AddItem(pickup.Item, (int) pickup.amount, 0, true, superSecretCheck: false);
          break;
      }
    }
    if (pickup.bounceAnimation != Pickup.BounceAnimation.Fish)
      pickup.DestroyPickup();
    if (pickup.player.IsOwner)
    {
      UnityAction onReachedPlayer = pickup.OnReachedPlayer;
      if (onReachedPlayer != null)
        onReachedPlayer();
    }
  }

  private void EnablePickup()
  {
    this.transform.GetChild(0).gameObject.SetActive((int) this.scene == (int) ScenePortalManager.ActiveSceneIndex);
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance || !GameManager.initialized)
      return;
    this.UpdateZDepth();
  }

  private void UpdateZDepth()
  {
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, SingletonBehaviour<GameManager>.Instance.Depth(new Vector2(this.transform.position.x, this.transform.position.y)));
  }

  public Pickup() => this.InitSyncObject((SyncObject) this.itemData);

  private void MirrorProcessed()
  {
  }

  public Pickup.BounceAnimation NetworkbounceAnimation
  {
    get => this.bounceAnimation;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Pickup.BounceAnimation>(value, ref this.bounceAnimation, 1UL, (Action<Pickup.BounceAnimation, Pickup.BounceAnimation>) null);
    }
  }

  public ushort Networkamount
  {
    get => this.amount;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<ushort>(value, ref this.amount, 2UL, (Action<ushort, ushort>) null);
    }
  }

  public float NetworkpickupTime
  {
    get => this.pickupTime;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<float>(value, ref this.pickupTime, 4UL, (Action<float, float>) null);
    }
  }

  public short Networkscene
  {
    get => this.scene;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<short>(value, ref this.scene, 8UL, (Action<short, short>) null);
    }
  }

  public float Networkduration
  {
    get => this.duration;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<float>(value, ref this.duration, 16UL /*0x10*/, (Action<float, float>) null);
    }
  }

  public Vector2 NetworkrandomSpawnForce
  {
    get => this.randomSpawnForce;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<Vector2>(value, ref this.randomSpawnForce, 32UL /*0x20*/, (Action<Vector2, Vector2>) null);
    }
  }

  public bool NetworkhomeIn
  {
    get => this.homeIn;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<bool>(value, ref this.homeIn, 64UL /*0x40*/, (Action<bool, bool>) null);
    }
  }

  public float NetworkhomeInDelay
  {
    get => this.homeInDelay;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<float>(value, ref this.homeInDelay, 128UL /*0x80*/, (Action<float, float>) null);
    }
  }

  public int NetworkplayerID
  {
    get => this.playerID;
    [param: In] set
    {
      this.GeneratedSyncVarSetter<int>(value, ref this.playerID, 256UL /*0x0100*/, (Action<int, int>) null);
    }
  }

  protected void UserCode_CmdGoToPlayer__Int32(int playerID)
  {
    if (this.goingToPlayer)
      return;
    this.RPCGoToPlayer(playerID);
  }

  protected static void InvokeUserCode_CmdGoToPlayer__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkServer.active)
      Debug.LogError((object) "Command CmdGoToPlayer called on client.");
    else
      ((Pickup) obj).UserCode_CmdGoToPlayer__Int32(reader.ReadInt());
  }

  protected void UserCode_RPCGoToPlayer__Int32(int playerID)
  {
    NetworkGamePlayer networkGamePlayer;
    if (!NetworkLobbyManager.Instance.GamePlayers.TryGetValue(playerID, out networkGamePlayer))
      return;
    this.player = networkGamePlayer.player;
    this.GoToPlayer();
  }

  protected static void InvokeUserCode_RPCGoToPlayer__Int32(
    NetworkBehaviour obj,
    NetworkReader reader,
    NetworkConnectionToClient senderConnection)
  {
    if (!NetworkClient.active)
      Debug.LogError((object) "RPC RPCGoToPlayer called on server.");
    else
      ((Pickup) obj).UserCode_RPCGoToPlayer__Int32(reader.ReadInt());
  }

  static Pickup()
  {
    RemoteProcedureCalls.RegisterCommand(typeof (Pickup), "System.Void Wish.Pickup::CmdGoToPlayer(System.Int32)", new RemoteCallDelegate(Pickup.InvokeUserCode_CmdGoToPlayer__Int32), false);
    RemoteProcedureCalls.RegisterRpc(typeof (Pickup), "System.Void Wish.Pickup::RPCGoToPlayer(System.Int32)", new RemoteCallDelegate(Pickup.InvokeUserCode_RPCGoToPlayer__Int32));
  }

  public override bool SerializeSyncVars(NetworkWriter writer, bool forceAll)
  {
    bool flag = base.SerializeSyncVars(writer, forceAll);
    if (forceAll)
    {
      GeneratedNetworkCode._Write_Wish\u002EPickup\u002FBounceAnimation(writer, this.bounceAnimation);
      writer.WriteUShort(this.amount);
      writer.WriteFloat(this.pickupTime);
      writer.WriteShort(this.scene);
      writer.WriteFloat(this.duration);
      writer.WriteVector2(this.randomSpawnForce);
      writer.WriteBool(this.homeIn);
      writer.WriteFloat(this.homeInDelay);
      writer.WriteInt(this.playerID);
      return true;
    }
    writer.WriteULong(this.syncVarDirtyBits);
    if (((long) this.syncVarDirtyBits & 1L) != 0L)
    {
      GeneratedNetworkCode._Write_Wish\u002EPickup\u002FBounceAnimation(writer, this.bounceAnimation);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 2L) != 0L)
    {
      writer.WriteUShort(this.amount);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 4L) != 0L)
    {
      writer.WriteFloat(this.pickupTime);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 8L) != 0L)
    {
      writer.WriteShort(this.scene);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 16L /*0x10*/) != 0L)
    {
      writer.WriteFloat(this.duration);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 32L /*0x20*/) != 0L)
    {
      writer.WriteVector2(this.randomSpawnForce);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 64L /*0x40*/) != 0L)
    {
      writer.WriteBool(this.homeIn);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 128L /*0x80*/) != 0L)
    {
      writer.WriteFloat(this.homeInDelay);
      flag = true;
    }
    if (((long) this.syncVarDirtyBits & 256L /*0x0100*/) != 0L)
    {
      writer.WriteInt(this.playerID);
      flag = true;
    }
    return flag;
  }

  public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
  {
    base.DeserializeSyncVars(reader, initialState);
    if (initialState)
    {
      this.GeneratedSyncVarDeserialize<Pickup.BounceAnimation>(ref this.bounceAnimation, (Action<Pickup.BounceAnimation, Pickup.BounceAnimation>) null, GeneratedNetworkCode._Read_Wish\u002EPickup\u002FBounceAnimation(reader));
      this.GeneratedSyncVarDeserialize<ushort>(ref this.amount, (Action<ushort, ushort>) null, reader.ReadUShort());
      this.GeneratedSyncVarDeserialize<float>(ref this.pickupTime, (Action<float, float>) null, reader.ReadFloat());
      this.GeneratedSyncVarDeserialize<short>(ref this.scene, (Action<short, short>) null, reader.ReadShort());
      this.GeneratedSyncVarDeserialize<float>(ref this.duration, (Action<float, float>) null, reader.ReadFloat());
      this.GeneratedSyncVarDeserialize<Vector2>(ref this.randomSpawnForce, (Action<Vector2, Vector2>) null, reader.ReadVector2());
      this.GeneratedSyncVarDeserialize<bool>(ref this.homeIn, (Action<bool, bool>) null, reader.ReadBool());
      this.GeneratedSyncVarDeserialize<float>(ref this.homeInDelay, (Action<float, float>) null, reader.ReadFloat());
      this.GeneratedSyncVarDeserialize<int>(ref this.playerID, (Action<int, int>) null, reader.ReadInt());
    }
    else
    {
      long num = (long) reader.ReadULong();
      if ((num & 1L) != 0L)
        this.GeneratedSyncVarDeserialize<Pickup.BounceAnimation>(ref this.bounceAnimation, (Action<Pickup.BounceAnimation, Pickup.BounceAnimation>) null, GeneratedNetworkCode._Read_Wish\u002EPickup\u002FBounceAnimation(reader));
      if ((num & 2L) != 0L)
        this.GeneratedSyncVarDeserialize<ushort>(ref this.amount, (Action<ushort, ushort>) null, reader.ReadUShort());
      if ((num & 4L) != 0L)
        this.GeneratedSyncVarDeserialize<float>(ref this.pickupTime, (Action<float, float>) null, reader.ReadFloat());
      if ((num & 8L) != 0L)
        this.GeneratedSyncVarDeserialize<short>(ref this.scene, (Action<short, short>) null, reader.ReadShort());
      if ((num & 16L /*0x10*/) != 0L)
        this.GeneratedSyncVarDeserialize<float>(ref this.duration, (Action<float, float>) null, reader.ReadFloat());
      if ((num & 32L /*0x20*/) != 0L)
        this.GeneratedSyncVarDeserialize<Vector2>(ref this.randomSpawnForce, (Action<Vector2, Vector2>) null, reader.ReadVector2());
      if ((num & 64L /*0x40*/) != 0L)
        this.GeneratedSyncVarDeserialize<bool>(ref this.homeIn, (Action<bool, bool>) null, reader.ReadBool());
      if ((num & 128L /*0x80*/) != 0L)
        this.GeneratedSyncVarDeserialize<float>(ref this.homeInDelay, (Action<float, float>) null, reader.ReadFloat());
      if ((num & 256L /*0x0100*/) == 0L)
        return;
      this.GeneratedSyncVarDeserialize<int>(ref this.playerID, (Action<int, int>) null, reader.ReadInt());
    }
  }

  public enum BounceAnimation
  {
    Normal,
    Fish,
    Fall,
  }
}
