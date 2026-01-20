// Decompiled with JetBrains decompiler
// Type: Wish.UIHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using BeardedManStudios.Forge.Networking.Unity;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using Mirror;
using QFSW.QC;
using Rewired;
using Steamworks;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class UIHandler : MonoBehaviour, IPlayerOwnerInitialized
{
  public static UIHandler Instance;
  [SerializeField]
  public GameObject _inventoryUI;
  [SerializeField]
  public GameObject _inventoryPanel;
  [SerializeField]
  public GameObject itemIconsPanel;
  [SerializeField]
  private GameObject _externalUI;
  [SerializeField]
  private GameObject _wishBottle;
  [SerializeField]
  private RectTransform _actionBar;
  [SerializeField]
  private GameObject _questUI;
  [SerializeField]
  private PlayerSettings _settings;
  [SerializeField]
  private GameObject _saveButton;
  [SerializeField]
  private GameObject _loadingImage;
  [SerializeField]
  private TextMeshProUGUI _loadingText;
  [SerializeField]
  private GameObject _overnightUI;
  [SerializeField]
  private GameObject _sleepUI;
  [SerializeField]
  private GameObject _eodUI;
  [SerializeField]
  private GameObject helpNotifications;
  [SerializeField]
  public Transform topBar;
  [SerializeField]
  public Transform bottomBar;
  public GameObject skillsButton;
  public GameObject questButton;
  public TextMeshProUGUI skillsTMP;
  public TextMeshProUGUI questTMP;
  public Skills skills;
  public Map map;
  public EndOfDayScreen endOfDayScreen;
  public PlayerSettings playerSettings;
  public Selector selector;
  private SpellSelection[] spellSelections;
  private Canvas canvas;
  private PlayerInventory playerInventory;
  public static UnityAction OnInventoryClosed;
  public static UnityAction OnInventoryOpened;
  public UnityAction OnCompleteOvernight;
  public Camera playerCamera;
  private KeyCode cachedSkillsKey;
  private KeyCode cachedQuestsKey;
  private string cachedSkillsKeyString;
  private string cachedQuestsKeyString;
  private bool uiHidden;
  private Tween hideTween;
  protected Tween hideActionBarTween;
  protected Tween showActionBarTween;
  public static bool unloadingGame;
  private float timeStartedOvernight;
  private bool readyToCompleteOvernight;
  private bool completeOvernight;
  protected bool uiOpen;
  protected Transform originalParent;
  protected GameObject externalUI;
  protected IExternalUIHandler externalUIHandler;

  public GameObject ExternalUI => this._externalUI;

  public Inventory ExternalInventory { get; set; }

  public bool InventoryUiActiveInHierarchy
  {
    get
    {
      return QuantumConsole.Instance.IsActive || this.uiOpen || this._inventoryUI.activeInHierarchy || DialogueController.Instance.DialogueOnGoing || SingletonBehaviour<QuestRewards>.Instance.AcceptingRewards || this.AnotherUIOpen;
    }
  }

  public static bool InventoryOpen
  {
    get
    {
      if (!(bool) (UnityEngine.Object) UIHandler.Instance)
        return false;
      if (UIHandler.Instance._inventoryUI.activeInHierarchy || (bool) (UnityEngine.Object) UIHandler.Instance._externalUI && UIHandler.Instance._externalUI.activeInHierarchy)
        return true;
      return (bool) (UnityEngine.Object) UIHandler.Instance.externalUI && UIHandler.Instance.externalUI.activeInHierarchy;
    }
  }

  public static bool UIWasOpenThisFrame { get; set; }

  public bool AnotherUIOpen { get; set; }

  public bool IsEndofDayScreenOpen { get; set; }

  public static bool IsInputFieldFocused()
  {
    GameObject selectedGameObject = EventSystem.current.currentSelectedGameObject;
    return (UnityEngine.Object) selectedGameObject != (UnityEngine.Object) null && (UnityEngine.Object) selectedGameObject.GetComponent<InputField>() != (UnityEngine.Object) null;
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    bool active = Cutscene.Active;
    bool buttonDown1 = PlayerInput.GetButtonDown(Button.Settings, true);
    bool buttonDown2 = PlayerInput.GetButtonDown(Button.Escape, true);
    bool buttonDown3 = PlayerInput.GetButtonDown("Close");
    if (!GameManager.SceneTransitioning && (buttonDown1 | buttonDown2 || MouseVisualManager.UsingController && PlayerInput.GetButtonDown("UICancel")) && !RewiredManager.KeybindsOpen)
    {
      if (QuantumConsole.Instance.IsActive)
        QuantumConsole.Instance.Deactivate();
      else if (this.uiOpen)
      {
        Player.Instance.Teleporting = false;
        this.CloseExternalUI();
      }
      else if (this._inventoryUI.activeInHierarchy)
        this.CloseInventory();
      else if (buttonDown1)
      {
        if (Player.Instance.Teleporting)
          return;
        this.OpenInventory(6, false);
      }
    }
    if (buttonDown3 && SingletonBehaviour<HelpTooltips>.Instance.HasNotifications)
    {
      SingletonBehaviour<HelpTooltips>.Instance.CompleteCurrentNotification();
      if (PlayerInput.GetButtonDown("Pickup"))
        ControlGuide.Instance.SetTaskComplete("Return");
    }
    if (!active && (UnityEngine.Object) this.externalUI == (UnityEngine.Object) null)
      this.HandleInventoryInputs();
    this.HandleInteractButton();
    if (!this.completeOvernight)
      this.HandleOvernightUI();
    QuantumConsole.Instance.CanOpen = PlayerInput.AllowInput;
    if (!active)
    {
      this.skillsButton.gameObject.SetActive(true);
      this.questButton.gameObject.SetActive(true);
      int cachedSkillsKey = (int) this.cachedSkillsKey;
      int cachedQuestsKey = (int) this.cachedQuestsKey;
      if (this.cachedSkillsKey != Settings.UserSettings.GetKeyBind(Button.Skills).keyCode || SetLanguage.LanguageChangedThisFrame)
        this.UpdateSkillUI();
      if (this.cachedQuestsKey != Settings.UserSettings.GetKeyBind(Button.Quests).keyCode || SetLanguage.LanguageChangedThisFrame)
        this.UpdateQuestUI();
    }
    else
    {
      this.skillsButton.gameObject.SetActive(false);
      this.questButton.gameObject.SetActive(false);
    }
    Rewired.Player player = ReInput.players.GetPlayer(0);
    if (this.InventoryUiActiveInHierarchy)
    {
      player.controllers.maps.SetMapsEnabled(false, "Player");
      player.controllers.maps.SetMapsEnabled(true, "UI");
    }
    else
    {
      player.controllers.maps.SetMapsEnabled(true, "Player");
      player.controllers.maps.SetMapsEnabled(false, "UI");
    }
    if (this._overnightUI.activeInHierarchy)
      player.controllers.maps.SetMapsEnabled(true, "UI");
    if (!this._inventoryUI.activeInHierarchy || RewiredManager.KeybindsOpen)
      return;
    if (PlayerInput.GetButtonDown("TabLeft"))
    {
      this.playerInventory.OpenMajorPanel(Utilities.Mod(this.playerInventory.majorTabIndex - 1, 7));
      this.playerInventory.PlaySound();
    }
    if (!PlayerInput.GetButtonDown("TabRight"))
      return;
    this.playerInventory.OpenMajorPanel(Utilities.Mod(this.playerInventory.majorTabIndex + 1, 7));
    this.playerInventory.PlaySound();
  }

  private void UpdateQuestUI()
  {
    this.cachedQuestsKey = Settings.UserSettings.GetKeyBind(Button.Quests).keyCode;
    this.cachedQuestsKeyString = this.cachedQuestsKey.ToString();
    if (MouseVisualManager.UsingController)
      this.questTMP.text = ScriptLocalization.Quests ?? "";
    else
      this.questTMP.text = $"{ScriptLocalization.Quests} [{this.cachedQuestsKeyString}]";
  }

  private void UpdateSkillUI()
  {
    this.cachedSkillsKey = Settings.UserSettings.GetKeyBind(Button.Skills).keyCode;
    this.cachedSkillsKeyString = this.cachedSkillsKey.ToString();
    if (MouseVisualManager.UsingController)
      this.skillsTMP.text = ScriptLocalization.Tooltips_SkillTree_Title ?? "";
    else
      this.skillsTMP.text = $"{ScriptLocalization.Tooltips_SkillTree_Title} [{this.cachedSkillsKeyString}]";
  }

  private void LateUpdate() => UIHandler.UIWasOpenThisFrame = UIHandler.InventoryOpen;

  private void HandleSettingsOrEscape(bool isUIOpen)
  {
    if (QuantumConsole.Instance.IsActive)
      QuantumConsole.Instance.Deactivate();
    else if (isUIOpen)
      this.CloseExternalUI();
    else if (this._inventoryUI.activeInHierarchy)
      this.CloseInventory();
    else
      this.OpenInventory(6, false);
  }

  private void HandleInventoryInputs()
  {
    if (Cutscene.Active || (UnityEngine.Object) this.externalUI != (UnityEngine.Object) null)
      return;
    if (PlayerInput.GetButtonDown(Button.Inventory))
    {
      if (this._inventoryUI.activeInHierarchy)
        this.CloseInventory();
      else if (!GameManager.SceneTransitioning)
      {
        this.OpenInventory();
        SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(18);
      }
    }
    if (PlayerInput.GetButtonDown(Button.Skills))
    {
      if (this.playerInventory.IsSkillTreeOpen())
        this.CloseInventory();
      else if (!GameManager.SceneTransitioning)
      {
        this.skills.EnablePanelWithAvailableSkillPoint();
        this.OpenInventory(1);
        SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(20);
      }
    }
    if (PlayerInput.GetButtonDown(Button.Quests))
    {
      if (this.playerInventory.IsQuestLogOpen())
        this.CloseInventory();
      else if (!GameManager.SceneTransitioning)
      {
        this.OpenInventory(3);
        SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(21);
      }
    }
    if (!PlayerInput.GetButtonDown(Button.Map))
      return;
    if (this.playerInventory.IsMapOpen())
    {
      this.CloseInventory();
    }
    else
    {
      if (GameManager.SceneTransitioning)
        return;
      this.OpenInventory(4);
      SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(19);
    }
  }

  private void OnEnable()
  {
    JoystickGlyphs.OnChangedControllerType += new Action(this.UpdateSkillUI);
    JoystickGlyphs.OnChangedControllerType += new Action(this.UpdateQuestUI);
  }

  private void OnDisable()
  {
    JoystickGlyphs.OnChangedControllerType -= new Action(this.UpdateSkillUI);
    JoystickGlyphs.OnChangedControllerType -= new Action(this.UpdateQuestUI);
  }

  private void HandleInteractButton()
  {
    if (!PlayerInput.GetButtonDown(Button.Interact, true))
      return;
    if (this.readyToCompleteOvernight)
      Player.Instance.CompleteOvernight = true;
    if (!DialogueController.Instance.DialogueOnGoing || !QuantumConsole.Instance.IsActive)
      return;
    QuantumConsole.Instance.Deactivate();
  }

  private void HandleOvernightUI()
  {
    if (this.completeOvernight)
      return;
    if ((double) Time.time > (double) this.timeStartedOvernight + 30.0)
    {
      int num = this._overnightUI.activeInHierarchy ? 1 : 0;
    }
    if (GameManager.Multiplayer)
    {
      if (!Player.Instance.CompleteOvernight || (double) Time.time < (double) this.timeStartedOvernight + 5.0)
      {
        foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
        {
          if (!networkGamePlayer.completeOvernight)
            return;
        }
      }
      this.CompleteOvernightUI();
    }
    else
    {
      if (!Player.Instance.CompleteOvernight)
        return;
      this.CompleteOvernightUI();
    }
  }

  public void OpenInventory(int majorPanel = 0, bool playAudio = true)
  {
    this.HideSpellSelectionsIfNeeded();
    if (!this._inventoryUI.activeInHierarchy)
      this._inventoryPanel.transform.DOUIFadeIn(90f);
    this._inventoryUI.SetActive(true);
    UnityAction onInventoryOpened = UIHandler.OnInventoryOpened;
    if (onInventoryOpened != null)
      onInventoryOpened();
    this.playerInventory.EnableInventory(majorPanel);
    ControlGuide.Instance.OpenControlGuide(true);
    Time.timeScale = GameManager.Multiplayer ? 1f : 0.0f;
    if (playAudio)
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.uiOpen, 0.12f);
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this._questUI.transform.GetChild(0));
    this.EnableCamera();
  }

  public void EnableCamera()
  {
    if (!((UnityEngine.Object) this.playerCamera != (UnityEngine.Object) null))
      return;
    this.playerCamera.enabled = true;
  }

  public void OpenSettings()
  {
  }

  public void CloseSettings()
  {
  }

  public void CloseInventory() => this.CloseInventory(true);

  public void CloseInventory(bool playAudio)
  {
    this._inventoryUI.SetActive(false);
    UIHandler.DropAndAddCurrentItem();
    Player.Instance.PlayerInventory.SavePlayerInventory();
    UnityAction onInventoryClosed = UIHandler.OnInventoryClosed;
    if (onInventoryClosed != null)
      onInventoryClosed();
    ControlGuide.Instance.CloseControlGuide(true);
    ControlGuide.Instance.OpenControlGuide(false);
    if (DialogueController.Instance.DialogueOnGoing && MouseVisualManager.UsingController)
      DialogueController.Instance.ResetMouseToOption();
    if (playAudio)
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.uiClose, 0.1f);
    Tooltip.Instance.DisableTooltip(Tooltip.Instance.CurrentIcon);
    this.map.RetractMap();
    Time.timeScale = 1f;
    if ((bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.transform.GetChild(0));
    if ((UnityEngine.Object) this.playerCamera != (UnityEngine.Object) null)
      this.playerCamera.enabled = false;
    if (PlayerInput.GetButtonDown("UICancel"))
      ControlGuide.Instance.SetTaskComplete("Return");
    this.ShowActionBarIfAllowed();
  }

  private static void DropAndAddCurrentItem()
  {
    if (!((UnityEngine.Object) Inventory.CurrentItemIcon != (UnityEngine.Object) null))
      return;
    Player.Instance.Inventory.AddItem(Inventory.CurrentItemIcon.item, Inventory.CurrentItemIcon.amount, false);
    Inventory.CurrentItemIcon.OnPointerExit((PointerEventData) null);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) Inventory.CurrentItemIcon.gameObject);
  }

  public void EnableWishBottle() => this._wishBottle.SetActive(true);

  public void DisableWishBottle() => this._wishBottle.SetActive(false);

  public void Initialize()
  {
    UIHandler.Instance = this;
    Debug.Log((object) "Initializing UI Handler");
    this.canvas = this.GetComponent<Canvas>();
    this._inventoryUI.SetActive(false);
    this._overnightUI.SetActive(false);
    this.playerInventory = this.GetComponent<PlayerInventory>();
    this.spellSelections = this.GetComponentsInChildren<SpellSelection>(true);
    this._settings.Initialize();
    UIHandler.unloadingGame = false;
    foreach (EncylopediaItemPanel componentsInChild in this.GetComponentsInChildren<EncylopediaItemPanel>(true))
      componentsInChild.Setup();
    foreach (EncylopediaEnemyPanel componentsInChild in this.GetComponentsInChildren<EncylopediaEnemyPanel>(true))
      componentsInChild.Setup();
    this._saveButton.SetActive(false);
  }

  public void ShowAllUI(bool fast = false)
  {
    this.uiHidden = false;
    this.ShowActionBar(true);
    ControlGuide.Instance.OpenControlGuide(false);
    this.helpNotifications.SetActive(true);
    SingletonBehaviour<GameManager>.Instance?.EnableUI(fast);
  }

  public void HideAllUI(bool fast = false, bool gameManagerUI = true)
  {
    this.HideActionBar(true);
    ControlGuide.Instance.CloseControlGuide(false);
    this.uiHidden = true;
    this.helpNotifications.SetActive(false);
    if (!gameManagerUI)
      return;
    SingletonBehaviour<GameManager>.Instance?.DisableUI(fast);
  }

  public void HideActionBar(bool animate, bool hideQuestUI = true)
  {
    if (this.uiHidden || this.hideActionBarTween != null)
      return;
    this._actionBar.DOKill();
    Tween showActionBarTween = this.showActionBarTween;
    if (showActionBarTween != null)
      showActionBarTween.Kill();
    this.showActionBarTween = (Tween) null;
    if (hideQuestUI)
      SingletonBehaviour<QuestTracker>.Instance?.SetTempVisible(false);
    if (animate)
    {
      this.hideActionBarTween = (Tween) this._actionBar.DOAnchorPos(new Vector2(0.0f, -120f), 0.4f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutCubic).OnComplete<TweenerCore<Vector2, Vector2, VectorOptions>>((TweenCallback) (() =>
      {
        this._actionBar.gameObject.SetActive(false);
        if (!hideQuestUI)
          return;
        this._questUI.SetActive(false);
      })).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    }
    else
    {
      this._actionBar.gameObject.SetActive(false);
      this._questUI.SetActive(false);
    }
  }

  public void ShowActionBar(bool animate)
  {
    if (this.uiHidden)
      return;
    this._actionBar.gameObject.SetActive(true);
    this._questUI.SetActive(true);
    this._actionBar.DOKill();
    Tween hideActionBarTween = this.hideActionBarTween;
    if (hideActionBarTween != null)
      hideActionBarTween.Kill();
    this.hideActionBarTween = (Tween) null;
    SingletonBehaviour<QuestTracker>.Instance?.SetToPlayerPrefVisible(skipToggleAnimation: true);
    if (animate)
    {
      Tween showActionBarTween = this.showActionBarTween;
      if (showActionBarTween != null)
        showActionBarTween.Kill();
      this.showActionBarTween = (Tween) this._actionBar.DOAnchorPos(Vector2.zero, 0.4f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    }
    else
    {
      if (this.showActionBarTween == null)
        return;
      this._actionBar.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
  }

  private void ShowActionBarIfAllowed()
  {
    if (this.ShouldKeepActionBarHidden())
      this.HideActionBar(true, false);
    else
      this.ShowActionBar(true);
  }

  private bool ShouldKeepActionBarHidden()
  {
    return (bool) (UnityEngine.Object) DialogueController.Instance && DialogueController.Instance.DialogueOnGoing;
  }

  private void HideSpellSelectionsIfNeeded()
  {
    if (MouseVisualManager.UsingController || (bool) (UnityEngine.Object) PlatformManager.Instance && PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch)
      return;
    if (this.spellSelections == null || this.spellSelections.Length == 0)
      this.spellSelections = UnityEngine.Object.FindObjectsOfType<SpellSelection>(true);
    foreach (SpellSelection spellSelection in this.spellSelections)
      spellSelection?.HideSpellSelection();
  }

  public void OpenInventoryAndStartSettingSpell(int spell)
  {
    Debug.Log((object) "Open Inventory and Start Setting Spell");
    ItemImage itemImage = (ItemImage) null;
    switch (spell)
    {
      case 0:
        itemImage = this.GetComponent<SpellSelectionHandler>().spell1.GetComponent<ItemImage>();
        break;
      case 1:
        itemImage = this.GetComponent<SpellSelectionHandler>().spell2.GetComponent<ItemImage>();
        break;
      case 2:
        itemImage = this.GetComponent<SpellSelectionHandler>().spell3.GetComponent<ItemImage>();
        break;
      case 3:
        itemImage = this.GetComponent<SpellSelectionHandler>().spell4.GetComponent<ItemImage>();
        break;
    }
    if (!((UnityEngine.Object) itemImage != (UnityEngine.Object) null) || !itemImage.gameObject.activeInHierarchy)
      return;
    if ((MouseVisualManager.UsingController ? 1 : (!(bool) (UnityEngine.Object) PlatformManager.Instance ? 0 : (PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch ? 1 : 0))) != 0)
    {
      this.OpenInventory();
      DOVirtual.DelayedCall(0.275f, (TweenCallback) (() => itemImage.OnSubmit((BaseEventData) null)));
    }
    else
      itemImage.OnSubmit((BaseEventData) null);
  }

  public void InviteFriends()
  {
    SteamFriends.ActivateGameOverlayInviteDialog(SteamLobby.selectedLobby);
  }

  public void ExitGame()
  {
    if (UIHandler.unloadingGame)
      return;
    Time.timeScale = 1f;
    SingletonBehaviour<GameSave>.Instance.SaveGame();
    SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    this.CloseInventory();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, onFadeOutComplete: new UnityAction(UIHandler.UnloadGame));
  }

  public void SaveGame()
  {
    if (UIHandler.unloadingGame)
      return;
    Time.timeScale = 1f;
    SingletonBehaviour<GameSave>.Instance.SaveGame();
    SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    this.CloseInventory();
  }

  public static void ExitGameImmediate()
  {
    if (UIHandler.unloadingGame)
      return;
    Time.timeScale = 1f;
    SingletonBehaviour<GameSave>.Instance.SaveGame();
    SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, onFadeOutComplete: new UnityAction(UIHandler.UnloadGame));
  }

  public static void UnloadGame()
  {
    if (UIHandler.unloadingGame)
      return;
    Time.timeScale = 1f;
    GameManager.SceneTransitioning = true;
    UIHandler.unloadingGame = true;
    if ((bool) (UnityEngine.Object) NetworkManager.singleton)
    {
      if (NetworkServer.active)
        NetworkManager.singleton.StopHost();
      else
        NetworkManager.singleton.StopClient();
      if (GameManager.Multiplayer && (UnityEngine.Object) Transport.activeTransport != (UnityEngine.Object) null)
        NetworkClient.OnTransportDisconnected();
    }
    try
    {
      Debug.Log((object) ("Attemping to unload " + ScenePortalManager.ActiveSceneIndex.ToString()));
      SceneManager.UnloadSceneAsync((int) ScenePortalManager.ActiveSceneIndex).completed += (Action<AsyncOperation>) (operation =>
      {
        foreach (GameObject rootGameObject in SharedManager.Instance.gameObject.scene.GetRootGameObjects())
        {
          if ((!(bool) (UnityEngine.Object) SharedManager.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) SharedManager.Instance.gameObject)) && (!(bool) (UnityEngine.Object) Player.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) Player.Instance.gameObject)) && (!(bool) (UnityEngine.Object) MainThreadManager.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) MainThreadManager.Instance.gameObject)) && (!(bool) (UnityEngine.Object) NetworkLobbyManager.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) NetworkLobbyManager.Instance.gameObject)) && (!(bool) (UnityEngine.Object) LanguageLoader.LanguageManager || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) LanguageLoader.LanguageManager.gameObject)))
            DestroyUtilities.DestroyDebug((UnityEngine.Object) rootGameObject);
        }
        UIHandler.ResetEvents();
      });
    }
    catch (Exception ex)
    {
      Debug.Log((object) ex);
      foreach (GameObject rootGameObject in SharedManager.Instance.gameObject.scene.GetRootGameObjects())
      {
        if ((!(bool) (UnityEngine.Object) SharedManager.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) SharedManager.Instance.gameObject)) && (!(bool) (UnityEngine.Object) Player.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) Player.Instance.gameObject)) && (!(bool) (UnityEngine.Object) MainThreadManager.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) MainThreadManager.Instance.gameObject)) && (!(bool) (UnityEngine.Object) NetworkLobbyManager.Instance || !((UnityEngine.Object) rootGameObject == (UnityEngine.Object) NetworkLobbyManager.Instance.gameObject)))
          DestroyUtilities.DestroyDebug((UnityEngine.Object) rootGameObject);
      }
      UIHandler.ResetEvents();
      throw;
    }
  }

  public static void ResetEvents()
  {
    SingletonBehaviour<GameSave>.Instance.LoadedWorld = (WorldData) null;
    SceneManager.LoadScene(1);
    if ((UnityEngine.Object) Player.Instance != (UnityEngine.Object) null)
    {
      Player.Instance.ShowPetGraphics();
      DestroyUtilities.DestroyDebug((UnityEngine.Object) Player.Instance.gameObject);
      Player.Instance = (Player) null;
    }
    Player.OnEnterCombat = (UnityAction) null;
    Player.OnExitCombat = (UnityAction) null;
    Player.spell1Event = (UnityAction<Vector2, byte[]>) null;
    Player.spell2Event = (UnityAction<Vector2, byte[]>) null;
    Player.spell3Event = (UnityAction<Vector2, byte[]>) null;
    Player.spell4Event = (UnityAction<Vector2, byte[]>) null;
    Player.OnObtainedWeapon = (UnityAction) null;
    Player.OnPlayerInitializedAsOwner = (UnityAction) null;
    Player.onAirSkip = (UnityAction) null;
    Player.onCompleteSleep = (UnityAction) null;
    Player.useEvent = (UnityAction<Vector2, byte[]>) null;
    Player.onPassOut = (UnityAction) null;
    Player.onDying = (UnityAction) null;
    JoystickGlyphs.OnChangedControllerType = (Action) null;
    GameManager.onDecorationPlaced = (UnityAction<SerializedVector4Int, int, short, byte[]>) null;
    GameManager.onDecorationMetaUpdated = (UnityAction<Vector3Int, short, byte[]>) null;
    GameManager.onDecorationDeleted = (UnityAction<Vector3Int, Vector2Int, short>) null;
    GameManager.onGameManagerInitialized = (UnityAction) null;
    GameManager.initialized = false;
    GameManager.decorationPlacedQueueOnLevelLoad.Clear();
    QuantumConsole.Instance.onSentText = (UnityAction<string>) null;
    GameSave.onSetProgressBoolWorld = (UnityAction<string, bool>) null;
    GameSave.onSetProgressFloatWorld = (UnityAction<string, float>) null;
    GameSave.onSetProgressIntWorld = (UnityAction<string, int>) null;
    GameSave.onSetProgressStringWorld = (UnityAction<string, string>) null;
    GameSave.onSetProgressBoolWorldFromRPC = (UnityAction<string, bool>) null;
    GameSave.onSetProgressFloatWorldFromRPC = (UnityAction<string, float>) null;
    GameSave.onSetProgressIntWorldFromRPC = (UnityAction<string, int>) null;
    GameSave.onSetProgressStringWorldFromRPC = (UnityAction<string, string>) null;
    GameSave.onSetProgressStringWorldFromRPC = (UnityAction<string, string>) null;
    GameSave.onAddCoins = (UnityAction<Vector3Int, int, MoneySource>) null;
    GameSave.onAddTickets = (UnityAction<Vector3Int, int, MoneySource>) null;
    GameSave.onAddOrbs = (UnityAction<Vector3Int, int, MoneySource>) null;
    Axe.onAxeHit = (UnityAction<Vector3Int, Vector2, short, bool>) null;
    Pickaxe.onPickaxeHit = (UnityAction<Vector3Int, Vector2, short, bool>) null;
    Hoe.onHoe = (UnityAction) null;
    WateringCan.onWater = (UnityAction<int>) null;
    WateringCan.onWateringCanEmpty = (UnityAction) null;
    WateringCan.onFillUpWateringCan = (UnityAction) null;
    WateringCan.OverWaterSource = false;
    Seeds.onPlant = (UnityAction<int>) null;
    Crop.onCropWatered = (UnityAction<int>) null;
    Crop.onCropInfused = (UnityAction<int>) null;
    Crop.onCropPickedUp = (UnityAction<int>) null;
    FishingRod.winMiniGame = (UnityAction) null;
    FishSpawnManager.CanSpawnFish = true;
    UIHandler.OnInventoryClosed = (UnityAction) null;
    UIHandler.OnInventoryOpened = (UnityAction) null;
    LiamWheat.onCutLiamWheat = (UnityAction) null;
    AI.onAIInitialized = (UnityAction<ushort, AI>) null;
    QuestList.OnAcceptQuest = (UnityAction<Quest>) null;
    FishingPermit.onActivateLicense = (UnityAction) null;
    AnimalSpawnItem.onCreateAnimal = (UnityAction<AnimalPositionData>) null;
    PetSpawnItem.onCreatePet = (UnityAction<PetPositionData>) null;
    NPCManager.onDeleteAnimal = (UnityAction<AnimalPositionData>) null;
    NPCManager.onDeletePet = (UnityAction<PetPositionData>) null;
    Pet.onPetEvent = (UnityAction<PetPositionData, AnimalEventType>) null;
    Animal.onAnimalEvent = (UnityAction<AnimalPositionData, AnimalEventType>) null;
    DayCycle.OnDayEnd = (UnityAction) null;
    DayCycle.OnDayStart = (UnityAction) null;
    DayCycle.OnHourChange = (UnityAction<int, int>) null;
    SingletonBehaviour<GameSave>.Instance.LoadedGame = false;
    SingletonBehaviour<ScenePortalManager>.Instance.FinishedLoadingGame = false;
    SingletonBehaviour<ScenePortalManager>.Instance.FinishedLoadingInitialScenes = false;
    ScenePortalManager.onLoadedWorld = (UnityAction) null;
    ScenePortalManager.onLoadedScenes = (UnityAction) null;
    ScenePortalManager.onLoadedScene = (UnityAction) null;
    ScenePortalManager.onFinishLoadingDecorations = (UnityAction) null;
    GameManager.SceneTransitioning = false;
    Cutscene.WithinMultipartCutscene = false;
    Cutscene.Active = false;
    Cutscene.InInstancedCustcene = false;
    CharacterData.onAddEXP = (UnityAction<ProfessionType, float>) null;
    CharacterData.onLevelUp = (UnityAction<ProfessionType, int>) null;
    PlayerInput.disableInputObjects = new HashSet<string>();
    PlayerInput.AllowArrowKeys = true;
    PlayerInput.AllowMovement = true;
    PlayerInput.DisabledButtons = new Dictionary<Button, HashSet<string>>();
    TileManager.onPlaceTile = (UnityAction<Vector2Int, short, byte>) null;
    TileManager.onFarm = (UnityAction<Vector2Int, short, byte>) null;
    TileManager.farmType = FarmType.Normal;
    BookHandler.onCloseBook = (UnityAction) null;
    Cart.currentRoom = 0;
    Cart.rewardRoom = "";
    SkillNode.onSetSkillNode = (UnityAction<int, int>) null;
    SteamLobby.LeaveLobby();
    SteamLobby.selectedLobby = CSteamID.Nil;
    ScenePortalSpot.playerHouseNumber = 0;
    FishSpawnManager.fishSpawnGlobalMultiplier = 1f;
    CombatDungeon.CurrentFloor = 0;
    CombatDungeon.CompletedFloor = 0;
    PlayerHouse.currentHouseData = (HouseData) null;
    ChestManager.inventories.Clear();
    ChestManager.associatedChests.Clear();
    ChestManager.OnChangedInventories = (Action) null;
  }

  public void ShowSleepUI() => this._overnightUI.SetActive(true);

  public void ShowOvernightUI()
  {
    this.completeOvernight = false;
    this.canvas.sortingOrder = 20;
    this.timeStartedOvernight = Time.time;
    this.readyToCompleteOvernight = false;
    this._overnightUI.SetActive(true);
    this.IsEndofDayScreenOpen = true;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.endOfDayScreen.gameObject);
    DOVirtual.DelayedCall(3f, (TweenCallback) (() => this.endOfDayScreen.DisplayAllCurrencySources()));
    DOVirtual.DelayedCall(5f, (TweenCallback) (() => this.readyToCompleteOvernight = true));
  }

  public void CompleteOvernightUI()
  {
    if ((bool) (UnityEngine.Object) this.canvas)
      this.canvas.sortingOrder = -2;
    this.endOfDayScreen.FadeOut();
    this._overnightUI.SetActive(false);
    this.IsEndofDayScreenOpen = false;
    try
    {
      UnityAction completeOvernight = this.OnCompleteOvernight;
      if (completeOvernight != null)
        completeOvernight();
    }
    catch (Exception ex)
    {
      Debug.Log((object) ex);
    }
    this.OnCompleteOvernight = (UnityAction) null;
    this.completeOvernight = true;
    Player.Instance.FinishSleeping();
    this.endOfDayScreen.ResetCurrencySources();
    this.endOfDayScreen.ResetXPSources();
    this.readyToCompleteOvernight = false;
  }

  public void OpenUI(
    GameObject ui,
    Transform parent,
    bool playAudio = true,
    bool animate = true,
    IExternalUIHandler externalUIHandler = null)
  {
    if (this.uiOpen)
      return;
    this.HideSpellSelectionsIfNeeded();
    ui.transform.SetParent(this.ExternalUI.transform);
    this.originalParent = parent;
    this.externalUI = ui;
    ui.gameObject.AddComponent<OnUICancel>().OnCancel += (Action) (() => this.CloseExternalUI(ui, playAudio));
    this.ExternalUI.SetActive(true);
    this.HideActionBar(true);
    ui.transform.localScale = Vector3.one;
    ui.transform.localPosition = Vector3.zero;
    ui.SetActive(true);
    this.uiOpen = true;
    PlayerInput.DisableInput("extUI");
    SingletonBehaviour<GameManager>.Instance.DisableUI(duration: 0.45f);
    if (externalUIHandler != null)
    {
      externalUIHandler.OpenUI();
      ui.transform.localPosition = (Vector3) externalUIHandler.UIPosition;
    }
    if (animate)
      ui.transform.DOUIFadeIn();
    this.externalUIHandler = externalUIHandler;
    if (!playAudio)
      return;
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.uiOpen, 0.1f);
  }

  public void CloseExternalUI() => this.CloseExternalUI(this.externalUI);

  public void CloseExternalUI(GameObject ui, bool playAudio = true)
  {
    if (!this.uiOpen || (UnityEngine.Object) ui != (UnityEngine.Object) this.externalUI)
      return;
    this.uiOpen = false;
    UIHandler.DropAndAddCurrentItem();
    this.originalParent.GetComponentInParent<IInteractable>()?.EndInteract(0);
    this.externalUI.transform.SetParent(this.originalParent);
    OnUICancel component;
    if (this.externalUI.gameObject.TryGetComponent<OnUICancel>(out component))
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component);
    this.ExternalUI.SetActive(false);
    this.ShowActionBarIfAllowed();
    this.externalUI.SetActive(false);
    this.externalUI = (GameObject) null;
    UnityAction onInventoryClosed = UIHandler.OnInventoryClosed;
    if (onInventoryClosed != null)
      onInventoryClosed();
    PlayerInput.EnableInput("extUI");
    SingletonBehaviour<GameManager>.Instance.EnableUI(duration: 0.6f);
    if (this.externalUIHandler != null && !this.externalUIHandler.Equals((object) null))
      this.externalUIHandler.CloseUI();
    this.externalUIHandler = (IExternalUIHandler) null;
    if (!playAudio)
      return;
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.uiClose, 0.1f);
  }

  public void CinematicBarsIn()
  {
    this.topBar.DOLocalMoveY(-30f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(DG.Tweening.UpdateType.Normal);
    this.bottomBar.DOLocalMoveY(30f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(DG.Tweening.UpdateType.Normal);
  }

  public void CinematicBarsOut()
  {
    this.topBar.DOLocalMoveY(30f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(DG.Tweening.UpdateType.Normal);
    this.bottomBar.DOLocalMoveY(-30f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(DG.Tweening.UpdateType.Normal);
  }
}
