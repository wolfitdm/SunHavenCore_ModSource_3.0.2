// Decompiled with JetBrains decompiler
// Type: Wish.PlayerFarmQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using Sirenix.Utilities;
using SunHaven.DataSystems;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PlayerFarmQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  public static float startTime = -999f;
  [Header("GNQ Cutscenes")]
  [SerializeField]
  private QuestAsset luciaQuest;
  [SerializeField]
  private QuestAsset epilogueLuciaQuest;
  [SerializeField]
  private DialogueDataType newAnneOneLiner;
  [SerializeField]
  private WelcomeToSunHaven2BCutscene welcomeToSunHaven2BCutscene;
  [SerializeField]
  private WelcomeToSunHaven3Cutscene welcomeToSunHaven3Cutscene;
  [SerializeField]
  private PeaceWithWithergate4Cutscene peaceWithWithergate4Cutscene;
  [SerializeField]
  private AHerosHarvest1ACutscene aHerosHarvest1ACutscene;
  [SerializeField]
  private WhirlpoolIntroCutscene whirlpoolIntroCutscene;
  [Header("Profession Cutscenes")]
  [SerializeField]
  private FishingNetCutscene fishingCutscene;
  [SerializeField]
  private FishingLevel50Cutscene fishingLevel50Cutscene;
  [SerializeField]
  private MiningLevel50Cutscene miningLevel50Cutscene;
  [SerializeField]
  private CombatLevel50Cutscene combatLevel50Cutscene;
  [SerializeField]
  private FarmingLevel50Cutscene farmingLevel50Cutscene;
  [SerializeField]
  private ExplorationLevel50Cutscene explorationLevel50Cutscene;
  [Header("Event Cutscenes")]
  [SerializeField]
  private BernardWinterFestIntroCutscene bernardWinterFestIntroCutscene;
  [SerializeField]
  private BernardSecretSantaIntroCutscene bernardSecretSantaIntroCutscene;
  [SerializeField]
  private PlayerBirthdaySummonsCutscene playerBirthdaySummonsCutscene;
  [SerializeField]
  private SnowFestivalInviteCutscene snowFestivalInviteCutscene;
  [SerializeField]
  private MushroomFestivalInviteCutscene mushroomFestivalInviteCutscene;
  [SerializeField]
  private PetFestInviteCutscene petFestInviteCutscene;
  [SerializeField]
  private GardenFestivalInviteCutscene gardenFestivalInviteCutscene;
  [Header("NPCs")]
  private NPCAI lucia;
  private NPCAI epilogueLucia;
  private NPCAI anne;
  private NPCAI peter;
  private NPCAI bernard;
  private NPCAI santaBernard;
  private NPCAI tonya;
  private NPCAI karish;
  [Header("References")]
  [SerializeField]
  private GameObject otis;
  [SerializeField]
  private GameObject epilogueMailSack;
  [SerializeField]
  private GameObject waterVortex;
  private Tween whirlpoolTween;

  public void Initialize() => this.StartCoroutine(this.DelayInitialize());

  private IEnumerator DelayInitialize()
  {
    PlayerFarmQuestManager farmQuestManager = this;
    while (SingletonBehaviour<ScenePortalManager>.Instance.StillLoading)
      yield return (object) null;
    if ((bool) (UnityEngine.Object) Player.Instance)
    {
      farmQuestManager.SetInitialNPCs();
      PlayerFarmQuestManager.SendInitialTips();
      farmQuestManager.GiveHouse();
      PlayerFarmQuestManager.SyncMarriageProgressForMultiplayer();
      farmQuestManager.InitializeCutscenes();
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      Player.OnPlayerInitializedAsOwner += new UnityAction(farmQuestManager.\u003CDelayInitialize\u003Eb__34_0);
    }
  }

  private void SetInitialNPCs()
  {
    this.SpawnLucia(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    this.SpawnEpilogueLucia(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    this.SpawnPeter(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    this.SpawnBernard(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    this.SpawnSantaBernard(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    this.SpawnTonya(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    this.SpawnAnne();
    this.SpawnPorchVisitor();
    this.otis.SetActive(Player.Instance.QuestList.HasQuest("TheKingsFavor9Quest"));
  }

  public void InitializeCutscenes()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AHerosHarvest2Cutscene") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AHerosHarvest3Cutscene"))
    {
      this.epilogueMailSack.SetActive(true);
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.AnnouceSackOfLetters
        }
      });
    }
    if (DayCycle.Day >= 8 && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DealingWithADragon2Cutscene") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ShangNotifyArrivalCutscene") || DayCycle.Day >= 8 && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNelvari") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWithergate") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ShangNotifyArrivalCutscene"))
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.AnnouceShangArrival
        }
      });
      Player.Instance.QuestList.StartQuest("ShangsArrivalQuest");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ShangNotifyArrivalCutscene", true);
    }
    if (DayCycle.Day < 13 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedBrinestone"))
      return;
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneWhirlpoolLocked"))
      this.waterVortex.SetActive(true);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsSaved", false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WhirlpoolIntroCutscene"))
    {
      if ((bool) (UnityEngine.Object) Player.Instance)
        this.WhirlpoolCutscene();
      else
        Player.OnPlayerInitializedAsOwner += new UnityAction(this.WhirlpoolCutscene);
    }
    else
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WhirlpoolEnterCutscene"))
        return;
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", new Vector3(366.4167f, 61.57722f, 0.0f), "2playerfarm");
      this.karish.FacingDirection = Direction.South;
    }
  }

  private void WhirlpoolCutscene()
  {
    Cutscene.DelayedStart = true;
    this.whirlpoolTween = DOVirtual.DelayedCall(3f, (TweenCallback) (() =>
    {
      Cutscene.DelayedStart = false;
      this.whirlpoolIntroCutscene.Begin();
    }));
  }

  public static void UpdateHouseProgress()
  {
    foreach (RomanceableNPC romanceableNpc in (RomanceableNPC[]) Enum.GetValues(typeof (RomanceableNPC)))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(romanceableNpc.ToString() + "MarriedWalkPath", false);
    int a = 0;
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
    {
      if (keyValuePair.Value is PlayerHouse playerHouse)
        a = Mathf.Max(a, playerHouse.Tier);
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Tier2House", a > 1);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Tier3House", a > 2);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Married"))
      return;
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
    {
      if (keyValuePair.Value is PlayerHouse playerHouse && !playerHouse.MarriedNPC.IsNullOrWhitespace() && SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Tier3House"))
      {
        playerHouse.SetSpouse();
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(playerHouse.MarriedNPC + "MarriedWalkPath", true);
        NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(playerHouse.MarriedNPC);
        realNpc.GeneratePath();
        SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
      }
    }
  }

  public static void SyncMarriageProgressForMultiplayer()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressStringWorld("MarriedWith" + LobbySettings.MyID.ToString(), SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith"));
  }

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnEpilogueLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnEpilogueLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnPeter);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnPeter);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernard);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernard);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnSantaBernard);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnSantaBernard);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnTonya);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnTonya);
    int num = GameManager.Multiplayer ? 1 : 0;
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnEpilogueLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnEpilogueLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnPeter);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnPeter);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernard);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernard);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnSantaBernard);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnSantaBernard);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnTonya);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnTonya);
    int num = GameManager.Multiplayer ? 1 : 0;
    if ((bool) (UnityEngine.Object) this.lucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    if ((bool) (UnityEngine.Object) this.anne)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.anne);
    if ((bool) (UnityEngine.Object) this.epilogueLucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.epilogueLucia);
    if ((bool) (UnityEngine.Object) this.peter)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.peter);
    if ((bool) (UnityEngine.Object) this.bernard)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernard);
    if ((bool) (UnityEngine.Object) this.santaBernard)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.santaBernard);
    if ((bool) (UnityEngine.Object) this.tonya)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.tonya);
    if ((bool) (UnityEngine.Object) this.karish)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.karish);
    Tween whirlpoolTween = this.whirlpoolTween;
    if (whirlpoolTween == null)
      return;
    whirlpoolTween.Kill();
  }

  private static void SendInitialTips()
  {
    if (DayCycle.Day <= 1 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Movement"))
    {
      string text;
      if (!MouseVisualManager.UsingController)
        text = $"{ScriptLocalization.Tooltips_Move_Text01} <style=\"KeyPress\">WASD</style> {ScriptLocalization.Tooltips_Move_Text02}";
      else
        text = $"{ScriptLocalization.Tooltips_Move_Text03} <style=\"KeyPress\">{ScriptLocalization.Tooltips_Move_Text04}</style> {ScriptLocalization.Tooltips_Move_Text05}";
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Movement_Title, text, new List<(Transform, Vector3, Direction)>(), 8, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Movement", true)));
    }
    if (DayCycle.Day <= 1 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Jumping"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Jumping_Title, $"{ScriptLocalization.Tooltips_Jumping_Text01} <style=\"KeyPress\">{JoystickGlyphs.GetControllerGlyph("Jump")}</style> {ScriptLocalization.Tooltips_Jumping_Text02}", new List<(Transform, Vector3, Direction)>(), 9, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Jumping", true)));
    if (DayCycle.Day > 1 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Scythe") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("LeftHouseFirstTime"))
      return;
    string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Swing");
    string text1;
    if (!MouseVisualManager.UsingController)
      text1 = $"{ScriptLocalization.Tooltips_WeedItOut_Text01} <style=\"KeyPress\">{ScriptLocalization.Tooltips_WeedItOut_Text03}</style> {ScriptLocalization.Tooltips_WeedItOut_Text02}";
    else
      text1 = $"{ScriptLocalization.Tooltips_WeedItOut_Text01} <style=\"KeyPress\">{controllerGlyph}</style>{ScriptLocalization.Tooltips_WeedItOut_Text02}";
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_WeedItOut_Title, text1, new List<(Transform, Vector3, Direction)>(), 37, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Scythe", true)));
  }

  private void SpawnInitialFoliage()
  {
  }

  private void Start()
  {
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.Setup();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.Setup);
  }

  private void GiveHouse()
  {
  }

  private void Setup()
  {
    Hoe.onHoe += new UnityAction(this.OnHoe);
    WateringCan.onWater += new UnityAction<int>(this.OnWater);
    WateringCan.onWateringCanEmpty += new UnityAction(this.OnWateringCanEmpty);
    WateringCan.onFillUpWateringCan += new UnityAction(this.OnFillUpWateringCan);
    Seeds.onPlant += new UnityAction<int>(this.OnPlant);
    this.SendStartingNotifications();
  }

  private void OnPlant(int seed)
  {
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(14);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PlantSeeds", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UsedWateringCan"))
      return;
    if (MouseVisualManager.UsingController)
      SingletonBehaviour<HelpNotification>.Instance.SendNotification(Regex.Replace(ScriptLocalization.Tooltips_WaterTheCrops2, "1111", JoystickGlyphs.GetControllerGlyph("Use")), 12);
    else
      SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.Tooltips_WaterTheCrops, 12);
  }

  private void OnDestroy()
  {
    Hoe.onHoe -= new UnityAction(this.OnHoe);
    WateringCan.onWater -= new UnityAction<int>(this.OnWater);
    WateringCan.onWateringCanEmpty -= new UnityAction(this.OnWateringCanEmpty);
    WateringCan.onFillUpWateringCan -= new UnityAction(this.OnFillUpWateringCan);
    Seeds.onPlant -= new UnityAction<int>(this.OnPlant);
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    if (Player.Instance.Inventory.HasEnough(10502, 1))
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SelectedHouse"))
      {
        if (Player.Instance.Item == 10502)
        {
          SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(3);
        }
        else
        {
          ItemIcon[] componentsInChildren = Player.Instance.Inventory.GetComponentsInChildren<ItemIcon>();
          Transform transform = (Transform) null;
          foreach (ItemIcon itemIcon in componentsInChildren)
          {
            if (itemIcon.item.ID() == 10502)
            {
              transform = itemIcon.transform;
              break;
            }
          }
          string keybind1 = PlayerInput.GetKeybind("ChangeToolLeft");
          string keybind2 = PlayerInput.GetKeybind("ChangeToolRight");
          string keybind3 = PlayerInput.GetKeybind("Swing");
          string str;
          if (!MouseVisualManager.UsingController)
            str = $"{ScriptLocalization.Tooltips_House_Text04}\n\n{ScriptLocalization.Tooltips_House_Text01}";
          else
            str = $"{ScriptLocalization.Tooltips_House_Text05} <style=\"KeyPress\">{keybind1}</style> {ScriptLocalization.Tooltips_House_Text06} <style=\"KeyPress\">{keybind2}</style>.\n\n{ScriptLocalization.Tooltips_House_Text02} \n<style=\"KeyPress\">'{keybind3}'</style> {ScriptLocalization.Tooltips_House_Text03}";
          string text = str;
          if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
            SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.House_Name, text, (List<(Transform, Vector3, Direction)>) null, 3, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SelectedHouse", true)));
          else
            SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.House_Name, text, new List<(Transform, Vector3, Direction)>()
            {
              (transform, new Vector3(0.0f, 75f, 0.0f), Direction.South)
            }, 3, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SelectedHouse", true)));
        }
      }
    }
    else
      SingletonBehaviour<HelpNotification>.Instance.DisableNotification(2);
    if (Player.Instance.QuestList.HasQuest("Intro1Quest") && !(bool) (UnityEngine.Object) this.anne)
    {
      this.anne = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne", new Vector3(361.75f, 123.9205f, 0.0f), "2playerfarm");
      this.anne.CanTurnInQuests = true;
      this.anne.FacingDirection = Direction.West;
      this.anne._currentCycle = this.newAnneOneLiner;
      this.anne.GetDialogueTree();
      this.anne.localizedDialogueTree.onQuestComplete = (UnityAction) (() =>
      {
        Player.Instance.QuestList.StartQuest("Intro2Quest");
        NPCAI anne = this.anne;
        List<PathDescription> path = new List<PathDescription>();
        path.Add(new PathDescription()
        {
          location = (Vector2) new Vector3(361.75f, 123.9205f, 0.0f)
        });
        path.Add(new PathDescription()
        {
          location = (Vector2) new Vector3(381.75f, 123.9205f, 0.0f)
        });
        UnityAction onComplete = (UnityAction) (() =>
        {
          this.anne.canInteract = true;
          SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.anne);
        });
        anne.SetFullPath(path, onComplete, 0.0f, true);
      });
    }
    if (!Player.Instance.QuestList.HasQuest("HarvestingWheat1Quest") || (double) Player.Instance.QuestList.GetQuest("HarvestingWheat1Quest").GetProgress("harvest") < 40.0)
      return;
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_HeftyHarvest_Complete
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GotIt),
            action = (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("HarvestingWheat1Quest"))
          }
        }
      }
    });
  }

  public void SendStartingNotifications()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AnneCutscene1"))
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UsedHoe"))
      {
        if (MouseVisualManager.UsingController)
          SingletonBehaviour<HelpNotification>.Instance.SendNotification(Regex.Replace(ScriptLocalization.ToolTip_TillTheGround2, "1111", JoystickGlyphs.GetControllerGlyph("Use")), 11);
        else
          SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.ToolTip_TillTheGround, 11);
      }
      if (Player.Instance.QuestList.HasQuestOrCompletedQuest("Intro1Quest"))
        return;
      Player.Instance.QuestList.StartQuest("Intro1Quest");
      PlayerFarmQuestManager.startTime = Time.time;
      SingletonBehaviour<QuestTracker>.Instance.SetVisible(true);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Quests"))
        return;
      string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Quests");
      string text;
      if (!controllerGlyph.Equals(""))
        text = $"{ScriptLocalization.Tooltips_Quests_Text04} <style=\"KeyPress\">'{controllerGlyph}'</style> {ScriptLocalization.Tooltips_Quests_Text05}";
      else
        text = $"{ScriptLocalization.Tooltips_Quests_Text01} <style=\"Help\">{ScriptLocalization.Tooltips_Quests_Text02}</style> {ScriptLocalization.Tooltips_Quests_Text03}";
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Quests, text, new List<(Transform, Vector3, Direction)>(), 21, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Quests", true)));
    }
    else
    {
      SingletonBehaviour<HelpNotification>.Instance.DisableNotification(12);
      SingletonBehaviour<HelpNotification>.Instance.DisableNotification(11);
    }
  }

  private void OnHoe()
  {
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(11);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedHoe", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PlantSeeds"))
      return;
    SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.Notifications_PlantSeeds, 14);
  }

  private void OnWater(int cropID)
  {
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(12);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedWateringCan", true);
  }

  private void OnWateringCanEmpty()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FilledUpWateringCan"))
      return;
    if (MouseVisualManager.UsingController)
      SingletonBehaviour<HelpNotification>.Instance.SendNotification(Regex.Replace(ScriptLocalization.Notifications_WateringCanEmpty2, "1111", JoystickGlyphs.GetControllerGlyph("Swing")), 13);
    else
      SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.Notifications_WateringCanEmpty, 13);
  }

  private void OnFillUpWateringCan()
  {
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(13);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FilledUpWateringCan", true);
  }

  private void SpawnLucia(int hour, int minute)
  {
    if (Player.Instance.QuestList.HasQuest(this.luciaQuest.name) || Player.Instance.QuestList.QuestComplete(this.luciaQuest.name) || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DealingWithADragon8QuestComplete") || DayCycle.Day <= 1 || (bool) (UnityEngine.Object) this.lucia || hour < 6 || hour > 18)
      return;
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(367f, 126.3953f, 0.0f), "2playerfarm");
    NPCAI lucia1 = this.lucia;
    List<QuestAsset> quests = new List<QuestAsset>();
    quests.Add(this.luciaQuest);
    UnityAction onQuestStart = (UnityAction) (() =>
    {
      Debug.Log((object) "Update Rise and Shine Quest");
      Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection0Quest");
      this.lucia.canInteract = false;
      NPCAI lucia2 = this.lucia;
      List<PathDescription> path = new List<PathDescription>();
      path.Add(new PathDescription()
      {
        location = (Vector2) new Vector3(367f, 126.3953f, 0.0f)
      });
      path.Add(new PathDescription()
      {
        location = (Vector2) new Vector3(369f, 126.3953f, 0.0f)
      });
      path.Add(new PathDescription()
      {
        location = (Vector2) new Vector3(369f, 124.3953f, 0.0f)
      });
      path.Add(new PathDescription()
      {
        location = (Vector2) new Vector3(383f, 124.3953f, 0.0f)
      });
      UnityAction onComplete = (UnityAction) (() =>
      {
        this.lucia.canInteract = true;
        SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      });
      lucia2.SetFullPath(path, onComplete, 0.0f, true);
    });
    lucia1.SetQuestList(quests, onQuestStart);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Visitor"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Visitor_Title, ScriptLocalization.Tooltips_Visitor_Text, new List<(Transform, Vector3, Direction)>(), 30, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Visitor", true)));
  }

  private void DespawnLucia(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.lucia || hour >= 6 && hour <= 18)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
  }

  private void SpawnEpilogueLucia(int hour, int minute)
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EpilogueSpawnLucia") || (bool) (UnityEngine.Object) this.epilogueLucia || hour < 6 || hour > 18)
      return;
    Player.Instance.transform.position = new Vector3(367f, 123.3953f, 0.0f);
    this.epilogueLucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(367f, 126.3953f, 0.0f), "2playerfarm");
    this.epilogueLucia.QuestReadyToTurnIn("PeaceWithWithergate4Quest");
    this.epilogueLucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.QuestManager_PeaceWithWithergate_D3
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.QuestManager_PeaceWithWithergate_O2),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("PeaceWithWithergate4Quest");
              this.epilogueLucia.EndInteract(0);
              this.peaceWithWithergate4Cutscene.lucia = this.epilogueLucia;
              this.peaceWithWithergate4Cutscene.Begin();
            })
          }
        }
      }
    });
  }

  private void DespawnEpilogueLucia(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.epilogueLucia || hour >= 6 && hour <= 18)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.epilogueLucia);
  }

  private void SpawnPeter(int hour, int minute)
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FishingNetCutscene") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyFishing5Cutscene") || (bool) (UnityEngine.Object) this.peter || hour < 6 || hour > 18)
      return;
    this.peter = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Peter", new Vector3(368.5f, 126.3953f, 0.0f), "2playerfarm");
    this.peter.onInteract += (UnityAction) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.fishingCutscene)
        return;
      this.fishingCutscene.peter = this.peter;
      this.fishingCutscene.Begin();
    });
  }

  private void DespawnPeter(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.peter || hour >= 6 && hour <= 18)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.peter);
  }

  private void SpawnAnne()
  {
    if (!Player.Instance.QuestList.HasQuest("WelcomeToSunHaven3Quest") && !Player.Instance.QuestList.HasQuest("WelcomeToSunHaven2Quest") && (!Player.Instance.QuestList.QuestComplete("WelcomeToSunHaven3Quest") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WelcomeToSunHaven3Cutscene")) || (bool) (UnityEngine.Object) this.anne)
      return;
    this.anne = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne", new Vector3(361.75f, 123.9205f, 0.0f), "2playerfarm");
    this.anne.CanTurnInQuests = true;
    this.anne.FacingDirection = Direction.West;
    this.anne._currentCycle = this.newAnneOneLiner;
    this.anne.GetDialogueTree();
    this.welcomeToSunHaven2BCutscene.anneAi = this.anne;
    this.welcomeToSunHaven3Cutscene.anneAi = this.anne;
  }

  private void SpawnBernard(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BernardWinterFestIntroCutscene") || DayCycle.MonthDay < 3 || DayCycle.MonthDay > 21 || (bool) (UnityEngine.Object) this.bernard || hour < 6 || hour > 18)
      return;
    this.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(368.5f, 126.3953f, 0.0f), "2playerfarm");
    this.bernard.onInteract += (UnityAction) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.bernardWinterFestIntroCutscene)
        return;
      this.bernardWinterFestIntroCutscene.bernard = this.bernard;
      this.bernardWinterFestIntroCutscene.Begin();
    });
  }

  private void DespawnBernard(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernard || hour >= 6 && hour <= 18 && DayCycle.MonthDay <= 21 && DayCycle.MonthDay >= 3)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
  }

  private void SpawnSantaBernard(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BernardSecretSantaIntroCutscene") || DayCycle.MonthDay < 22 || DayCycle.MonthDay > 27 || (bool) (UnityEngine.Object) this.santaBernard || hour < 6 || hour > 18)
      return;
    this.santaBernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(368.5f, 126.3953f, 0.0f), "2playerfarm");
    this.santaBernard.onInteract += (UnityAction) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.bernardSecretSantaIntroCutscene)
        return;
      this.bernardSecretSantaIntroCutscene.bernard = this.santaBernard;
      this.bernardSecretSantaIntroCutscene.Begin();
    });
  }

  private void DespawnSantaBernard(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.santaBernard || hour >= 6 && hour <= 18 && DayCycle.MonthDay <= 27 && DayCycle.MonthDay >= 22)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.santaBernard);
  }

  private void SpawnTonya(int hour, int minute)
  {
    if ((bool) (UnityEngine.Object) this.tonya || hour < 6 || hour > 18 || !Player.Instance.QuestList.HasQuest("AHerosHarvest1AQuest"))
      return;
    this.tonya = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Tonya", new Vector3(368.5f, 126.3953f, 0.0f), "2playerfarm");
    this.tonya.onInteract += (UnityAction) (() =>
    {
      if (!(bool) (UnityEngine.Object) this.aHerosHarvest1ACutscene)
        return;
      this.aHerosHarvest1ACutscene.tonya = this.tonya;
      this.aHerosHarvest1ACutscene.Begin();
    });
  }

  private void DespawnTonya(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.tonya || hour >= 6 && hour <= 18)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.tonya);
  }

  public void SpawnPorchVisitor()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FishingLevel50Cutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyFishing50Cutscene"))
      this.fishingLevel50Cutscene.Begin();
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiningLevel50Cutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyMining50Cutscene"))
      this.miningLevel50Cutscene.Begin();
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FarmingLevel50Cutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyFarming50Cutscene"))
      this.farmingLevel50Cutscene.Begin();
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ExplorationLevel50Cutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyExploration50Cutscene"))
      this.explorationLevel50Cutscene.Begin();
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatLevel50Cutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyCombat50Cutscene"))
      this.combatLevel50Cutscene.Begin();
    else if (this.CheckPlayerBirthday() && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PlayerBirthdaySummonsCutscene"))
    {
      this.playerBirthdaySummonsCutscene.Begin();
    }
    else
    {
      if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Spring && DayCycle.MonthDay == 11 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GardenFestivalInviteCutscene"))
        this.gardenFestivalInviteCutscene.Begin();
      if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Summer && DayCycle.MonthDay == 4 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PetFestivalInviteCutscene"))
        this.petFestInviteCutscene.Begin();
      if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Fall && DayCycle.MonthDay == 11 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MushroomFestivalInviteCutscene"))
        this.mushroomFestivalInviteCutscene.Begin();
      if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || DayCycle.MonthDay != 14 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnowFestivalInviteCutscene"))
        return;
      this.snowFestivalInviteCutscene.Begin();
    }
  }

  private bool CheckPlayerBirthday()
  {
    Debug.Log((object) $"{SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason}m/d{SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay.ToString()}");
    Debug.Log((object) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("BirthdaySeason", SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PlayerBirthdayChangeOnce"))
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("BirthdayDay", SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay - 1);
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("BirthdayDay", SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay);
    Season season = Season.Spring;
    switch (SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("BirthdaySeason"))
    {
      case "Fall":
        season = Season.Fall;
        break;
      case "Spring":
        season = Season.Spring;
        break;
      case "Summer":
        season = Season.Summer;
        break;
      case "Winter":
        season = Season.Winter;
        break;
      case "fall":
        season = Season.Fall;
        break;
      case "spring":
        season = Season.Spring;
        break;
      case "summer":
        season = Season.Summer;
        break;
      case "winter":
        season = Season.Winter;
        break;
    }
    Debug.Log((object) $"Birthday: {season.ToString()} {SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BirthdayDay").ToString()}");
    return DayCycle.MonthDay == SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BirthdayDay") && SingletonBehaviour<DayCycle>.Instance.Season == season;
  }

  public int Order => 3000;
}
