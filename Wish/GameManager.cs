// Decompiled with JetBrains decompiler
// Type: Wish.GameManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class GameManager : SingletonBehaviour<GameManager>, IInitializeOnSceneLoad
{
  public const int placementDensity = 6;
  [Header("Layers")]
  [SerializeField]
  public Tilemap dataLayer;
  [SerializeField]
  public Tilemap topLayer;
  [SerializeField]
  private List<Tilemap> _tileMaps;
  public Dictionary<Vector3Int, Decoration> objects = new Dictionary<Vector3Int, Decoration>();
  [Header("Tiles")]
  public WishTile colliderTile;
  public Sprite dataTileSprite;
  [SerializeField]
  private LayerMask _groundLayerMask;
  public static Queue<(Vector3Int, byte, int, int, byte[], bool, Vector2Int)> decorationPlacedQueueOnLevelLoad = new Queue<(Vector3Int, byte, int, int, byte[], bool, Vector2Int)>();
  public static UnityAction<Vector3Int, Vector2Int, short> onDecorationCreated;
  public static UnityAction<SerializedVector4Int, int, short, byte[]> onDecorationPlaced;
  public static UnityAction<Vector3Int, short, byte[]> onDecorationMetaUpdated;
  public static UnityAction<Vector3Int, Vector2Int, short> onDecorationDeleted;
  public static UnityAction onGameManagerInitialized;
  public static bool initialized = false;
  private int currentScene;
  private const int cachedLayerToIgnore = 2;
  private bool needToCheckTilemapsClosely;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("GameManager.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("GameManager.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("GameManager.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("GameManager.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("GameManager.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("GameManager.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("GameManager.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("GameManager.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("GameManager.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("GameManager.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("GameManager.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("GameManager.Step12");
  private static readonly ProfilerMarker s_Step13PerfMarker = new ProfilerMarker("GameManager.Step13");
  private static readonly ProfilerMarker s_Step14PerfMarker = new ProfilerMarker("GameManager.Step14");
  private static readonly ProfilerMarker s_Step15PerfMarker = new ProfilerMarker("GameManager.Step15");
  private static readonly ProfilerMarker s_Step16PerfMarker = new ProfilerMarker("GameManager.Step16");
  private static readonly ProfilerMarker s_Step17PerfMarker = new ProfilerMarker("GameManager.Step17");
  private static readonly ProfilerMarker s_Step18PerfMarker = new ProfilerMarker("GameManager.Step18");
  private static readonly ProfilerMarker s_Step19PerfMarker = new ProfilerMarker("GameManager.Step19");
  private static readonly ProfilerMarker s_Step20PerfMarker = new ProfilerMarker("GameManager.Step20");
  private static readonly ProfilerMarker s_Step21PerfMarker = new ProfilerMarker("GameManager.Step21");
  private static readonly ProfilerMarker s_Step22PerfMarker = new ProfilerMarker("GameManager.Step22");
  private static readonly ProfilerMarker s_Step23PerfMarker = new ProfilerMarker("GameManager.Step23");
  private static readonly ProfilerMarker s_Step24PerfMarker = new ProfilerMarker("GameManager.Step24");
  private static readonly ProfilerMarker s_Step25PerfMarker = new ProfilerMarker("GameManager.Step25");
  private static readonly ProfilerMarker s_Step26PerfMarker = new ProfilerMarker("GameManager.Step26");
  private static readonly ProfilerMarker s_Step27PerfMarker = new ProfilerMarker("GameManager.Step27");
  private static readonly ProfilerMarker s_Step28PerfMarker = new ProfilerMarker("GameManager.Step28");
  private static readonly ProfilerMarker s_Step29PerfMarker = new ProfilerMarker("GameManager.Step29");
  private static readonly ProfilerMarker s_Step30PerfMarker = new ProfilerMarker("GameManager.Step30");
  private static readonly ProfilerMarker s_Step31PerfMarker = new ProfilerMarker("GameManager.Step31");
  private static readonly ProfilerMarker s_Step32PerfMarker = new ProfilerMarker("GameManager.Step32");
  private static readonly ProfilerMarker s_Step33PerfMarker = new ProfilerMarker("GameManager.Step33");
  private static readonly ProfilerMarker s_Step34PerfMarker = new ProfilerMarker("GameManager.Step34");
  private static readonly ProfilerMarker s_Step35PerfMarker = new ProfilerMarker("GameManager.Step35");
  private static readonly ProfilerMarker s_Step36PerfMarker = new ProfilerMarker("GameManager.Step36");
  private static readonly ProfilerMarker s_Step37PerfMarker = new ProfilerMarker("GameManager.Step37");
  private static readonly ProfilerMarker s_Step38PerfMarker = new ProfilerMarker("GameManager.Step38");
  private static readonly ProfilerMarker s_Step39PerfMarker = new ProfilerMarker("GameManager.Step39");
  private static readonly ProfilerMarker s_Step40PerfMarker = new ProfilerMarker("GameManager.Step40");
  private float cheatTimeScale = 1f;
  private float moveSpeed = 1f;
  private static bool _enteredExitRequest;

  public static bool ApplicationQuitting { get; set; }

  public static bool SceneTransitioning { get; set; }

  public static bool Multiplayer { get; set; }

  public static bool Host { get; set; } = true;

  public static bool Owner => GameManager.Host || !GameManager.Multiplayer;

  public static Transform DecorationContainer { get; private set; }

  public List<Tilemap> TileMaps => this._tileMaps;

  public Tilemap CurrentTilemap { get; private set; }

  public virtual void OnApplicationQuit()
  {
    Debug.Log((object) ("GameManager.OnApplicationQuit ScenePortalManager.Instance.FinishedLoadingGame=" + SingletonBehaviour<ScenePortalManager>.Instance.FinishedLoadingGame.ToString()));
    GameManager.ApplicationQuitting = true;
    if (UIHandler.unloadingGame)
      return;
    if (SingletonBehaviour<ScenePortalManager>.Instance.FinishedLoadingGame)
    {
      SingletonBehaviour<GameSave>.Instance.SaveGame();
      SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    }
    Settings.WriteSettingsToFile();
  }

  public void Initialize()
  {
    if (this.currentScene != (int) ScenePortalManager.ActiveSceneIndex)
    {
      EasySelection.EasySelectOff();
      this.objects = new Dictionary<Vector3Int, Decoration>();
      GameObject gameObject = GameObject.Find("TileMap");
      if ((bool) (UnityEngine.Object) gameObject)
      {
        this.dataLayer = gameObject.transform.Find("DataLayer").GetComponent<Tilemap>();
        this.topLayer = gameObject.transform.Find("TopLayer").GetComponent<Tilemap>();
      }
      GameManager.DecorationContainer = GameObject.Find("[DECORATIONS]").transform;
      GameManager.DecorationContainer.Find("Pre-Placed")?.gameObject.SetActive(false);
      this._tileMaps = ((IEnumerable<Tilemap>) UnityEngine.Object.FindObjectsOfType<Tilemap>()).ToList<Tilemap>();
      this._tileMaps.Remove(this.dataLayer);
      this._tileMaps.Remove(this.topLayer);
      this._tileMaps.RemoveAll((Predicate<Tilemap>) (x => x.name.Contains("Enemy")));
      if ((bool) (UnityEngine.Object) this.dataLayer)
        this.dataLayer.GetComponent<TilemapRenderer>().enabled = false;
      this.currentScene = (int) ScenePortalManager.ActiveSceneIndex;
      this.SetCheckTilemapsStatus();
    }
    UnityAction managerInitialized = GameManager.onGameManagerInitialized;
    if (managerInitialized != null)
      managerInitialized();
    GameManager.onGameManagerInitialized = (UnityAction) null;
    GameManager.initialized = true;
  }

  public int Order => 1;

  private new void Awake()
  {
    ScenePortalManager.onFinishLoadingDecorations += new UnityAction(this.ProcessActionQueue);
    ExitRequestManager.OnExitRequest += new Action(this.OnApplicationQuit);
    if (!((UnityEngine.Object) Player.Instance == (UnityEngine.Object) null) || GameManager.Multiplayer)
      return;
    Player scenePlayer = UnityEngine.Object.FindObjectOfType<Player>();
    if ((bool) (UnityEngine.Object) scenePlayer)
    {
      GameManager.onGameManagerInitialized += (UnityAction) (() => scenePlayer.InitializeAsOwner(true));
    }
    else
    {
      Player newPlayer = UnityEngine.Object.Instantiate<Player>(SingletonBehaviour<Prefabs>.Instance.Player);
      GameManager.onGameManagerInitialized += (UnityAction) (() => newPlayer.InitializeAsOwner(true));
    }
    SingletonBehaviour<GameSave>.Instance.LoadCharacter(0);
  }

  private void OnDisable()
  {
    ScenePortalManager.onFinishLoadingDecorations -= new UnityAction(this.ProcessActionQueue);
    ExitRequestManager.OnExitRequest -= new Action(this.OnApplicationQuit);
  }

  public void CheatTimeScaleDecrease()
  {
    this.cheatTimeScale = Mathf.Clamp(this.cheatTimeScale - 1f, 1f, 100f);
  }

  public void CheatTimeScaleIncrease()
  {
    this.cheatTimeScale = Mathf.Clamp(this.cheatTimeScale + 1f, 1f, 100f);
  }

  public void CheatNoClip()
  {
    QuantumConsoleManager objectOfType = UnityEngine.Object.FindObjectOfType<QuantumConsoleManager>();
    objectOfType.godmode(!objectOfType.god_mode);
  }

  public void CheatOpenConsole()
  {
    UnityEngine.Object.FindObjectOfType<QuantumConsoleManager>()._quantumConsole.Activate();
  }

  private void LateUpdate()
  {
    if (PlayerInput.AllowInput && Settings.EnableCheats || Application.isEditor || PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch)
    {
      MainMusic.Pitch = 1f;
      if (Input.GetKeyDown(KeyCode.Minus))
        this.cheatTimeScale = Mathf.Clamp(this.cheatTimeScale - 0.5f, 1f, 100f);
      if (Input.GetKeyDown(KeyCode.Equals))
        this.cheatTimeScale = Mathf.Clamp(this.cheatTimeScale + 0.5f, 1f, 100f);
      if (Input.GetKey(KeyCode.LeftBracket))
      {
        Time.timeScale = 0.4f * this.cheatTimeScale;
        MainMusic.Pitch = 0.75f;
      }
      else if (Input.GetKey(KeyCode.RightBracket))
      {
        Time.timeScale = 8f * this.cheatTimeScale;
        MainMusic.Pitch = 2f;
      }
      else
        Time.timeScale = !(bool) (UnityEngine.Object) Player.Instance || !UIHandler.InventoryOpen || GameManager.Multiplayer || DialogueController.Instance.DialogueOnGoing || Cutscene.Active ? 1f * this.cheatTimeScale : 0.0f;
      if (Input.GetKeyDown(KeyCode.F7))
      {
        QuantumConsoleManager objectOfType = UnityEngine.Object.FindObjectOfType<QuantumConsoleManager>();
        objectOfType.noclip(!objectOfType.no_clip);
      }
      if (Input.GetKeyDown(KeyCode.F8))
      {
        QuantumConsoleManager objectOfType = UnityEngine.Object.FindObjectOfType<QuantumConsoleManager>();
        objectOfType.godmode(!objectOfType.god_mode);
      }
      if (Input.GetKeyDown(KeyCode.Comma))
      {
        this.moveSpeed = Mathf.Clamp(this.moveSpeed - 2f, 1f, 100f);
        UnityEngine.Object.FindObjectOfType<QuantumConsoleManager>().setstat("movespeed", this.moveSpeed);
      }
      if (!Input.GetKeyDown(KeyCode.Period))
        return;
      this.moveSpeed = Mathf.Clamp(this.moveSpeed + 2f, 1f, 100f);
      UnityEngine.Object.FindObjectOfType<QuantumConsoleManager>().setstat("movespeed", this.moveSpeed);
    }
    else if ((bool) (UnityEngine.Object) Player.Instance && UIHandler.InventoryOpen && !GameManager.Multiplayer)
      Time.timeScale = 0.0f;
    else
      Time.timeScale = 1f * this.cheatTimeScale;
  }

  private void SetCheckTilemapsStatus()
  {
    this.needToCheckTilemapsClosely = false;
    foreach (Tilemap tileMap in this._tileMaps)
    {
      if (!(bool) (UnityEngine.Object) tileMap)
        this.needToCheckTilemapsClosely = true;
      if (tileMap.gameObject.layer == 2)
        this.needToCheckTilemapsClosely = true;
    }
  }

  public Vector3 Normal(Vector3 position)
  {
    RaycastHit hitInfo;
    if (!UnityEngine.Physics.Raycast(new Ray(position + new Vector3(0.0f, 0.0f, -100f), Vector3.forward), out hitInfo, 200f, (int) this._groundLayerMask))
      return new Vector3(0.0f, 0.0f, 1f);
    hitInfo.normal = new Vector3(hitInfo.normal.x, hitInfo.normal.y, hitInfo.normal.z * hitInfo.normal.z);
    return hitInfo.normal;
  }

  public float Depth(Vector2 position, bool tileMapsOnly = false)
  {
    float num = 50f;
    bool flag = false;
    position += new Vector2(1f / 500f, 1f / 500f);
    RaycastHit hitInfo;
    if (!tileMapsOnly && UnityEngine.Physics.BoxCast(new Vector3(position.x, position.y, -100f), Vector3.one / 4f, Vector3.forward, out hitInfo, Quaternion.identity, 200f, (int) this._groundLayerMask))
    {
      num = hitInfo.point.z;
      flag = true;
    }
    foreach (Tilemap tileMap in this._tileMaps)
    {
      if ((bool) (UnityEngine.Object) tileMap && tileMap.gameObject.layer != 2 && tileMap.HasTile(new Vector3Int((int) position.x, (int) (((double) position.y - (double) tileMap.transform.position.y) / 1.4142135381698608), 0)))
      {
        if ((double) tileMap.transform.position.z < (double) num)
        {
          num = tileMap.transform.position.z;
          this.CurrentTilemap = tileMap;
        }
        flag = true;
      }
    }
    return !flag ? 0.0f : num;
  }

  public float LinearDepth(Vector2 position, bool raycast = true)
  {
    float num = 50f;
    bool flag = false;
    position += new Vector2(1f / 500f, 1f / 500f);
    RaycastHit hitInfo;
    if (raycast && UnityEngine.Physics.BoxCast(new Vector3(position.x, position.y, -100f), Vector3.one / 1000f, Vector3.forward, out hitInfo, Quaternion.identity, 200f, (int) this._groundLayerMask))
    {
      num = hitInfo.point.z;
      flag = true;
    }
    foreach (Tilemap tileMap in this._tileMaps)
    {
      if ((bool) (UnityEngine.Object) tileMap && tileMap.gameObject.layer != LayerMask.NameToLayer("Ignore Raycast") && tileMap.HasTile(new Vector3Int((int) position.x, (int) (((double) position.y - (double) tileMap.transform.position.y) / 1.4142135381698608), 0)))
      {
        if ((double) tileMap.transform.position.z < (double) num)
        {
          num = tileMap.transform.position.z;
          this.CurrentTilemap = tileMap;
        }
        flag = true;
      }
    }
    return !flag ? 0.0f : num;
  }

  public void EnableUI(bool fast = false, float duration = 0.9f)
  {
    RectTransform component = this.transform.parent.Find("UI").GetChild(0).GetComponent<RectTransform>();
    component.DOKill();
    if (fast)
      component.anchoredPosition = new Vector2(0.0f, 0.0f);
    else
      component.DOAnchorPos(new Vector2(0.0f, 0.0f), duration).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    component.gameObject.SetActive(true);
  }

  public void DisableUI(bool fast = false, float duration = 0.9f)
  {
    RectTransform UI = this.transform.parent.Find("UI").GetChild(0).GetComponent<RectTransform>();
    UI.DOKill();
    if (fast)
    {
      UI.anchoredPosition = new Vector2(0.0f, 100f);
      UI.gameObject.SetActive(false);
    }
    else
      UI.DOAnchorPos(new Vector2(0.0f, 100f), duration).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutCubic).OnComplete<TweenerCore<Vector2, Vector2, VectorOptions>>((TweenCallback) (() => UI.gameObject.SetActive(false))).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
  }

  public bool HasTopTile(Vector2Int position)
  {
    return this.topLayer.GetTile(new Vector3Int(position.x, position.y, 0)) is WishTile;
  }

  public WishTile GetTopTile(Vector2Int position)
  {
    return this.topLayer.GetTile<WishTile>(new Vector3Int(position.x, position.y, 0));
  }

  public T GetTopTile<T>(Vector2Int position) where T : WishTile
  {
    return this.topLayer.GetTile<T>(new Vector3Int(position.x, position.y, 0));
  }

  public void DeleteTopTile(Vector3Int position)
  {
    int num = (bool) (UnityEngine.Object) this.topLayer ? 1 : 0;
    this.topLayer.SetTile(new Vector3Int(position.x, position.y, 0), (TileBase) null);
    this.topLayer.RefreshTile(new Vector3Int(position.x, position.y, 0));
  }

  public bool HasBottomTile(Vector2Int position)
  {
    return this._tileMaps[0].GetTile(new Vector3Int(position.x, position.y, 0)) is WishTile;
  }

  public bool HasBottomTile(Vector2Int position, Vector2Int size)
  {
    for (int index1 = 0; index1 < size.x; ++index1)
    {
      for (int index2 = 0; index2 < size.y; ++index2)
      {
        if (!(this._tileMaps[0].GetTile(new Vector3Int(position.x + index1, position.y + index2, 0)) is WishTile))
          return false;
      }
    }
    return true;
  }

  public WishTile GetBottomTile(Vector2Int position)
  {
    return this._tileMaps[0].GetTile<WishTile>(new Vector3Int(position.x, position.y, 0));
  }

  public T GetBottomTile<T>(Vector2Int position) where T : WishTile
  {
    return this._tileMaps[0].GetTile<T>(new Vector3Int(position.x, position.y, 0));
  }

  public void SetBottomTile(Vector2Int position, TileBase tile)
  {
    this._tileMaps[0].SetTile(new Vector3Int(position.x, position.y, 0), tile);
  }

  public bool TryGetObject<T>(Vector3Int position, out T value) where T : Component
  {
    Decoration decoration;
    if (this.objects.TryGetValue(position * 6, out decoration))
    {
      value = decoration.GetComponent<T>();
      return (UnityEngine.Object) value != (UnityEngine.Object) null;
    }
    value = default (T);
    return false;
  }

  public bool TryGetObjectSubTile<T>(Vector3Int position, out T value) where T : Component
  {
    Decoration decoration;
    if (this.objects.TryGetValue(position, out decoration))
    {
      if ((UnityEngine.Object) decoration == (UnityEngine.Object) null)
      {
        this.objects.Remove(position);
        ref T local = ref value;
        T obj1 = default (T);
        T obj2;
        T objectSubTile = obj2 = obj1;
        local = obj2;
        return (bool) (UnityEngine.Object) objectSubTile;
      }
      if (!decoration.isActiveAndEnabled)
      {
        ref T local = ref value;
        T obj3 = default (T);
        T obj4;
        T objectSubTile = obj4 = obj3;
        local = obj4;
        return (bool) (UnityEngine.Object) objectSubTile;
      }
      value = decoration.GetComponent<T>();
      return (UnityEngine.Object) value != (UnityEngine.Object) null;
    }
    value = default (T);
    return false;
  }

  public bool HasObject(Vector3Int position) => this.objects.ContainsKey(position * 6);

  public bool HasObjectSubTile(Vector3Int position) => this.objects.ContainsKey(position);

  public bool HasObject(Vector3Int position, Vector2Int size)
  {
    for (int x = 0; x < size.x * 6; ++x)
    {
      for (int y = 0; y < size.y * 6; ++y)
      {
        if (this.objects.ContainsKey(position * 6 + new Vector3Int(x, y, 0)))
          return true;
      }
    }
    return false;
  }

  public bool HasObjectSubTile(
    Vector3Int position,
    Vector2Int size,
    Vector2Int placementSize,
    Vector2Int offset,
    out float zoffset,
    bool canPlaceOnTable = false,
    bool canPlaceOnWall = false,
    bool ignoreDataLayerPlacement = false,
    bool canDestroyDecorations = false,
    bool setred = true,
    bool canPlaceInWater = false,
    bool checkForOtherDecorations = true)
  {
    zoffset = 0.0f;
    short activeSceneIndex = ScenePortalManager.ActiveSceneIndex;
    bool flag = false;
    Vector3Int vector3Int1 = new Vector3Int();
    if (!ignoreDataLayerPlacement)
    {
      int num1 = placementSize.x + offset.x;
      int num2 = placementSize.y + offset.y;
      for (int x = offset.x; x < num1 && !flag; ++x)
      {
        vector3Int1.x = position.x + x;
        for (int y = offset.y; y < num2 && !flag; ++y)
        {
          vector3Int1.y = position.y + y;
          vector3Int1.z = position.z;
          if (canPlaceOnWall)
          {
            if (!this.CanPlaceDecorationSubTile(vector3Int1, PlacementType.Wall))
              return true;
          }
          else if (canPlaceInWater)
          {
            if (!this.CanPlaceDecorationSubTile(vector3Int1, PlacementType.Water))
              flag = true;
          }
          else if (!this.CanPlaceDecorationSubTile(vector3Int1, PlacementType.Ground))
            flag = true;
        }
      }
    }
    if (!checkForOtherDecorations)
      return flag;
    Dictionary<DecorationKey, DecorationPositionData> dictionary1;
    Dictionary<DecorationKey, DecorationPositionData> dictionary2 = SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.TryGetValue(activeSceneIndex, out dictionary1) ? dictionary1 : (Dictionary<DecorationKey, DecorationPositionData>) null;
    int num3 = Mathf.Max(size.x, placementSize.x) + offset.x;
    int num4 = Mathf.Max(size.y, placementSize.y) + offset.y;
    Vector3Int vector3Int2 = new Vector3Int();
    Vector2 origin = new Vector2();
    for (int x = offset.x; x < num3; ++x)
    {
      vector3Int1.x = position.x + x;
      vector3Int2.x = position.x + x;
      for (int y = offset.y; y < num4; ++y)
      {
        vector3Int1.y = position.y + y;
        vector3Int1.z = position.z;
        vector3Int2.y = position.y + y;
        vector3Int2.z = 0;
        Decoration decoration1;
        if (this.objects.TryGetValue(vector3Int1, out decoration1) && (!canDestroyDecorations || (!(decoration1 is Rock rock) || !rock.canBeDestroyedFromDecoration) && !(decoration1 is Tree) && !(decoration1 is Wood) && !(decoration1 is HealthDecoration) && !(decoration1 is Forageable)))
        {
          if (setred && decoration1 != null)
            decoration1.SetRed();
          return true;
        }
        Decoration decoration2;
        if (canPlaceOnTable && this.objects.TryGetValue(vector3Int2, out decoration2) && decoration2 is Table table)
        {
          flag = false;
          zoffset = table.Height(vector3Int2);
          if (!table.CanPlaceDecoration(vector3Int2))
          {
            table.SetRed();
            return true;
          }
          table.CancelRed();
        }
        else
        {
          Decoration decoration3;
          if (position.z == 1 && this.objects.TryGetValue(vector3Int2, out decoration3))
          {
            if (setred)
              decoration3.SetRed();
            return true;
          }
          if (!canDestroyDecorations && dictionary2 != null && dictionary2.ContainsKey(new DecorationKey((ushort) vector3Int1.x, (ushort) vector3Int1.y, (sbyte) vector3Int1.z)))
            return true;
          if (canPlaceOnWall)
          {
            origin.x = (float) ((double) vector3Int1.x / 6.0 + 0.0833333358168602);
            origin.y = (float) ((double) vector3Int1.y * 1.4142135381698608 / 6.0);
            RaycastHit2D raycastHit2D = Physics2D.BoxCast(origin, Vector2.one / 24f, 0.0f, Vector2.zero, 0.0f, (int) SingletonBehaviour<Prefabs>.Instance.wall);
            Wall component;
            if ((bool) raycastHit2D && raycastHit2D.collider.TryGetComponent<Wall>(out component) && (double) zoffset == 0.0)
              zoffset = component.Height(vector3Int1);
          }
        }
      }
    }
    return flag;
  }

  public bool HasObjectSubTile(
    Vector3Int position,
    int scene,
    Vector2Int size,
    Vector2Int placementSize,
    Vector2Int offset,
    bool ignoreDataLayerPlacement = false)
  {
    short key = (short) scene;
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey(key))
    {
      for (int x = offset.x; x < Mathf.Max(size.x, placementSize.x) + offset.x; ++x)
      {
        for (int y = offset.y; y < Mathf.Max(size.y, placementSize.y) + offset.y; ++y)
        {
          Vector3Int vector3Int = position + new Vector3Int(x, y, 0);
          if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[key].ContainsKey(new DecorationKey((ushort) vector3Int.x, (ushort) vector3Int.y, (sbyte) vector3Int.z)))
            return true;
        }
      }
    }
    if (!ignoreDataLayerPlacement)
    {
      for (int x = offset.x; x < placementSize.x + offset.x; ++x)
      {
        for (int y = offset.y; y < placementSize.y + offset.y; ++y)
        {
          if (!this.CanPlaceDecorationSubTile(position + new Vector3Int(x, y, 0), PlacementType.Ground, scene))
            return true;
        }
      }
    }
    return false;
  }

  public Decoration GetObject(Vector3Int position)
  {
    Decoration decoration;
    return !this.objects.TryGetValue(position * 6, out decoration) ? (Decoration) null : decoration;
  }

  public Decoration GetObjectSubTile(Vector3Int position)
  {
    Decoration decoration;
    return !this.objects.TryGetValue(position, out decoration) ? (Decoration) null : decoration;
  }

  public void SetObject(Vector3Int position, Decoration obj)
  {
    if (this.objects.ContainsKey(position * 6))
      return;
    this.objects.Add(position * 6, obj);
  }

  public void SetObjectSubTile(Vector3Int position, Decoration obj) => this.objects[position] = obj;

  public void SetObject(Vector3Int position, Vector2Int size, Decoration obj)
  {
    for (int index1 = 0; index1 < size.x * 6; ++index1)
    {
      for (int index2 = 0; index2 < size.y * 6; ++index2)
        this.SetObject(new Vector3Int(position.x * 6 + index1, position.y * 6 + index2, position.z), obj);
    }
  }

  public void SetObjectSubTile(Vector3Int position, Vector2Int size, Decoration obj)
  {
    for (int index1 = 0; index1 < size.x; ++index1)
    {
      for (int index2 = 0; index2 < size.y; ++index2)
        this.SetObjectSubTile(new Vector3Int(position.x + index1, position.y + index2, position.z), obj);
    }
  }

  public Decoration SetDecorationSubTile(
    Vector3Int position,
    Decoration decoration,
    byte variation,
    out int z,
    bool temporary = false,
    bool ignoreDataLayerPlacement = false,
    bool canDestroyDecorations = false,
    bool checkForOtherDecorations = true)
  {
    bool canBePlaced = false;
    float num1 = this.InvalidDecorationPlacement(ref position, decoration, variation, ignoreDataLayerPlacement, canDestroyDecorations, ref canBePlaced, checkForOtherDecorations);
    z = position.z;
    if (!canBePlaced)
      return (Decoration) null;
    if (canDestroyDecorations)
      this.DeleteObjectSubTile(position, decoration.VariationSize((int) variation), (int) ScenePortalManager.ActiveSceneIndex, deleteFullObjects: true);
    Vector2 vector2 = (Vector2) new Vector3((float) position.x / 6f, (float) ((double) position.y / 6.0 * 1.4142135381698608));
    float num2 = decoration.placeableOnWalls || (double) num1 != 0.0 ? 0.0f : this.LinearDepth(vector2 + new Vector2(0.5f, 0.0f), !decoration.placeableInWater);
    Decoration decoration1 = SmartDecorationManager.GetDecoration(decoration, new Vector3(vector2.x, vector2.y - 0.0001f - num1 + num2, 0.0001f - num1 + num2), Quaternion.identity, GameManager.DecorationContainer, decoration.id);
    if (!temporary)
      decoration1.sceneID = (short) SceneManager.GetActiveScene().buildIndex;
    return decoration1;
  }

  public float InvalidDecorationPlacement(
    ref Vector3Int position,
    Decoration decoration,
    byte variation,
    bool ignoreDataLayerPlacement,
    bool canDestroyDecorations,
    ref bool canBePlaced,
    bool checkForOtherDecorations = true)
  {
    return this.InvalidDecorationPlacement(ref position, decoration, decoration.VariationSize((int) variation), decoration.PlacementSize, ignoreDataLayerPlacement, canDestroyDecorations, ref canBePlaced, checkForOtherDecorations);
  }

  public float InvalidDecorationPlacement(
    ref Vector3Int position,
    Decoration decoration,
    Vector2Int size,
    Vector2Int placementSize,
    bool ignoreDataLayerPlacement,
    bool canDestroyDecorations,
    ref bool canBePlaced,
    bool checkForOtherDecorations = true)
  {
    if (decoration.placeableAsRug)
    {
      position = new Vector3Int(position.x, position.y, -1);
      float zoffset;
      if (!this.HasObjectSubTile(position, size, placementSize, decoration.offset, out zoffset, canPlaceOnWall: decoration.placeableOnWalls, ignoreDataLayerPlacement: ignoreDataLayerPlacement, canDestroyDecorations: canDestroyDecorations, canPlaceInWater: decoration.placeableInWater, checkForOtherDecorations: checkForOtherDecorations))
      {
        canBePlaced = true;
        return zoffset;
      }
    }
    else
    {
      float zoffset1;
      if (!this.HasObjectSubTile(position, size, placementSize, decoration.offset, out zoffset1, canPlaceOnWall: decoration.placeableOnWalls, ignoreDataLayerPlacement: ignoreDataLayerPlacement, canDestroyDecorations: canDestroyDecorations, canPlaceInWater: decoration.placeableInWater, checkForOtherDecorations: checkForOtherDecorations))
      {
        canBePlaced = true;
        return zoffset1;
      }
      if (decoration.placeableOnTables)
      {
        position.z = 1;
        float zoffset2;
        if (!this.HasObjectSubTile(position, size, placementSize, decoration.offset, out zoffset2, decoration.placeableOnTables, decoration.placeableOnWalls, ignoreDataLayerPlacement, canDestroyDecorations, canPlaceInWater: decoration.placeableInWater, checkForOtherDecorations: checkForOtherDecorations))
        {
          canBePlaced = true;
          return zoffset2;
        }
      }
    }
    return 0.0f;
  }

  public Decoration SetDecorationSubTile(
    Vector3Int position,
    Decoration decoration,
    int id,
    byte[] meta,
    byte variation,
    out int z,
    bool ignoreDataLayerPlacement = false,
    bool canDestroyDecorations = false,
    bool checkForOtherDecorations = true)
  {
    Decoration decoration1 = this.SetDecorationSubTile(position, decoration, variation, out z, ignoreDataLayerPlacement: ignoreDataLayerPlacement, canDestroyDecorations: canDestroyDecorations, checkForOtherDecorations: checkForOtherDecorations);
    if ((bool) (UnityEngine.Object) decoration1)
    {
      decoration1.variation = variation;
      decoration1.id = id;
      decoration1.Position = new Vector3Int(position.x, position.y, z);
      decoration1.SetMeta(new DecorationPositionData()
      {
        id = id,
        meta = meta,
        sceneID = ScenePortalManager.ActiveSceneIndex,
        x = (ushort) position.x,
        y = (ushort) position.y,
        z = (sbyte) position.z
      });
    }
    return decoration1;
  }

  public void SetDecoration(
    Vector3Int position,
    int id,
    byte[] meta,
    bool sendPlaceEvent = false,
    bool saveDecoration = false,
    bool animation = true,
    Action<Decoration> onDecorationPlaced = null)
  {
    this.SetDecorationSubTile(position * 6, id, (int) ScenePortalManager.ActiveSceneIndex, meta, sendPlaceEvent, saveDecoration, animation, onDecorPlaced: onDecorationPlaced);
  }

  public void SetDecorationSubTile(
    Vector3Int position,
    int id,
    byte[] meta,
    bool sendPlaceEvent = false,
    bool saveDecoration = false,
    bool animation = true,
    bool ignoreDataLayerPlacement = false,
    bool canDestroyDecorations = false,
    byte variation = 0,
    Action<Decoration> onDecorationPlaced = null)
  {
    this.SetDecorationSubTile(position, id, (int) ScenePortalManager.ActiveSceneIndex, meta, sendPlaceEvent, saveDecoration, animation, ignoreDataLayerPlacement, canDestroyDecorations, variation, onDecorPlaced: onDecorationPlaced);
  }

  public void SetDecorationSubTileWithoutLoading(
    Vector3Int position,
    Vector2Int size,
    int id,
    int scene,
    byte[] meta,
    byte variation = 0)
  {
    if (scene == (int) ScenePortalManager.ActiveSceneIndex)
    {
      this.SetDecorationSubTile(position, id, scene, meta, true, true, false, true, variation: variation);
    }
    else
    {
      int x = position.x;
      int y = position.y;
      int z = position.z;
      for (int index1 = 0; index1 < size.x; ++index1)
      {
        for (int index2 = 0; index2 < size.y; ++index2)
          SingletonBehaviour<GameSave>.Instance.SaveDecoration(new DecorationPositionData()
          {
            x = (ushort) (x + index1),
            y = (ushort) (y + index2),
            z = (sbyte) z,
            id = index1 != 0 || index2 != 0 ? 0 : id,
            meta = meta,
            sceneID = (short) scene,
            variation = variation
          });
      }
    }
  }

  public void SetDecorationSubTile(
    Vector3Int position,
    int id,
    int scene,
    byte[] meta,
    bool sendPlaceEvent = false,
    bool saveDecoration = false,
    bool animation = true,
    bool ignoreDataLayerPlacement = false,
    bool canDestroyDecorations = false,
    byte variation = 0,
    bool checkForOtherDecorations = true,
    Action<Decoration> onDecorPlaced = null)
  {
    if (!Database.ValidID(id))
      return;
    Database.GetData<ItemData>(id, (Action<ItemData>) (data =>
    {
      UseItem useItem = data.useItem;
      Decoration decoration1 = (Decoration) null;
      if (!(useItem is Placeable placeable2))
      {
        if (useItem is Seeds seeds2)
          decoration1 = seeds2.Crop;
      }
      else
        decoration1 = placeable2.Decoration;
      if (!(bool) (UnityEngine.Object) decoration1)
        return;
      Decoration instantiatedDecoration = (Decoration) null;
      if (scene == (int) ScenePortalManager.ActiveSceneIndex)
      {
        int z;
        instantiatedDecoration = this.SetDecorationSubTile(position, decoration1, id, meta, variation, out z, ignoreDataLayerPlacement, canDestroyDecorations, checkForOtherDecorations);
        position.z = z;
        if (!(bool) (UnityEngine.Object) instantiatedDecoration)
          return;
        if (animation)
          GameManager.AnimateDecoration(instantiatedDecoration);
      }
      else if (checkForOtherDecorations && decoration1.canBeDestroyedFromDecoration && this.HasObjectSubTile(position, scene, decoration1.VariationSize((int) variation), decoration1.PlacementSize, decoration1.offset, ignoreDataLayerPlacement))
        return;
      int x = position.x;
      int y = position.y;
      int z1 = position.z;
      if ((bool) (UnityEngine.Object) instantiatedDecoration)
      {
        x = instantiatedDecoration.Position.x;
        Vector3Int position1 = instantiatedDecoration.Position;
        y = position1.y;
        position1 = instantiatedDecoration.Position;
        z1 = position1.z;
      }
      if (saveDecoration)
      {
        Decoration decoration2 = (bool) (UnityEngine.Object) instantiatedDecoration ? instantiatedDecoration : decoration1;
        for (int index1 = 0; index1 < decoration2.VariationSize((int) variation).x; ++index1)
        {
          for (int index2 = 0; index2 < decoration2.VariationSize((int) variation).y; ++index2)
            SingletonBehaviour<GameSave>.Instance.SaveDecoration(new DecorationPositionData()
            {
              x = (ushort) (x + index1),
              y = (ushort) (y + index2),
              z = (sbyte) z1,
              id = index1 != 0 || index2 != 0 ? 0 : id,
              meta = meta,
              sceneID = (short) scene,
              variation = variation
            });
        }
      }
      if (sendPlaceEvent)
      {
        UnityAction<SerializedVector4Int, int, short, byte[]> decorationPlaced = GameManager.onDecorationPlaced;
        if (decorationPlaced != null)
          decorationPlaced(new SerializedVector4Int(x, y, z1, (int) variation), id, (short) scene, meta);
      }
      UnityAction<Vector3Int, Vector2Int, short> decorationCreated = GameManager.onDecorationCreated;
      if (decorationCreated != null)
        decorationCreated(new Vector3Int(x, y, z1), decoration1.Size, (short) scene);
      Action<Decoration> action = onDecorPlaced;
      if (action == null)
        return;
      action((bool) (UnityEngine.Object) instantiatedDecoration ? instantiatedDecoration : decoration1);
    }));
  }

  private static void AnimateDecoration(Decoration instantiatedDecoration)
  {
    float x1 = (float) ((double) instantiatedDecoration.Size.x / 6.0 / 2.0 - 0.0833333358168602);
    float num1 = (float) ((double) instantiatedDecoration.Size.y / 6.0 / 2.0);
    ParticleSystem particleSystem = ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.spawnParticles, instantiatedDecoration.transform.position + new Vector3(x1, num1 / 1.41421354f, (float) (-(double) num1 / 1.4142135381698608)));
    ParticleSystem.Burst burst = particleSystem.emission.GetBurst(0);
    ref ParticleSystem.Burst local = ref burst;
    Vector2Int placementSize = instantiatedDecoration.PlacementSize;
    int x2 = placementSize.x;
    placementSize = instantiatedDecoration.PlacementSize;
    int y = placementSize.y;
    int num2 = (int) (short) ((double) (x2 * y) / 144.0 * 60.0);
    local.maxCount = (short) num2;
    particleSystem.emission.SetBurst(0, burst);
    particleSystem.shape.scale = new Vector3(x1 * 2f, num1 * 2f, 1f);
    instantiatedDecoration.transform.DOScale(new Vector3(0.5f, 0.5f, 0.5f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
    instantiatedDecoration.transform.DOLocalMoveX(x1 + instantiatedDecoration.transform.position.x, 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
  }

  public void SetDecorationFromSave(DecorationPositionData decorationData)
  {
    if (!Database.ValidID(decorationData.id))
      return;
    Database.GetData<ItemData>(decorationData.id, (Action<ItemData>) (data =>
    {
      UseItem useItem = data.useItem;
      Decoration decoration1 = (Decoration) null;
      if (!(useItem is Placeable placeable2))
      {
        if (useItem is Seeds seeds2)
          decoration1 = seeds2.Crop;
      }
      else
        decoration1 = placeable2.Decoration;
      if (!(bool) (UnityEngine.Object) decoration1)
        return;
      Vector3Int position = new Vector3Int((int) decorationData.x, (int) decorationData.y, (int) decorationData.z);
      float decorationZoffset = this.GetDecorationZOffset(position, decoration1, decoration1.Size, decoration1.PlacementSize, decoration1.offset);
      Vector2 vector2 = (Vector2) new Vector3((float) decorationData.x / 6f, (float) ((double) decorationData.y / 6.0 * 1.4142135381698608));
      float num1 = decoration1.placeableOnWalls || (double) decorationZoffset != 0.0 ? 0.0f : this.LinearDepth(vector2 + new Vector2(0.5f, 0.0f));
      Decoration decoration2 = SmartDecorationManager.GetDecoration(decoration1, new Vector3(vector2.x, vector2.y - 0.0001f - decorationZoffset + num1, 0.0001f - decorationZoffset + num1), Quaternion.identity, GameManager.DecorationContainer, decorationData.id);
      if ((bool) (UnityEngine.Object) decoration2)
      {
        decoration2.id = decorationData.id;
        decoration2.sceneID = (short) SceneManager.GetActiveScene().buildIndex;
        decoration2.variation = decorationData.variation;
        decoration2.Position = position;
        decoration2.SetMeta(decorationData);
      }
      Decoration decoration3 = (bool) (UnityEngine.Object) decoration2 ? decoration2 : decoration1;
      int num2 = 0;
      while (true)
      {
        int num3 = num2;
        Vector2Int vector2Int = decoration3.VariationSize((int) decorationData.variation);
        int x = vector2Int.x;
        if (num3 < x)
        {
          int num4 = 0;
          while (true)
          {
            int num5 = num4;
            vector2Int = decoration3.VariationSize((int) decorationData.variation);
            int y = vector2Int.y;
            if (num5 < y)
            {
              SingletonBehaviour<GameSave>.Instance.SaveDecoration(new DecorationPositionData()
              {
                x = (ushort) ((uint) decorationData.x + (uint) num2),
                y = (ushort) ((uint) decorationData.y + (uint) num4),
                z = decorationData.z,
                id = num2 != 0 || num4 != 0 ? 0 : decorationData.id,
                meta = decorationData.meta,
                sceneID = decorationData.sceneID,
                variation = decorationData.variation
              });
              ++num4;
            }
            else
              break;
          }
          ++num2;
        }
        else
          break;
      }
    }));
  }

  public static void SetDecorationFromRPC(
    Vector3Int position,
    byte variation,
    int id,
    int scene,
    byte[] meta)
  {
    if (GameManager.SceneTransitioning)
      GameManager.decorationPlacedQueueOnLevelLoad.Enqueue((position, variation, id, scene, meta, true, Vector2Int.zero));
    else
      SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, id, scene, meta, saveDecoration: true, ignoreDataLayerPlacement: true, variation: variation, checkForOtherDecorations: false);
  }

  public void DeleteObject(Vector3Int position)
  {
    if (!this.objects.ContainsKey(position * 6))
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.objects[position * 6].gameObject);
    this.objects.Remove(position * 6);
    SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(position * 6, (int) ScenePortalManager.ActiveSceneIndex);
    this.DeleteTopTile(position);
  }

  public void DeleteObjectSubTile(Vector3Int position)
  {
    if (!this.objects.ContainsKey(position))
      return;
    if ((bool) (UnityEngine.Object) this.objects[position] && (bool) (UnityEngine.Object) this.objects[position].gameObject)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.objects[position].gameObject);
    this.objects.Remove(position);
    SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(position, (int) ScenePortalManager.ActiveSceneIndex);
  }

  public void DeleteObject(Vector3Int position, Vector2Int size)
  {
    if (this.objects.ContainsKey(position * 6))
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.objects[position * 6].gameObject);
    for (int index1 = 0; index1 < size.x * 6; ++index1)
    {
      for (int index2 = 0; index2 < size.y * 6; ++index2)
      {
        SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(new Vector3Int(position.x * 6 + index1, position.y * 6 + index2, position.z), (int) ScenePortalManager.ActiveSceneIndex);
        this.objects.Remove(new Vector3Int(position.x * 6 + index1, position.y * 6 + index2, position.z));
      }
    }
  }

  public void DeleteDecorationFromRPC(Vector3Int position, Vector2Int size, int scene)
  {
    if (GameManager.SceneTransitioning)
    {
      GameManager.decorationPlacedQueueOnLevelLoad.Enqueue((position, (byte) 0, 0, scene, new byte[0], false, size));
    }
    else
    {
      for (int x = 0; x < size.x; ++x)
      {
        for (int y = 0; y < size.y; ++y)
          SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(position + new Vector3Int(x, y, 0), scene);
      }
      if (scene != (int) ScenePortalManager.ActiveSceneIndex)
        return;
      this.DeleteObjectSubTile(position, size, scene, sendEvent: false);
    }
  }

  public void UpdateDecorationMetaFromRPC(Vector3Int position, int scene, byte[] meta)
  {
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.UpdateMeta(scene, position.x, position.y, position.z, meta);
    Decoration decoration;
    if (scene != (int) ScenePortalManager.ActiveSceneIndex || !this.objects.TryGetValue(position, out decoration))
      return;
    decoration.ReceiveNewMeta(meta);
  }

  public void DeleteObjectSubTile(
    Vector3Int position,
    Vector2Int size,
    int scene,
    bool dropItem = false,
    bool sendEvent = true,
    bool deleteFullObjects = false)
  {
    HashSet<GameObject> gameObjectSet = new HashSet<GameObject>();
    for (int index1 = 0; index1 < size.x; ++index1)
    {
      for (int index2 = 0; index2 < size.y; ++index2)
      {
        for (int z1 = position.z == -1 ? -1 : 1; (position.z == -1 ? (z1 == -1 ? 1 : 0) : (z1 >= position.z ? 1 : 0)) != 0; --z1)
        {
          Vector3Int vector3Int1 = new Vector3Int(position.x + index1, position.y + index2, z1);
          if (this.objects.ContainsKey(vector3Int1) && (UnityEngine.Object) this.objects[vector3Int1].gameObject != (UnityEngine.Object) null && !gameObjectSet.Contains(this.objects[vector3Int1].gameObject))
          {
            Decoration decoration = this.objects[vector3Int1];
            if (dropItem)
            {
              if (decoration.placeableOnWalls || decoration.placeableInWater)
                Pickup.Spawn(Player.Instance.transform.position, decoration.id);
              else
                Pickup.Spawn(decoration.Center, decoration.id);
            }
            if (deleteFullObjects)
            {
              int num1 = 0;
              while (true)
              {
                int num2 = num1;
                Vector2Int size1 = decoration.Size;
                int x1 = size1.x;
                if (num2 < x1)
                {
                  int num3 = 0;
                  while (true)
                  {
                    int num4 = num3;
                    size1 = decoration.Size;
                    int y1 = size1.y;
                    if (num4 < y1)
                    {
                      Vector3Int vector3Int2;
                      ref Vector3Int local = ref vector3Int2;
                      Vector3Int position1 = decoration.Position;
                      int x2 = position1.x + num1;
                      position1 = decoration.Position;
                      int y2 = position1.y + num3;
                      int z2 = z1;
                      local = new Vector3Int(x2, y2, z2);
                      this.objects.Remove(vector3Int2);
                      SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(vector3Int2, scene);
                      ++num3;
                    }
                    else
                      break;
                  }
                  ++num1;
                }
                else
                  break;
              }
              UnityAction<Vector3Int, Vector2Int, short> decorationDeleted = GameManager.onDecorationDeleted;
              if (decorationDeleted != null)
                decorationDeleted(decoration.Position, decoration.Size, (short) scene);
            }
            else if (z1 != position.z & sendEvent)
            {
              UnityAction<Vector3Int, Vector2Int, short> decorationDeleted = GameManager.onDecorationDeleted;
              if (decorationDeleted != null)
                decorationDeleted(decoration.Position, decoration.Size, (short) scene);
            }
            SmartDecorationManager.DespawnDecoration(decoration, decoration.id);
            gameObjectSet.Add(decoration.gameObject);
          }
          this.objects.Remove(vector3Int1);
          SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(vector3Int1, scene);
        }
      }
    }
    if (!sendEvent)
      return;
    UnityAction<Vector3Int, Vector2Int, short> decorationDeleted1 = GameManager.onDecorationDeleted;
    if (decorationDeleted1 == null)
      return;
    decorationDeleted1(position, size, (short) scene);
  }

  public bool IsFarmableDataTile(Vector2Int position)
  {
    return this.GetDataTile(new Vector3Int(position.x, position.y, 0)).farmable;
  }

  public bool IsFarmableDataTileAndNotHoed(Vector2Int position)
  {
    return this.GetDataTile(new Vector3Int(position.x, position.y, 0)).farmable && !SingletonBehaviour<TileManager>.Instance.IsHoedOrWatered(position);
  }

  public bool HasWater(Vector2Int position)
  {
    SerializedDataTile2 dataTile = this.GetDataTile(new Vector3Int(position.x, position.y, 0));
    return dataTile.waterType == WaterType.Water || dataTile.waterType == WaterType.FishableWater;
  }

  public bool CanSpawnOre(Vector2Int position, Vector2Int size)
  {
    for (int x = 0; x < size.x; ++x)
    {
      for (int y = 0; y < size.y; ++y)
      {
        if (!this.CanSpawnForage(position + new Vector2Int(x, y), ForageType.Ore))
          return false;
      }
    }
    return true;
  }

  public bool CanSpawnOre(Vector2Int position) => this.CanSpawnForage(position, ForageType.Ore);

  public bool CanSpawnForage(Vector2Int position, ForageType forageType, int scene = -1)
  {
    return this.GetDataTile(new Vector3Int(position.x, position.y, 0), scene).forageType == forageType;
  }

  public bool CanSpawnTree(Vector2Int position, TreeType treeType, int scene = -1)
  {
    return this.GetDataTile(new Vector3Int(position.x, position.y, 0), scene).treeType == treeType;
  }

  public bool CanPlaceDecoration(Vector2Int position, PlacementType placementType)
  {
    DataTile tile = this.dataLayer.GetTile<DataTile>(new Vector3Int(position.x, position.y, 0));
    return (bool) (UnityEngine.Object) tile && tile.placementType == placementType;
  }

  public bool CanPlaceDecorationSubTile(
    Vector2Int position,
    Vector2Int size,
    PlacementType placementType)
  {
    for (int index1 = 0; index1 < size.x; ++index1)
    {
      for (int index2 = 0; index2 < size.y; ++index2)
      {
        DataTile tile = this.dataLayer.GetTile<DataTile>(new Vector3Int(position.x + index1, position.y + index2, 0) / 6);
        if (!(bool) (UnityEngine.Object) tile || tile.placementType != placementType)
          return false;
      }
    }
    return true;
  }

  public bool CanPlaceDecorationSubTile(
    Vector3Int position,
    PlacementType placementType,
    int scene = -1)
  {
    return this.GetDataTile(position / 6, scene == -1 ? (int) ScenePortalManager.ActiveSceneIndex : scene).placementType == placementType;
  }

  private SerializedDataTile2 GetDataTile(Vector3Int position, int scene = -1)
  {
    scene = scene == -1 ? (int) ScenePortalManager.ActiveSceneIndex : scene;
    if (scene == (int) ScenePortalManager.ActiveSceneIndex && (UnityEngine.Object) this.dataLayer != (UnityEngine.Object) null)
    {
      DataTile tile = this.dataLayer.GetTile<DataTile>(position);
      return !(bool) (UnityEngine.Object) tile ? new SerializedDataTile2() : tile.ToSerializedDataTile();
    }
    return SceneSettingsManager.Instance.sceneDictionary.ContainsKey(scene) && SceneSettingsManager.Instance.sceneDictionary[scene].dataTileMapMain != null && SceneSettingsManager.Instance.sceneDictionary[scene].dataTileMapMain.ContainsKey(new Vector2Int((int) (short) position.x, (int) (short) position.y)) ? SceneSettingsManager.Instance.sceneDictionary[scene].dataTileMapMain[new Vector2Int((int) (short) position.x, (int) (short) position.y)] : new SerializedDataTile2();
  }

  public bool CanPlaceFoliageSubTile(Vector3Int position, Vector2Int size)
  {
    for (int index1 = -2; index1 < size.x + 2; ++index1)
    {
      for (int index2 = -2; index2 < size.y + 2; ++index2)
      {
        Vector2Int key = new Vector2Int(position.x, position.y);
        DataTile tile = this.dataLayer.GetTile<DataTile>(position / 6);
        if (!(bool) (UnityEngine.Object) tile || SingletonBehaviour<TileManager>.Instance.farmingData.ContainsKey(key) && SingletonBehaviour<TileManager>.Instance.farmingData[key / 6] != FarmingTileInfo.Blank || tile.foliageType != FoliageType.Normal || this.objects.ContainsKey(position))
          return false;
      }
    }
    return true;
  }

  public void UpdateDecorationsOvernight()
  {
    this.UpdateDecorationsOvernight(DecorationUpdateType.Normal);
    this.UpdateDecorationsOvernight(DecorationUpdateType.Late1);
  }

  public void UpdateDecorationsOvernightLate()
  {
    this.UpdateDecorationsOvernight(DecorationUpdateType.Late2);
  }

  public void UpdateDecorationsOvernightLocal()
  {
    this.UpdateDecorationsOvernight(DecorationUpdateType.Local);
  }

  public void UpdateDecorationsOvernight(DecorationUpdateType updateType)
  {
    List<GameManager.DecorInfo> decorInfoList = new List<GameManager.DecorInfo>();
    foreach (KeyValuePair<short, Dictionary<DecorationKey, DecorationPositionData>> decoration in SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations)
    {
      foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair in decoration.Value)
      {
        DecorationPositionData decorationPositionData = keyValuePair.Value;
        int id = keyValuePair.Value.id;
        if (Database.ValidID(id))
        {
          ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[id];
          if (allItemSellInfo.decorationType != DecorationType.None)
            decorInfoList.Add(new GameManager.DecorInfo()
            {
              decoration = allItemSellInfo.decorationType,
              decorationPositionData = decorationPositionData
            });
        }
      }
    }
    foreach (GameManager.DecorInfo decorInfo in decorInfoList)
    {
      DecorationPositionData decorationPositionData = decorInfo.decorationPositionData;
      try
      {
        if (DecorationUpdater.RunUpdateFunction(updateType, decorInfo.decoration, ref decorInfo.decorationPositionData))
        {
          Vector3Int key = new Vector3Int((int) decorationPositionData.x, (int) decorationPositionData.y, (int) decorationPositionData.z);
          Decoration decoration;
          if ((int) decorationPositionData.sceneID == (int) ScenePortalManager.ActiveSceneIndex && this.objects.TryGetValue(key, out decoration))
            decoration.SetMeta(decorationPositionData);
          UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
          if (decorationMetaUpdated != null)
            decorationMetaUpdated(key, decorationPositionData.sceneID, decorationPositionData.meta);
        }
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }

  public void UpdateWaterOvernight()
  {
    int nodeAmount = GameSave.Farming.GetNodeAmount("Farming3a");
    float chance = 1f;
    if (nodeAmount > 0)
      chance -= 0.05f * (float) nodeAmount;
    bool flag = false;
    foreach (KeyValuePair<PetPositionData, Pet> pet in SingletonBehaviour<NPCManager>.Instance.pets)
    {
      if (pet.Key.id == (ushort) 13125)
      {
        flag = true;
        break;
      }
    }
    if ((UnityEngine.Object) Player.Instance.PlayerPet != (UnityEngine.Object) null && (UnityEngine.Object) Player.Instance.PlayerPet.petItemData != (UnityEngine.Object) null && Player.Instance.PlayerPet.petItemData.id == 13125)
      flag = true;
    if (GameManager.Multiplayer)
    {
      foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
      {
        if ((bool) (UnityEngine.Object) networkGamePlayer.player && (UnityEngine.Object) networkGamePlayer.player.PlayerPet != (UnityEngine.Object) null && (UnityEngine.Object) networkGamePlayer.player.PlayerPet.petItemData != (UnityEngine.Object) null && networkGamePlayer.player.PlayerPet.petItemData.id == 13125)
        {
          flag = true;
          break;
        }
      }
    }
    if (flag)
      chance -= 0.1f;
    foreach (KeyValuePair<short, Dictionary<KeyTuple<ushort, ushort>, byte>> keyValuePair1 in SingletonBehaviour<GameSave>.Instance.CurrentWorld.FarmingInfo.ToList<KeyValuePair<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>())
    {
      short key1 = keyValuePair1.Key;
      int num = 0;
      foreach (KeyValuePair<KeyTuple<ushort, ushort>, byte> keyValuePair2 in keyValuePair1.Value.ToList<KeyValuePair<KeyTuple<ushort, ushort>, byte>>())
      {
        Vector2Int position;
        ref Vector2Int local = ref position;
        KeyTuple<ushort, ushort> key2 = keyValuePair2.Key;
        int x = (int) key2.Item1;
        key2 = keyValuePair2.Key;
        int y = (int) key2.Item2;
        local = new Vector2Int(x, y);
        if (SingletonBehaviour<DayCycle>.Instance.WorldRaining || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Cutscene_GhostWatering"))
        {
          if (keyValuePair2.Value == (byte) 2)
            SingletonBehaviour<TileManager>.Instance.Water(position, key1);
        }
        else if (keyValuePair2.Value == (byte) 3 && Utilities.Chance(chance))
          SingletonBehaviour<TileManager>.Instance.Hoe(position, key1);
        ++num;
      }
    }
  }

  private void ProcessActionQueue()
  {
    while (GameManager.decorationPlacedQueueOnLevelLoad.Count > 0)
    {
      (Vector3Int, byte, int, int, byte[], bool, Vector2Int) tuple = GameManager.decorationPlacedQueueOnLevelLoad.Dequeue();
      if (tuple.Item6)
      {
        this.SetDecorationSubTile(tuple.Item1, tuple.Item3, tuple.Item4, tuple.Item5, saveDecoration: true, ignoreDataLayerPlacement: true, variation: tuple.Item2);
      }
      else
      {
        Vector2Int size = tuple.Item7;
        Vector3Int position = tuple.Item1;
        int num = tuple.Item4;
        for (int x = 0; x < size.x; ++x)
        {
          for (int y = 0; y < size.y; ++y)
            SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(position + new Vector3Int(x, y, 0), num);
        }
        if (num != (int) ScenePortalManager.ActiveSceneIndex)
          break;
        this.DeleteObjectSubTile(position, size, num, sendEvent: false);
      }
    }
  }

  public float GetDecorationZOffset(
    Vector3Int position,
    Decoration decoration,
    Vector2Int size,
    Vector2Int placementSize,
    Vector2Int offset)
  {
    if (decoration.placeableOnTables)
    {
      for (int x = offset.x; x < placementSize.x + offset.x; ++x)
      {
        for (int y = offset.y; y < placementSize.y + offset.y; ++y)
        {
          Vector3Int vector3Int = new Vector3Int(position.x + x, position.y + y, 0);
          Decoration decoration1;
          if (this.objects.TryGetValue(vector3Int, out decoration1) && decoration1 is Table table)
            return table.Height(vector3Int);
        }
      }
    }
    if (decoration.placeableOnWalls)
    {
      for (int x = offset.x; x < placementSize.x + offset.x; ++x)
      {
        for (int y = offset.y; y < placementSize.y + offset.y; ++y)
        {
          Vector3Int pos = new Vector3Int(position.x + x, position.y + y, position.z);
          RaycastHit2D raycastHit2D = Physics2D.BoxCast(new Vector2((float) ((double) pos.x / 6.0 + 0.0833333358168602), (float) ((double) pos.y * 1.4142135381698608 / 6.0)), Vector2.one / 24f, 0.0f, Vector2.zero, 0.0f, (int) SingletonBehaviour<Prefabs>.Instance.wall);
          Wall component;
          if ((bool) raycastHit2D && raycastHit2D.collider.TryGetComponent<Wall>(out component))
            return component.Height(pos);
        }
      }
    }
    return 0.0f;
  }

  private class DecorInfo
  {
    public DecorationType decoration;
    public DecorationPositionData decorationPositionData;
  }
}
