// Decompiled with JetBrains decompiler
// Type: Wish.MainMenuController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Rewired;
using Sirenix.Utilities;
using Steamworks;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-100000)]
public class MainMenuController : MonoBehaviour
{
  public static MainMenuController Instance;
  public MultiplayerPlatform platform;
  [Header("Menus")]
  public GameObject homeMenu;
  public GameObject singlePlayerMenu;
  public GameObject newCharacterMenu;
  public GameObject loadCharacterMenu;
  public GameObject multiplayerMenu;
  public GameObject connectMenu;
  public GameObject modeMenu;
  public GameObject optionsMenu;
  public GameObject patchNotes;
  public GameObject lobbySettingsMenu;
  public GameObject dlcShop;
  public GameObject nativeConnectMenu;
  public GameObject steamConnectMenu;
  public GameObject logo;
  public GameObject lobbyMenu;
  public Player mainMenuPlayerController;
  public NewCharacterCreator newCharacterCreator;
  public Transform playerList;
  public SteamLobby steamMenu;
  public UnityEngine.UI.Button confirmCharacterButton;
  public UnityEngine.UI.Button backCharacterButton;
  public GameObject BackUpsButton;
  public GameObject PCHomeMenu;
  public GameObject SwitchHomeMenu;
  public GameObject PCBackButton;
  public GameObject SwitchBackButton;
  public Image BlackOut;
  public PlayerSettings settings;
  private Callback<GameLobbyJoinRequested_t> gameLobbyJoinRequested;
  private bool startingGame;

  private void Awake()
  {
    MainMenuController.Instance = this;
    GameManager.ApplicationQuitting = false;
    DOTween.KillAll();
    DOTween.Init((bool?) new bool?(), (bool?) new bool?(), (LogBehaviour?) new LogBehaviour?());
    try
    {
      SingletonBehaviour<GameSave>.Instance.SetupGameSaves(false);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    this.BlackOut.gameObject.SetActive(true);
    this.EnableMenu(this.loadCharacterMenu);
    this.StartCoroutine(this.SwapToHome());
    this.ChangePlatform();
    this.gameLobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(new Callback<GameLobbyJoinRequested_t>.DispatchDelegate(this.OnGameLobbyJoinRequested));
    Shader.SetGlobalFloat("_GlobalLightIntensity", 1f);
  }

  private IEnumerator SwapToHome()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    MainMenuController mainMenuController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      mainMenuController.HomeMenu();
      // ISSUE: reference to a compiler-generated method
      DOTweenModuleUI.DOFade(mainMenuController.BlackOut, 0.0f, 0.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InOutSine).OnComplete<TweenerCore<Color, Color, ColorOptions>>(new TweenCallback(mainMenuController.\u003CSwapToHome\u003Eb__33_0));
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.1f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void OnDestroy() => this.gameLobbyJoinRequested?.Dispose();

  private void Start()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.ResetFade();
    this.settings.Initialize();
    Rewired.Player player = ReInput.players.GetPlayer(0);
    player.controllers.maps.SetMapsEnabled(false, "Player");
    player.controllers.maps.SetMapsEnabled(true, "UI");
  }

  private void ResetDLC()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BabyDragon", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BabyTiger", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WithergateMask1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SunArmor", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GoldRecord", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpookyPetDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CutePetDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpookyMountDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CuteMountDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OceanShoreDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MushyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SeasideDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnaccoonDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TrickOrTreatDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpiritPetalDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("RockNRollDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CyberPopDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FunkyMonkeyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DreamyRamDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PopSensationDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StarlightDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ToyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnowDayDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TisTheSeasonDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SugarRushDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClawsAndPawsDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CelestialDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BloomAndDoomDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DeepSeaDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EmeraldEleganceDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FlamesAndAshesDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnowYetiDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SqueakyCleanDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TeaTempleDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CardboardDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PhoenixmancerDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AstralDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CyberknightDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MythsAndMusesDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("RadiantRoyaltyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OnceUponATimeDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GardenPartyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DiaDeDelightsDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CozyCottageDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GearworkGlamourDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AnneDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CatherineDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClaudeDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DariusDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DonovanDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("IrisDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JunDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KaiDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KarishDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KittyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LiamDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciaDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciusDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LynnDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MiyeonDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NathanielDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ShangDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("VaanDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ViviDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WesleyDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WornhardtDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("XylaDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ZariaDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ElyssiaDLC", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ThorianDLC", false);
    Debug.Log((object) "Reset DLC");
  }

  public void PlayGame()
  {
    if (this.startingGame)
      return;
    Debug.Log((object) "Play Game");
    this.EnableMenu(this.homeMenu);
    this.startingGame = true;
    try
    {
      SingletonBehaviour<GameSave>.Instance.WriteCharacterToFile();
      SingletonBehaviour<GameSave>.Instance.ClearOtherSaves();
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.mainMenuPlayerController.gameObject);
      CutsceneProgressManager.HandleCutsceneProgress();
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciaCutscene1", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Slept", true);
      try
      {
        this.CheckForDLC();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Intro"))
      {
        if (this.newCharacterCreator.skipIntroToggle.isOn)
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLucia", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToNathaniel", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLynn", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("intro", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Intro", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PlacedBridge", true);
          SingletonBehaviour<ScenePortalManager>.Instance.StartGame(new Vector2(367.3069f, 124.1562f), "2playerfarm", (UnityAction) (() =>
          {
            Player.Instance.Inventory.AddItem(10502, 1, 1, true);
            Player.Instance.Inventory.AddItemToSpecificSlot(6220, 1, 60);
            NewTrainIntroCutscene.AddStartingGold();
            Wish.Utilities.UnlockAcheivement(143);
            SingletonBehaviour<GameSave>.Instance.SaveWhenDoneLoading();
          }));
        }
        else
          SingletonBehaviour<ScenePortalManager>.Instance.StartGame(new Vector2(95.95834f, 139.9482f), "LynnMomInterior");
      }
      else if (GameSave.CurrentCharacter.map == 1 && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Apartment"))
        SingletonBehaviour<ScenePortalManager>.Instance.StartGame(new Vector2(63.5f, 56.32764f), "WithergatePlayerApartment");
      else if (GameSave.CurrentCharacter.map == 2 && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NelvariFarm"))
        SingletonBehaviour<ScenePortalManager>.Instance.StartGame(new Vector2(51.5f, 54.97755f), "NelvariPlayerHouse");
      else if (GameSave.CurrentCharacter.map == 4 && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCApartment"))
        SingletonBehaviour<ScenePortalManager>.Instance.StartGame(new Vector2(398.9583f, 536.0945f), "GCMainDistrictPlayerApartment");
      else
        SingletonBehaviour<ScenePortalManager>.Instance.StartGame(new Vector2(367.3069f, 124.1562f), "2playerfarm");
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
      this.startingGame = false;
      throw;
    }
    this.startingGame = false;
  }

  public void PlayGame(int characterIndex)
  {
    SingletonBehaviour<GameSave>.Instance.LoadCharacter(characterIndex);
    this.PlayGame();
  }

  private void CheckForDLC()
  {
    if (!SteamManager.Initialized)
      return;
    this.ResetDLC();
    Debug.Log((object) "Checking for DLC...");
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 1559320U
    }))
    {
      Debug.Log((object) "Has baby dragon");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BabyDragon", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 1667610U
    }))
    {
      Debug.Log((object) "Has baby tiger");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BabyTiger", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 1667600U
    }))
    {
      Debug.Log((object) "Has withergate mask");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WithergateMask1", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 1667620U
    }))
    {
      Debug.Log((object) "Has sun armor");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SunArmor", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 1667660U
    }))
    {
      Debug.Log((object) "Has gold record player");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GoldRecord", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2375140U
    }))
    {
      Debug.Log((object) "Has spooky pet dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpookyPetDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2375130U
    }))
    {
      Debug.Log((object) "Has cute pet dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CutePetDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2401501U
    }))
    {
      Debug.Log((object) "Has spooky mount dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpookyMountDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2401500U
    }))
    {
      Debug.Log((object) "Has cute mount dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CuteMountDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2488150U
    }))
    {
      Debug.Log((object) "Has ocean shores dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OceanShoreDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2488152U
    }))
    {
      Debug.Log((object) "Has mushy dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MushyDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2488151U
    }))
    {
      Debug.Log((object) "Has seaside dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SeasideDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2488153U
    }))
    {
      Debug.Log((object) "Has snaccoon dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnaccoonDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2660040U
    }))
    {
      Debug.Log((object) "Has trick or treat dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TrickOrTreatDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2660030U
    }))
    {
      Debug.Log((object) "Has spirit petal dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SpiritPetalDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2660020U
    }))
    {
      Debug.Log((object) "Has rock n roll dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("RockNRollDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2660010U
    }))
    {
      Debug.Log((object) "Has cyberpop dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CyberPopDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2660000U
    }))
    {
      Debug.Log((object) "Has funky monkey dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FunkyMonkeyDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2659990U
    }))
    {
      Debug.Log((object) "Has dreamy ram dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DreamyRamDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2743900U
    }))
    {
      Debug.Log((object) "Has pop sensation dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PopSensationDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2743910U
    }))
    {
      Debug.Log((object) "Has starlight dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StarlightDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2743920U
    }))
    {
      Debug.Log((object) "Has toy dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ToyDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2743930U
    }))
    {
      Debug.Log((object) "Has snow day dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnowDayDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2743940U
    }))
    {
      Debug.Log((object) "Has tis the season dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TisTheSeasonDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2743950U
    }))
    {
      Debug.Log((object) "Has sugar rush dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SugarRushDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2952670U
    }))
    {
      Debug.Log((object) "Has claws and paws dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClawsAndPawsDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2952650U
    }))
    {
      Debug.Log((object) "Has celestial dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CelestialDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2952660U
    }))
    {
      Debug.Log((object) "Has bloom and doom dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BloomAndDoomDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 2952640U
    }))
    {
      Debug.Log((object) "Has deep sea dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DeepSeaDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3139210U
    }))
    {
      Debug.Log((object) "Has emerald elegance dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EmeraldEleganceDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3139220U
    }))
    {
      Debug.Log((object) "Has flames and ashes dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FlamesAndAshesDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3139240U
    }))
    {
      Debug.Log((object) "Has snow yeti dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnowYetiDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3139230U
    }))
    {
      Debug.Log((object) "Has squeaky clean dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SqueakyCleanDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3139200U
    }))
    {
      Debug.Log((object) "Has tea temple dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TeaTempleDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3819950U
    }))
    {
      Debug.Log((object) "Has cyberknight dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CyberknightDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3819970U
    }))
    {
      Debug.Log((object) "Has astral dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AstralDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3819980U
    }))
    {
      Debug.Log((object) "Has myths and muses dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MythsAndMusesDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3819960U
    }))
    {
      Debug.Log((object) "Has radiant royalty dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("RadiantRoyaltyDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 3819940U
    }))
    {
      Debug.Log((object) "Has once upon a time dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OnceUponATimeDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 4209220U
    }))
    {
      Debug.Log((object) "Has garden party dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GardenPartyDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 4209200U
    }))
    {
      Debug.Log((object) "Has dia de delights dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DiaDeDelightsDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 4209210U
    }))
    {
      Debug.Log((object) "Has cozy cottage dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CozyCottageDLC", true);
    }
    if (SteamApps.BIsDlcInstalled(new AppId_t()
    {
      m_AppId = 4209190U
    }))
    {
      Debug.Log((object) "Has gearwork glamour dlc");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GearworkGlamourDLC", true);
    }
    this.UnlockMicroPack();
  }

  private void UnlockMicroPack()
  {
    for (int index = 0; index < DLCShopMicroManager.Instance.MicroDLCsOwned.Count; ++index)
    {
      switch (DLCShopMicroManager.Instance.MicroDLCsOwned[index])
      {
        case 1001:
          Debug.Log((object) "Has cardboard dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CardboardDLC", true);
          break;
        case 1002:
          Debug.Log((object) "Has phoenixmancer dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PhoenixmancerDLC", true);
          break;
        case 1003:
          Debug.Log((object) "Has anne dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AnneDLC", true);
          break;
        case 1004:
          Debug.Log((object) "Has catherine dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CatherineDLC", true);
          break;
        case 1005:
          Debug.Log((object) "Has claude dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClaudeDLC", true);
          break;
        case 1006:
          Debug.Log((object) "Has darius dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DariusDLC", true);
          break;
        case 1007:
          Debug.Log((object) "Has donovan dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DonovanDLC", true);
          break;
        case 1008:
          Debug.Log((object) "Has iris dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("IrisDLC", true);
          break;
        case 1009:
          Debug.Log((object) "Has jun dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JunDLC", true);
          break;
        case 1010:
          Debug.Log((object) "Has kai dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KaiDLC", true);
          break;
        case 1011:
          Debug.Log((object) "Has karish dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KarishDLC", true);
          break;
        case 1012:
          Debug.Log((object) "Has kitty dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KittyDLC", true);
          break;
        case 1013:
          Debug.Log((object) "Has liam dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LiamDLC", true);
          break;
        case 1014:
          Debug.Log((object) "Has lucia dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciaDLC", true);
          break;
        case 1015:
          Debug.Log((object) "Has lucius dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciusDLC", true);
          break;
        case 1016:
          Debug.Log((object) "Has lynn dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LynnDLC", true);
          break;
        case 1017:
          Debug.Log((object) "Has miyeon dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MiyeonDLC", true);
          break;
        case 1018:
          Debug.Log((object) "Has nathaniel dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NathanielDLC", true);
          break;
        case 1019:
          Debug.Log((object) "Has shang dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ShangDLC", true);
          break;
        case 1020:
          Debug.Log((object) "Has vaan dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("VaanDLC", true);
          break;
        case 1021:
          Debug.Log((object) "Has vivi dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ViviDLC", true);
          break;
        case 1022:
          Debug.Log((object) "Has Wesley dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WesleyDLC", true);
          break;
        case 1023 /*0x03FF*/:
          Debug.Log((object) "Has Wornhardt dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WornhardtDLC", true);
          break;
        case 1024 /*0x0400*/:
          Debug.Log((object) "Has Xyla dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("XylaDLC", true);
          break;
        case 1025:
          Debug.Log((object) "Has Zaria dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ZariaDLC", true);
          break;
        case 1026:
          Debug.Log((object) "Has Elyssia dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ElyssiaDLC", true);
          break;
        case 1027:
          Debug.Log((object) "Has Thorian dlc");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ThorianDLC", true);
          break;
        default:
          Debug.LogError((object) ("Unknown DLC ID: " + DLCShopMicroManager.Instance.MicroDLCsOwned[index].ToString()));
          break;
      }
    }
  }

  public void LobbySettings()
  {
    this.EnableMenu(this.lobbySettingsMenu);
    this.lobbySettingsMenu.transform.DOScale(1f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From(0.6f);
    Transform[] componentsInChildren = this.lobbySettingsMenu.GetComponentsInChildren<Transform>();
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      Transform child = componentsInChildren[index];
      if (!((UnityEngine.Object) child == (UnityEngine.Object) this.lobbySettingsMenu.transform))
      {
        child.localScale = new Vector3(0.0f, 0.0f, 0.0f);
        DOVirtual.DelayedCall((float) (0.11999999731779099 + (double) index * 0.00800000037997961), (TweenCallback) (() => child.DOScale(1f, 0.35f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From(0.25f)));
      }
    }
  }

  public void Host()
  {
    GameManager.Host = true;
    this.LoadSinglePlayerMenu();
  }

  public void EnableLobbySettingsMenu(bool enabled)
  {
  }

  public void Connect()
  {
    GameManager.Host = false;
    SteamFriends.ActivateGameOverlay("friends");
  }

  public void DLCShop() => this.StartCoroutine(this.OpenDLCShop());

  private IEnumerator OpenDLCShop()
  {
    DLCShopManager.Instance.GetAllDLCPackInfo();
    yield return (object) new WaitForSeconds(0.5f);
    this.EnableMenu(this.dlcShop);
  }

  public void HomeMenu()
  {
    SteamLobby.LeaveLobby();
    SteamLobby.selectedLobby = CSteamID.Nil;
    this.EnableMenu(this.homeMenu);
  }

  public void NewCharacterMenu()
  {
    this.EnableMenu(this.newCharacterMenu);
    this.PopupPanel(this.newCharacterMenu, "CharacterCreationPanel", 0.15f);
  }

  public void LoadCharacterMenu()
  {
    this.EnableMenu(this.loadCharacterMenu);
    this.PopupPanel(this.loadCharacterMenu);
  }

  public void LoadMultiplayerMenu() => this.EnableMenu(this.multiplayerMenu);

  public void LoadConnectMenu()
  {
    if (SteamLobby.selectedLobby == CSteamID.Nil)
      SteamFriends.ActivateGameOverlay("friends");
    else
      this.steamMenu.ConnectToLobby(SteamLobby.selectedLobby);
  }

  public void LoadLobbyMenu() => this.EnableMenu(this.lobbyMenu);

  public void LoadSinglePlayerMenu()
  {
    this.SetupButtons();
    this.EnableMenu(this.singlePlayerMenu);
  }

  public void LoadModeMenu() => this.EnableMenu(this.modeMenu);

  public void LoadOptions()
  {
    this.EnableMenu(this.optionsMenu);
    this.PopupPanel(this.optionsMenu, "Settings/Scroll View/Viewport/Content/Panel");
  }

  private void PopupPanel(GameObject panel, string childPanelName = "", float delay = 0.0f)
  {
    Debug.Log((object) ("PopupPanel " + panel.name));
    panel.transform.DOScale(1f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From(0.45f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(delay);
    Transform transform = childPanelName.IsNullOrWhitespace() ? panel.transform : panel.transform.Find(childPanelName);
    for (int index = 0; index < transform.childCount; ++index)
    {
      Transform child = transform.GetChild(index);
      if (!((UnityEngine.Object) child == (UnityEngine.Object) transform))
      {
        child.localScale = new Vector3(0.0f, 0.0f, 0.0f);
        DOVirtual.DelayedCall((float) (0.15000000596046448 + (double) index * 0.008999999612569809) + delay, (TweenCallback) (() => child.DOScale(1f, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From(0.35f)));
      }
    }
  }

  public void LoadPatchNotes()
  {
    if (this.patchNotes.activeInHierarchy)
      return;
    DOVirtual.DelayedCall(0.1f, (TweenCallback) (() =>
    {
      this.EnableMenu(this.patchNotes);
      this.patchNotes.transform.DOScale(1f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From(0.4f);
    }));
  }

  public void EnableMenu(GameObject menu)
  {
    this.homeMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.homeMenu);
    this.newCharacterMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.newCharacterMenu);
    this.loadCharacterMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.loadCharacterMenu);
    this.connectMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.connectMenu);
    this.lobbyMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.lobbyMenu);
    this.singlePlayerMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.singlePlayerMenu);
    this.modeMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.modeMenu);
    this.multiplayerMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.multiplayerMenu);
    this.optionsMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.optionsMenu);
    this.patchNotes.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.patchNotes);
    this.lobbySettingsMenu.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.lobbySettingsMenu);
    this.dlcShop.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.dlcShop);
    this.SetBackgroundBlur(menu, this.homeMenu.transform);
    this.logo.SetActive((UnityEngine.Object) menu == (UnityEngine.Object) this.homeMenu || (UnityEngine.Object) menu == (UnityEngine.Object) this.singlePlayerMenu || (UnityEngine.Object) menu == (UnityEngine.Object) this.modeMenu || (UnityEngine.Object) menu == (UnityEngine.Object) this.multiplayerMenu);
  }

  private void SetBackgroundBlur(GameObject menu, Transform brother)
  {
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur((UnityEngine.Object) menu == (UnityEngine.Object) this.lobbySettingsMenu || (UnityEngine.Object) menu == (UnityEngine.Object) this.optionsMenu || (UnityEngine.Object) menu == (UnityEngine.Object) this.patchNotes || (UnityEngine.Object) menu == (UnityEngine.Object) this.loadCharacterMenu || (UnityEngine.Object) menu == (UnityEngine.Object) this.newCharacterMenu, brother);
  }

  public void Exit() => Application.Quit();

  private void ChangePlatform()
  {
    switch (this.platform)
    {
      case MultiplayerPlatform.Native:
        this.nativeConnectMenu.SetActive(true);
        this.steamConnectMenu.SetActive(false);
        break;
      case MultiplayerPlatform.Steam:
        this.nativeConnectMenu.SetActive(false);
        this.steamConnectMenu.SetActive(true);
        break;
    }
  }

  public void SetSinglePlayer()
  {
    GameManager.Multiplayer = false;
    GameManager.Host = true;
    this.SetupButtons();
  }

  public void SetMultiplayer()
  {
    GameManager.Multiplayer = true;
    GameManager.Host = false;
    this.SetupButtons();
  }

  public void SetupButtons()
  {
    this.confirmCharacterButton.onClick.RemoveAllListeners();
    if (GameManager.Multiplayer)
    {
      if (GameManager.Host)
        this.confirmCharacterButton.onClick.AddListener((UnityAction) (() =>
        {
          this.newCharacterCreator.AddNewCharacter();
          this.steamMenu.HostLobby();
        }));
      else
        this.confirmCharacterButton.onClick.AddListener((UnityAction) (() =>
        {
          this.newCharacterCreator.AddNewCharacter();
          SingletonBehaviour<GameSave>.Instance.LoadCharacter(SingletonBehaviour<GameSave>.Instance.Saves.Count - 1);
          this.LoadConnectMenu();
        }));
    }
    else
      this.confirmCharacterButton.onClick.AddListener((UnityAction) (() =>
      {
        this.newCharacterCreator.AddNewCharacter();
        this.PlayGame(SingletonBehaviour<GameSave>.Instance.Saves.Count - 1);
      }));
  }

  public void SelectCharacter()
  {
    if (GameManager.Host)
    {
      if (this.platform != MultiplayerPlatform.Steam)
        return;
      this.steamMenu.HostLobby();
    }
    else
      this.LoadConnectMenu();
  }

  private void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t callback)
  {
    this.SetMultiplayer();
    this.steamMenu.SetSelectedLobby(callback.m_steamIDLobby);
    if (this.connectMenu.activeInHierarchy)
    {
      Debug.Log((object) "Connecting to server from invite.");
      this.steamMenu.ConnectToLobby(callback.m_steamIDLobby);
    }
    else
    {
      Debug.Log((object) "Connecting to Server from invite. Selecting character first.");
      this.LoadSinglePlayerMenu();
    }
  }
}
