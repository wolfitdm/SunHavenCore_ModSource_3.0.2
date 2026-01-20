// Decompiled with JetBrains decompiler
// Type: Wish.ScenePortalManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Mirror;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(10000)]
public class ScenePortalManager : SingletonBehaviour<ScenePortalManager>
{
  public static UnityAction onLoadedScene;
  public static UnityAction onFinishLoadingDecorations;
  public static UnityAction onLoadedScenes;
  public static UnityAction onLoadedWorld;
  public Image screenFade;
  public Image screenCircle;
  public TextMeshProUGUI loadingGameTMP;
  public UnityEngine.UI.Button cancelButton;
  public GameObject animatedLoader;
  public GameObject blockingPanel;
  public GameObject loadingImg;
  private BoolTimer portalCooldown;
  private Coroutine startGameRoutine;
  private Coroutine sceneFadeRoutine;
  private string loadGameText = "Loading World";
  private static string activeSceneName;
  [HideInInspector]
  public HashSet<object> thingsStillLoading = new HashSet<object>();
  [HideInInspector]
  public HashSet<object> thingsBlockingInitialization = new HashSet<object>();
  [SerializeField]
  private LocalizationParamsManager localizationParamsManager;
  private List<IInitializeOnSceneLoad> sceneObjectsToInitialize = new List<IInitializeOnSceneLoad>();
  private List<IDisableOnSceneUnload> sceneObjectsToUnload = new List<IDisableOnSceneUnload>();
  private int sceneChangeCount;

  public bool FinishedLoadingInitialScenes { get; set; }

  public bool FinishedLoadingGame { get; set; }

  public static bool LoadingScenes { get; private set; }

  public static short ActiveSceneIndex
  {
    get => SceneManager.sceneCount > 1 ? (short) SceneManager.GetSceneAt(1).buildIndex : (short) -1;
  }

  public static string ActiveSceneName => ScenePortalManager.activeSceneName;

  public static string PreviousSceneName
  {
    get => SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PreviousScene");
  }

  public bool StillLoading
  {
    get => this.thingsStillLoading.Count > 0 || this.thingsBlockingInitialization.Count > 0;
  }

  private new void Awake()
  {
    this.thingsStillLoading = new HashSet<object>();
    this.thingsBlockingInitialization = new HashSet<object>();
    this.StartCoroutine(this.LoadTextRoutine());
    this.loadingGameTMP.gameObject.SetActive(false);
    this.cancelButton.gameObject.SetActive(false);
    this.animatedLoader.SetActive(false);
    this.cancelButton.onClick.RemoveAllListeners();
    this.cancelButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.startGameRoutine == null)
        return;
      this.StopCoroutine(this.startGameRoutine);
      GameManager.SceneTransitioning = false;
      UIHandler.UnloadGame();
      this.loadingGameTMP.gameObject.SetActive(false);
      this.ScreenFadeIn(Color.black);
      this.cancelButton.gameObject.SetActive(false);
    }));
    this.screenCircle.gameObject.SetActive(false);
    this.blockingPanel.SetActive(false);
    this.loadingImg.SetActive(false);
    Database.OnDataStartedLoading += new Action<int>(this.StartLoading);
    Database.OnDataFinishedLoading += new Action<int>(this.StopLoading);
  }

  private void StartLoading(int obj)
  {
    if (obj <= 0)
      return;
    this.thingsStillLoading.Add((object) obj);
  }

  private void StopLoading(int obj) => this.thingsStillLoading.Remove((object) obj);

  private void Start()
  {
    this.portalCooldown = this.gameObject.AddComponent<BoolTimer>().Constructor(false);
    ScenePortalManager.activeSceneName = SceneManager.sceneCount <= 1 ? "" : SceneManager.GetSceneAt(1).name;
    this.StartCoroutine(this.InitializeScene());
  }

  private IEnumerator StartGameRoutine(
    Vector2 playerDestination,
    string sceneToLoad,
    UnityAction onComplete = null)
  {
    Application.runInBackground = true;
    this.thingsStillLoading?.Clear();
    yield return (object) null;
    yield return (object) null;
    if (GameManager.Multiplayer)
      NetworkClient.connection.Send<PlayerFinishedLoadingMessage>(new PlayerFinishedLoadingMessage());
    Debug.Log((object) "Starting Game");
    GameManager.SceneTransitioning = true;
    UIHandler.unloadingGame = false;
    this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 1f);
    this.animatedLoader.SetActive(true);
    this.loadingGameTMP.gameObject.SetActive(true);
    this.loadGameText = "Loading Scenes";
    Tooltip.Instance.ShutDown();
    yield return (object) null;
    ScenePortalManager.LoadingScenes = true;
    this.UnloadScene();
    AsyncOperation load = SceneManager.LoadSceneAsync("Player");
    while (load != null && !load.isDone)
      yield return (object) null;
    Debug.Log((object) "Loaded Player");
    AsyncOperation loadScene = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Additive);
    while (loadScene != null && !loadScene.isDone)
      yield return (object) null;
    AsyncOperation unloadResources = UnityEngine.Resources.UnloadUnusedAssets();
    while (unloadResources != null && !unloadResources.isDone)
      yield return (object) null;
    UnityAction onLoadedScenes = ScenePortalManager.onLoadedScenes;
    if (onLoadedScenes != null)
      onLoadedScenes();
    UnityAction onLoadedScene = ScenePortalManager.onLoadedScene;
    if (onLoadedScene != null)
      onLoadedScene();
    yield return (object) null;
    Debug.Log((object) ("Loaded scenes at :" + Time.time.ToString()));
    while (GameManager.Multiplayer && NetworkClient.connection == null)
      yield return (object) null;
    if (GameManager.Multiplayer && NetworkClient.connection != null)
      NetworkClient.connection.Send<PlayerInitializedMessage>(new PlayerInitializedMessage());
    if (GameManager.Multiplayer)
      this.loadGameText = "Loading World from Host";
    this.cancelButton.gameObject.SetActive(true);
    while (SingletonBehaviour<GameSave>.Instance.CurrentWorld == null)
      yield return (object) null;
    Debug.Log((object) ("Finished loading world at :" + Time.time.ToString()));
    this.cancelButton.gameObject.SetActive(false);
    Scene sceneAt = SceneManager.GetSceneAt(1);
    SceneManager.SetActiveScene(sceneAt);
    ScenePortalManager.activeSceneName = sceneAt.name;
    ScenePortalManager.LoadingScenes = false;
    if ((UnityEngine.Object) Player.Instance == (UnityEngine.Object) null && !GameManager.Multiplayer)
    {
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
    }
    yield return (object) null;
    Building.CurrentlyPlacedBuildings.Clear();
    yield return (object) this.InitializeScene();
    this.FinishedLoadingInitialScenes = true;
    yield return (object) null;
    while ((UnityEngine.Object) Player.Instance == (UnityEngine.Object) null)
      yield return (object) null;
    Player.Instance.SetPosition((Vector3) playerDestination);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("setupworld"))
      SingletonBehaviour<WorldController>.Instance.SetupWorld();
    if (GameManager.Host)
      WorldController.SetPrePlacedDecorationsForMissingScenes();
    this.SpawnFoliage(sceneToLoad);
    UnityAction loadingDecorations = ScenePortalManager.onFinishLoadingDecorations;
    if (loadingDecorations != null)
      loadingDecorations();
    while (this.thingsStillLoading.Count > 0)
    {
      if (Time.frameCount % 60 == 1)
      {
        Debug.Log((object) ("Things still loading: " + this.thingsStillLoading.Count.ToString()));
        foreach (object obj in this.thingsStillLoading)
        {
          if (obj is int num)
            Debug.Log((object) ("Still loading: " + num.ToString()));
        }
      }
      yield return (object) null;
    }
    GameManager.SceneTransitioning = false;
    UnityAction unityAction = onComplete;
    if (unityAction != null)
      unityAction();
    UnityAction onLoadedWorld = ScenePortalManager.onLoadedWorld;
    if (onLoadedWorld != null)
      onLoadedWorld();
    this.animatedLoader.SetActive(false);
    this.loadingGameTMP.gameObject.SetActive(false);
    SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    Tooltip.Instance.Startup();
    this.ScreenFadeIn(Color.black, 100f);
    Player.Instance.QuestList.ReloadQuestList();
    this.SetCharacterName();
    Application.runInBackground = GameManager.Multiplayer || Settings.RunInBackground;
  }

  public void SetCharacterName()
  {
    if (GameSave.CurrentCharacter == null)
      return;
    this.localizationParamsManager.SetParameterValue("◀", GameSave.CurrentCharacter.characterName);
    Debug.Log((object) "Localized Player Name");
  }

  public void Teleport(Vector2Int location)
  {
    this.StartCoroutine(this.ScreenFadeCoroutine(new Vector2((float) location.x + 0.5f, (float) (((double) location.y + 0.5) * 1.4142135381698608))));
    this.portalCooldown.UpdateValue(0.5f, true);
  }

  public void ChangeScene(
    Vector2 location,
    string sceneToLoad,
    UnityAction onComplete = null,
    UnityAction onFade = null,
    UnityAction onLoad = null,
    SceneFadeType fadeType = SceneFadeType.Circle,
    float fadeMultiplier = 1f)
  {
    if (!Application.CanStreamedLevelBeLoaded(sceneToLoad) || GameManager.SceneTransitioning)
      return;
    if (!string.IsNullOrEmpty(ScenePortalManager.ActiveSceneName))
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("PreviousScene", ScenePortalManager.ActiveSceneName);
    if (sceneToLoad.Trim().ToLower().Equals(ScenePortalManager.ActiveSceneName.Trim().ToLower()))
      this.StartCoroutine(this.SameSceneChangeRoutine(location, onComplete, onFade, onLoad, fadeType, fadeMultiplier));
    else
      this.StartCoroutine(this.SceneChangeRoutine(location, sceneToLoad, onComplete, onFade, onLoad, fadeType, fadeMultiplier));
    this.portalCooldown.UpdateValue(0.5f, true);
  }

  public void StartGame(Vector2 location, string sceneToLoad, UnityAction onComplete = null)
  {
    this.startGameRoutine = this.StartCoroutine(this.StartGameRoutine(location, sceneToLoad, onComplete));
  }

  public void Teleport(Vector2 location)
  {
    this.StartCoroutine(this.ScreenFadeCoroutine(location));
    this.portalCooldown.UpdateValue(0.5f, true);
  }

  public void ResetFade() => this.screenCircle.transform.localScale = new Vector3(10f, 10f, 10f);

  public void ScreenFadeIn(Color color, float frames = 12f, UnityAction onFadeComplete = null)
  {
    if (this.sceneFadeRoutine != null)
      this.StopCoroutine(this.sceneFadeRoutine);
    this.sceneFadeRoutine = this.StartCoroutine(this.ScreenFadeInCoroutine(color, frames, onFadeComplete));
  }

  public void ScreenFadeOut(Color color, float frames = 12f, UnityAction onFadeComplete = null)
  {
    if (this.sceneFadeRoutine != null)
      this.StopCoroutine(this.sceneFadeRoutine);
    this.sceneFadeRoutine = this.StartCoroutine(this.ScreenFadeOutCoroutine(color, frames, onFadeComplete));
  }

  public void ScreenFadeInOut(
    Color color,
    float frames = 20f,
    UnityAction onFadeOutComplete = null,
    UnityAction onFadeInComplete = null)
  {
    if (this.sceneFadeRoutine != null)
      this.StopCoroutine(this.sceneFadeRoutine);
    this.sceneFadeRoutine = this.StartCoroutine(this.ScreenFadeCoroutine(color, frames, onFadeOutComplete, onFadeInComplete));
  }

  public IEnumerator InitializeScene()
  {
    while (this.thingsBlockingInitialization.Count > 0)
      yield return (object) null;
    this.sceneObjectsToInitialize.Clear();
    Utilities.Find<IInitializeOnSceneLoad>(this.sceneObjectsToInitialize);
    this.sceneObjectsToInitialize.Sort((Comparison<IInitializeOnSceneLoad>) ((x, y) => x.Order.CompareTo(y.Order)));
    foreach (IInitializeOnSceneLoad initializeOnSceneLoad in this.sceneObjectsToInitialize)
    {
      try
      {
        initializeOnSceneLoad.Initialize();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
    this.FinishedLoadingGame = true;
  }

  public void UnloadScene()
  {
    this.sceneObjectsToUnload.Clear();
    Utilities.Find<IDisableOnSceneUnload>(this.sceneObjectsToUnload);
    this.sceneObjectsToUnload.Sort((Comparison<IDisableOnSceneUnload>) ((x, y) => x.Order.CompareTo(y.Order)));
    foreach (IDisableOnSceneUnload disableOnSceneUnload in this.sceneObjectsToUnload)
    {
      try
      {
        disableOnSceneUnload.Disable();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }

  private IEnumerator DelayInitialize()
  {
    yield return (object) null;
    yield return (object) this.InitializeScene();
  }

  private IEnumerator ScreenFadeCoroutine(
    Vector2 playerDestination,
    float frames = 18f,
    UnityAction onFadeComplete = null)
  {
    Player.Instance.AddPauseObject("screenfade");
    int i;
    for (i = 0; (double) i <= (double) frames; ++i)
    {
      this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, (float) i / frames);
      yield return (object) new WaitForFixedUpdate();
    }
    Player.Instance.transform.position = (Vector3) playerDestination;
    yield return (object) null;
    SingletonBehaviour<NPCManager>.Instance.ManageGraphicsForAllNormalNPC();
    for (i = 0; (double) i <= (double) frames; ++i)
    {
      this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, (frames - (float) i) / frames);
      yield return (object) new WaitForFixedUpdate();
    }
    Player.Instance.RemovePauseObject("screenfade");
  }

  private IEnumerator ScreenFadeCoroutine(
    Color color,
    float frames = 18f,
    UnityAction onFadeComplete = null,
    UnityAction onFadeInComplete = null)
  {
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.AddPauseObject("screenfade");
    int i;
    for (i = 0; (double) i <= (double) frames; ++i)
    {
      this.screenFade.color = new Color(color.r, color.g, color.b, (float) i / frames);
      yield return (object) new WaitForFixedUpdate();
    }
    UnityAction unityAction1 = onFadeComplete;
    if (unityAction1 != null)
      unityAction1();
    yield return (object) null;
    SingletonBehaviour<NPCManager>.Instance.ManageGraphicsForAllNormalNPC();
    for (i = 0; (double) i <= (double) frames; ++i)
    {
      this.screenFade.color = new Color(color.r, color.g, color.b, (frames - (float) i) / frames);
      yield return (object) new WaitForFixedUpdate();
    }
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.RemovePauseObject("screenfade");
    UnityAction unityAction2 = onFadeInComplete;
    if (unityAction2 != null)
      unityAction2();
  }

  private IEnumerator ScreenFadeInCoroutine(Color color, float frames = 18f, UnityAction onFadeComplete = null)
  {
    this.blockingPanel.SetActive(false);
    this.loadingImg.SetActive(false);
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.AddPauseObject("screenfade");
    for (int i = 0; (double) i <= (double) frames; ++i)
    {
      this.screenFade.color = new Color(color.r, color.g, color.b, (frames - (float) i) / frames);
      yield return (object) new WaitForFixedUpdate();
    }
    UnityAction unityAction = onFadeComplete;
    if (unityAction != null)
      unityAction();
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.RemovePauseObject("screenfade");
  }

  private IEnumerator ScreenFadeOutCoroutine(Color color, float frames = 10f, UnityAction onFadeComplete = null)
  {
    this.blockingPanel.SetActive(true);
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.AddPauseObject("screenfade");
    for (int i = 0; (double) i <= (double) frames; ++i)
    {
      this.screenFade.color = new Color(color.r, color.g, color.b, (float) i / frames);
      yield return (object) new WaitForFixedUpdate();
    }
    UnityAction unityAction = onFadeComplete;
    if (unityAction != null)
      unityAction();
    if (!Cutscene.Active)
      this.loadingImg.SetActive(true);
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.RemovePauseObject("screenfade");
  }

  private IEnumerator SceneChangeRoutine(
    Vector2 playerDestination,
    string sceneToLoad,
    UnityAction onComplete = null,
    UnityAction onFade = null,
    UnityAction onLoad = null,
    SceneFadeType fadeType = SceneFadeType.Circle,
    float fadeMultiplier = 1f)
  {
    Application.runInBackground = true;
    GameManager.SceneTransitioning = true;
    Player.Instance.EndInteraction();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Player.Instance.gameObject);
    Debug.Log((object) ("Changing to " + sceneToLoad));
    Player.Instance.AddPauseObject("screenfade");
    Tooltip.Instance.ShutDown();
    float frames = (float) (int) (12.0 * (double) fadeMultiplier);
    if (fadeType == SceneFadeType.Circle)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.sceneTransition, Player.Instance.Graphics.position, 0.36f, pitchMin: 1.4f, pitchMax: 1.4f);
    if (fadeType != SceneFadeType.None)
      yield return (object) this.FadeOut(fadeType, frames);
    PlatformManager.Instance.BoostCPUPerformance();
    Player.Instance.GetComponent<Collider2D>().enabled = false;
    UIHandler.Instance?.CloseInventory(false);
    this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 1f);
    SingletonBehaviour<GameSave>.Instance.SaveDecorations();
    UnityAction unityAction1 = onFade;
    if (unityAction1 != null)
      unityAction1();
    this.UnloadScene();
    bool wasInMinecart = false;
    bool minecartGoingNorth = false;
    if (Player.Instance.InMineCart)
    {
      minecartGoingNorth = Player.Instance.MineCart.GoingNorth;
      Player.Instance.MineCart.UnParentCart();
      Player.Instance.transform.SetParent((Transform) null, true);
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Player.Instance.gameObject);
      wasInMinecart = true;
      Vector2? destinationForMineMap = this.GetPlayerDestinationForMineMap(minecartGoingNorth, sceneToLoad);
      if (destinationForMineMap.HasValue)
        playerDestination = destinationForMineMap.Value;
    }
    ScenePortalManager.LoadingScenes = true;
    AsyncOperation unload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneAt(1).name);
    while (unload != null && !unload.isDone)
      yield return (object) null;
    AsyncOperation load = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Additive);
    while (load != null && !load.isDone)
      yield return (object) null;
    ++this.sceneChangeCount;
    if (this.sceneChangeCount % 5 == 0)
    {
      AsyncOperation unloadResources = UnityEngine.Resources.UnloadUnusedAssets();
      while (unloadResources != null && !unloadResources.isDone)
        yield return (object) null;
      unloadResources = (AsyncOperation) null;
    }
    long totalMemory = GC.GetTotalMemory(false);
    Debug.Log((object) $"SceneChangeRoutine. Current GC Memory Usage is {totalMemory.ToString()} bytes. ({(totalMemory / 1024L /*0x0400*/ / 1024L /*0x0400*/).ToString()} MB)");
    long num = 445644800 /*0x1A900000*/;
    if (totalMemory > num)
    {
      Debug.Log((object) "Cleaning GC Memory because it exceeded our threshold.");
      GC.Collect();
    }
    Scene sceneAt = SceneManager.GetSceneAt(1);
    SceneManager.SetActiveScene(sceneAt);
    ScenePortalManager.activeSceneName = sceneAt.name;
    UnityAction onLoadedScene = ScenePortalManager.onLoadedScene;
    if (onLoadedScene != null)
      onLoadedScene();
    ScenePortalManager.LoadingScenes = false;
    GameManager.onGameManagerInitialized += (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.LoadDecorations());
    Building.CurrentlyPlacedBuildings.Clear();
    yield return (object) this.InitializeScene();
    SingletonBehaviour<GameSave>.Instance.LoadFarmingInfo();
    SingletonBehaviour<GameSave>.Instance.LoadTileInfo();
    this.SpawnFoliage(sceneToLoad);
    while (this.thingsStillLoading.Count > 0)
      yield return (object) null;
    yield return (object) null;
    Player.Instance.SetPosition((Vector3) playerDestination);
    SingletonBehaviour<NPCManager>.Instance.ManageGraphicsForAllNormalNPC();
    Player.Instance.QuestList.ReloadQuestList();
    SingletonBehaviour<FoliageManager>.Instance.InitializeFoliage();
    if (Player.Instance.InMineCart)
      Player.Instance.MineCart.transform.position = (Vector3) playerDestination;
    if (wasInMinecart)
    {
      Cart objectOfType = UnityEngine.Object.FindObjectOfType<Cart>();
      if ((bool) (UnityEngine.Object) objectOfType)
        objectOfType.EndRide(playerDestination, playerDestination + new Vector2(0.0f, minecartGoingNorth ? 15f : -6f));
    }
    UnityAction unityAction2 = onLoad;
    if (unityAction2 != null)
      unityAction2();
    yield return (object) null;
    GameManager.SceneTransitioning = false;
    yield return (object) null;
    PlatformManager.Instance.NormalCPUPerformance();
    if (fadeType != SceneFadeType.None)
      yield return (object) this.FadeIn(fadeType, frames);
    Player.Instance.RemovePauseObject("screenfade");
    try
    {
      UnityAction loadingDecorations = ScenePortalManager.onFinishLoadingDecorations;
      if (loadingDecorations != null)
        loadingDecorations();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    Player.Instance.GetComponent<Collider2D>().enabled = true;
    Tooltip.Instance.Startup();
    Debug.Log((object) "Done");
    Application.runInBackground = GameManager.Multiplayer || Settings.RunInBackground;
    UnityAction unityAction3 = onComplete;
    if (unityAction3 != null)
      unityAction3();
  }

  private IEnumerator SameSceneChangeRoutine(
    Vector2 playerDestination,
    UnityAction onComplete = null,
    UnityAction onFade = null,
    UnityAction onLoad = null,
    SceneFadeType fadeInOut = SceneFadeType.None,
    float fadeMultiplier = 1f)
  {
    GameManager.SceneTransitioning = true;
    this.screenFade.raycastTarget = true;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) Player.Instance.gameObject);
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.sceneTransition, 0.5f);
    float frames = 18f * fadeMultiplier;
    Player.Instance.AddPauseObject("screenfade");
    yield return (object) this.FadeOut(fadeInOut, frames);
    this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 1f);
    UnityAction unityAction1 = onFade;
    if (unityAction1 != null)
      unityAction1();
    Player.Instance.SetPosition((Vector3) playerDestination);
    UnityAction unityAction2 = onLoad;
    if (unityAction2 != null)
      unityAction2();
    yield return (object) this.FadeIn(fadeInOut, frames);
    this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    Player.Instance.RemovePauseObject("screenfade");
    GameManager.SceneTransitioning = false;
    this.screenFade.raycastTarget = false;
    this.blockingPanel.SetActive(false);
    this.loadingImg.SetActive(false);
    UnityAction unityAction3 = onComplete;
    if (unityAction3 != null)
      unityAction3();
  }

  private IEnumerator FadeOut(SceneFadeType fadeType, float frames)
  {
    this.blockingPanel.SetActive(true);
    Debug.Log((object) "Fading out");
    int i;
    switch (fadeType)
    {
      case SceneFadeType.Fade:
        for (i = 0; (double) i <= (double) frames; ++i)
        {
          this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, (float) i / frames);
          yield return (object) new WaitForFixedUpdate();
        }
        if (!Cutscene.Active)
          this.loadingImg.SetActive(true);
        this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 1f);
        break;
      case SceneFadeType.Circle:
        frames *= 1.25f;
        this.screenCircle.gameObject.SetActive(true);
        for (i = 0; (double) i <= (double) frames; ++i)
        {
          this.screenCircle.transform.position = Player.Instance.Camera.WorldToScreenPoint(Player.Instance.Graphics.position) + new Vector3(0.0f, 0.75f);
          float num1 = (float) (((double) frames - (double) i) / (double) frames + 0.0099999997764825821);
          float num2 = num1 * (num1 * 10f);
          this.screenCircle.transform.localScale = new Vector3(num2, num2, num2);
          yield return (object) new WaitForFixedUpdate();
        }
        if (!Cutscene.Active)
          this.loadingImg.SetActive(true);
        this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 1f);
        break;
      default:
        this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 1f);
        if (Cutscene.Active)
          break;
        this.loadingImg.SetActive(true);
        break;
    }
  }

  private IEnumerator FadeIn(SceneFadeType fadeType, float frames)
  {
    this.loadingImg.SetActive(false);
    int i;
    switch (fadeType)
    {
      case SceneFadeType.Fade:
        for (i = 0; (double) i <= (double) frames; ++i)
        {
          this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, (frames - (float) i) / frames);
          yield return (object) new WaitForFixedUpdate();
        }
        this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
        break;
      case SceneFadeType.Circle:
        this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
        frames *= 1.25f;
        for (i = 0; (double) i <= (double) frames; ++i)
        {
          this.screenCircle.transform.position = Player.Instance.Camera.WorldToScreenPoint(Player.Instance.Graphics.position) + new Vector3(0.0f, 0.75f);
          float num1 = (float) ((double) i / (double) frames + 0.0099999997764825821);
          float num2 = num1 * (num1 * 10f);
          this.screenCircle.transform.localScale = new Vector3(num2, num2, num2);
          yield return (object) new WaitForFixedUpdate();
        }
        this.screenCircle.gameObject.SetActive(false);
        Debug.Log((object) "Fading in");
        break;
      default:
        this.screenFade.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
        break;
    }
    this.blockingPanel.SetActive(false);
  }

  private IEnumerator LoadTextRoutine()
  {
label_1:
    this.loadingGameTMP.text = this.loadGameText;
    for (int i = 0; i < 3; ++i)
    {
      this.loadingGameTMP.text += ".";
      yield return (object) new WaitForSeconds(0.75f);
    }
    goto label_1;
  }

  private Vector2? GetPlayerDestinationForMineMap(bool goingNorth, string mapName)
  {
    switch (mapName)
    {
      case "DynusAltar":
        if (!goingNorth)
          return new Vector2?(new Vector2(187.875f, 129.5522f));
        break;
      case "GloriteMines1":
        return new Vector2?(goingNorth ? new Vector2(122.875f, 107.8303f) : new Vector2(122.875f, 128.3148f));
      case "GloriteMines2":
        return new Vector2?(goingNorth ? new Vector2(53.875f, 146.7212f) : new Vector2(53.875f, 167.2056f));
      case "GloriteMines3":
        return new Vector2?(goingNorth ? new Vector2(102.875f, 209.6537f) : new Vector2(102.875f, 230.1381f));
      case "GloriteMines4":
        return new Vector2?(goingNorth ? new Vector2(122.875f, 107.8303f) : new Vector2(122.875f, 128.3148f));
      case "GloriteMines5":
        return new Vector2?(goingNorth ? new Vector2(122.875f, 105.1197f) : new Vector2(122.875f, 127.254105f));
      case "MineBoss":
        return new Vector2?(goingNorth ? new Vector2(152.7917f, 28.87006f) : new Vector2(152.7917f, 28.87006f));
      case "Mines10A":
      case "Mines20A":
      case "Mines30A":
      case "Mines40A":
        return new Vector2?(goingNorth ? new Vector2(94.875f, 77.6015f) : new Vector2(94.875f, 98.0859f));
      case "Mines12":
      case "Mines27":
      case "Mines37":
      case "Mines4":
      case "Mines49":
        return new Vector2?(goingNorth ? new Vector2(167.875f, 23.2132f) : new Vector2(167.875f, 43.69764f));
      case "Mines13":
      case "Mines17":
      case "Mines22":
      case "Mines24":
      case "Mines31":
      case "Mines38":
      case "Mines44":
      case "Mines48":
      case "Mines8":
      case "Mines9":
        return new Vector2?(goingNorth ? new Vector2(124.875f, 150.4924f) : new Vector2(124.875f, 170.9769f));
      case "Mines16":
      case "Mines21":
      case "Mines3":
      case "Mines34":
      case "Mines41":
        return new Vector2?(goingNorth ? new Vector2(94.875f, 79.19249f) : new Vector2(94.875f, 99.6769f));
      case "Mines18":
      case "Mines29":
      case "Mines33":
      case "Mines43":
      case "Mines6":
        return new Vector2?(goingNorth ? new Vector2(124.875f, 115.1371f) : new Vector2(124.875f, 135.6215f));
      case "Quarry":
        if (!goingNorth)
          return new Vector2?(new Vector2(97.875f, 107.93f));
        break;
      default:
        return new Vector2?(goingNorth ? new Vector2(24.875f, 9.071068f) : new Vector2(24.875f, 29.5555115f));
    }
    return new Vector2?();
  }

  private void SpawnFoliage(string scene)
  {
    if (!(scene == "2playerfarm"))
      return;
    SingletonBehaviour<FoliageManager>.Instance?.SpawnInitialFoliage();
  }
}
