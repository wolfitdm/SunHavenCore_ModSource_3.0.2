// Decompiled with JetBrains decompiler
// Type: Wish.SunHavenTownQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SunHavenTownQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private QuestAsset journeyToDragonsMeet1;
  [SerializeField]
  private QuestAsset journeyToDragonsMeet2;
  [SerializeField]
  private List<QuestAsset> marriageQuests;
  [SerializeField]
  private List<QuestAsset> secretSantaQuests;
  [SerializeField]
  private Cutscene journeyToDragonsMeetCutscene1;
  [SerializeField]
  private GameObject nathanielTalkingGuard;
  public GameObject soupPot;
  public GameObject roofTop;
  private bool isGettingMarried;
  [Header("NPCs")]
  private NPCAI lucia;
  private NPCAI luciaLanternFest;
  private NPCAI raimi;
  private NPCAI nathaniel;
  private NPCAI bernardWedding;
  private NPCAI bernardWinterFest;
  private NPCAI bernardMusicFest;
  private NPCAI bernardSummerBBQ;
  private NPCAI bernardHalloween;
  private NPCAI bernardFurnitureFest;
  private NPCAI bernardSnowFest;
  private NPCAI bernardPetFest;
  private NPCAI catherineGardenFest;
  private NPCAI cordiMushroomFest;

  public void Initialize()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Map"))
    {
      string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Map");
      string text;
      if (!controllerGlyph.Equals(""))
        text = $"{ScriptLocalization.Tooltips_Inventory_03} <Style=\"KeyPress\">'{controllerGlyph}'</style> {ScriptLocalization.Tooltips_Map_Text03}";
      else
        text = ScriptLocalization.Tooltips_Map_Text01;
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Map, text, new List<(Transform, Vector3, Direction)>(), 19, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Map", true)));
    }
    this.SpawnLucia(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnLuciaLanternFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardWedding(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardWinterFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardMusicFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardSummerBBQ(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardHalloween(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardFurnitureFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardSnowFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnBernardPetFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnCatherineGardenFest(time.Hour, 0);
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    this.SpawnCordiMushroomFest(time.Hour, 0);
    this.SpawnSoupPot();
    if (!Player.Instance.QuestList.HasQuest("RaimiIntroQuest"))
      Player.Instance.QuestList.QuestComplete("RaimiIntroQuest");
    if (!Player.Instance.QuestList.HasQuestOrCompletedQuest("PrepareTheEventSquareQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("UnlockTravelingMerchants"))
    {
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      this.SpawnNathaniel(time.Hour);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("UnlockTravelingMerchants"))
      return;
    this.nathanielTalkingGuard.gameObject.SetActive(false);
  }

  private void UnlockTravelingMerchants(string progress, bool unlock)
  {
    if (!unlock || !progress.Equals(nameof (UnlockTravelingMerchants)))
      return;
    this.nathanielTalkingGuard.gameObject.SetActive(false);
  }

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnLuciaLanternFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardWedding);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardWinterFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardMusicFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardSummerBBQ);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardHalloween);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardFurnitureFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardSnowFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnBernardPetFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnCatherineGardenFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnCordiMushroomFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnLucia);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnLuciaLanternFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardWedding);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardWinterFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardMusicFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardSummerBBQ);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardHalloween);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardFurnitureFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardSnowFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnBernardPetFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnCatherineGardenFest);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnCordiMushroomFest);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnLuciaLanternFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardWedding);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardWinterFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardMusicFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardSummerBBQ);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardHalloween);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardFurnitureFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardSnowFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnBernardPetFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnCatherineGardenFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnCordiMushroomFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnLucia);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnLuciaLanternFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardWedding);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardWinterFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardMusicFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardSummerBBQ);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardHalloween);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardFurnitureFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardSnowFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnBernardPetFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnCatherineGardenFest);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnCordiMushroomFest);
    Player.Instance?.RemovePauseObject("town");
    if ((bool) (UnityEngine.Object) this.lucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    if ((bool) (UnityEngine.Object) this.raimi)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.raimi);
    if ((bool) (UnityEngine.Object) this.nathaniel)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
    if ((bool) (UnityEngine.Object) this.luciaLanternFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.luciaLanternFest);
    if ((bool) (UnityEngine.Object) this.bernardWedding)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardWedding);
    if ((bool) (UnityEngine.Object) this.bernardWinterFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardWinterFest);
    if ((bool) (UnityEngine.Object) this.bernardMusicFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardMusicFest);
    if ((bool) (UnityEngine.Object) this.bernardSummerBBQ)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardSummerBBQ);
    if ((bool) (UnityEngine.Object) this.bernardHalloween)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardHalloween);
    if ((bool) (UnityEngine.Object) this.bernardFurnitureFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardFurnitureFest);
    if ((bool) (UnityEngine.Object) this.bernardSnowFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardSnowFest);
    if ((bool) (UnityEngine.Object) this.bernardPetFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernardPetFest);
    if ((bool) (UnityEngine.Object) this.catherineGardenFest)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.catherineGardenFest);
    if (!(bool) (UnityEngine.Object) this.cordiMushroomFest)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordiMushroomFest);
  }

  private void SpawnLucia(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.lucia || hour < 10 || hour > 14 || !Player.Instance.QuestList.HasQuest(this.journeyToDragonsMeet1.name) || (double) DayCycle.Day < (double) Player.Instance.QuestList.GetQuest(this.journeyToDragonsMeet1.name).GetProgress("start") + 1.0) && !Player.Instance.QuestList.HasQuest("TheSunDragonsProtection2Quest"))
      return;
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(267.5417f, 299.76f, 0.0f));
    this.lucia.QuestReadyToTurnIn(this.journeyToDragonsMeet1.name);
    this.lucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_DragonsMeet_TurnIn_D
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuestIconLetsGo),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection1Quest");
              Player.Instance.QuestList.StartQuest("TheSunDragonsProtection2Quest");
              this.journeyToDragonsMeetCutscene1.Begin();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_DragonsMeet_TurnIn_O2),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
  }

  private void DespawnLucia(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.lucia || hour >= 10 && hour <= 14)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
  }

  private void SpawnLuciaLanternFest(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.luciaLanternFest || hour < 19 || hour > 23 || !Player.Instance.QuestList.HasQuest("LanternFestival4Quest")) && ((bool) (UnityEngine.Object) this.luciaLanternFest || hour < 19 || hour > 23 || !Player.Instance.QuestList.HasQuest("LanternFestival5Quest")))
      return;
    this.luciaLanternFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.luciaLanternFest.QuestReadyToTurnIn("LanternFestival4Quest");
    this.luciaLanternFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.LanternFest_AttendEvent
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.YesLetsGo),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("LanternFestival4Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(21, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(106.7917f, 73.30341f, 0.0f), "LanternFestival", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.North;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.luciaLanternFest);
              }));
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NoImNotReady),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnLuciaLanternFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.luciaLanternFest || hour >= 19 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.luciaLanternFest);
  }

  private void SpawnBernardWedding(int hour, int minute)
  {
    foreach (QuestAsset marriageQuest in this.marriageQuests)
    {
      if (Player.Instance.QuestList.HasQuest(marriageQuest.name) && (double) Player.Instance.QuestList.GetQuest(marriageQuest.name).GetProgress("Days") >= 1.0)
        this.isGettingMarried = true;
    }
    if ((bool) (UnityEngine.Object) this.bernardWedding || hour < 16 /*0x10*/ || hour > 20 || !this.isGettingMarried)
      return;
    this.bernardWedding = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardWedding.QuestReadyToTurnIn("LanternFestival4Quest");
    this.bernardWedding.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Wedding_StartEvent_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.YesLetsGo),
            action = (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(115f, 73f, 0.0f), "EventCenter", onLoad: (UnityAction) (() =>
            {
              Player.Instance.facingDirection = Direction.North;
              SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardWedding);
            })))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wedding_StartEvent_O2),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardWedding(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardWedding || hour >= 16 /*0x10*/ && hour <= 20)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardWedding);
  }

  private void SpawnBernardWinterFest(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.bernardWinterFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("WinterFestival2Quest")) && ((bool) (UnityEngine.Object) this.bernardWinterFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("WinterFestival3Quest")))
      return;
    this.bernardWinterFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardWinterFest.QuestReadyToTurnIn("WinterFestival2Quest");
    this.bernardWinterFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.WinterFest_AttendEvent_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WinterFest_AttendEvent_O1),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("WinterFestival2Quest");
              Player.Instance.QuestList.AbandonQuest("HolidaySoup");
              foreach (QuestAsset secretSantaQuest in this.secretSantaQuests)
                Player.Instance.QuestList.AbandonQuest(secretSantaQuest.name);
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(157.2083f, 288.6174f, 0.0f), "WinterFestival", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.North;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardWinterFest);
              }));
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NoImNotReady),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardWinterFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardWinterFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardWinterFest);
  }

  private void SpawnBernardMusicFest(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.bernardMusicFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("MusicFestival2Quest")) && ((bool) (UnityEngine.Object) this.bernardMusicFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("MusicFestival3Quest")))
      return;
    this.bernardMusicFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardMusicFest.QuestReadyToTurnIn("MusicFestival2Quest");
    this.bernardMusicFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MusicFest_AttendEvent_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_AttendEvent_O1),
            action = (UnityAction) (() => this.MusicFestivalBernardResponse(this.bernardMusicFest))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuestIconLetsGo),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("MusicFestival2Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(207.5417f, 154.9742f, 0.0f), "MusicFestival", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.North;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardMusicFest);
              }));
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_NotRightNow),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  public void MusicFestivalBernardResponse(NPCAI npc)
  {
    npc.localizedDialogueTree.ResetTree();
    this.bernardMusicFest.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MusicFest_AttendEvent_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ISee),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  private void DespawnBernardMusicFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardMusicFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardMusicFest);
  }

  private void SpawnBernardSummerBBQ(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.bernardSummerBBQ || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("SummerBBQ2Quest")) && ((bool) (UnityEngine.Object) this.bernardSummerBBQ || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("SummerBBQ3Quest")))
      return;
    this.bernardSummerBBQ = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardSummerBBQ.QuestReadyToTurnIn("SummerBBQ2Quest");
    this.bernardSummerBBQ.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SummerBBQ_AttendEvent_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.SummerBBQ_AttendEvent_O1),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("SummerBBQ2Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(96.70834f, 82.43687f, 0.0f), "SummerBBQ", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.South;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardSummerBBQ);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardSummerBBQ(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardSummerBBQ || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardSummerBBQ);
  }

  private void SpawnBernardHalloween(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.bernardHalloween || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("Halloween2Quest")) && ((bool) (UnityEngine.Object) this.bernardHalloween || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("Halloween3Quest")))
      return;
    this.bernardHalloween = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardHalloween.QuestReadyToTurnIn("Halloween2Quest");
    this.bernardHalloween.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Halloween_Bernard_StartEvent
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsGo),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("Halloween2Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(208.05f, 239.1f, 0.0f), "Halloween", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.North;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardHalloween);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardHalloween(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardHalloween || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardHalloween);
  }

  private void SpawnBernardFurnitureFest(int hour, int minute)
  {
    if (((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestSp2Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestSp3Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestSum2Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestSum3Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestFall2Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestFall3Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestWin2Quest")) && ((bool) (UnityEngine.Object) this.bernardFurnitureFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("FurnFestWin3Quest")))
      return;
    this.bernardFurnitureFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.bernardFurnitureFest.QuestReadyToTurnIn("FurnFestSp2Quest");
        break;
      case Season.Summer:
        this.bernardFurnitureFest.QuestReadyToTurnIn("FurnFestSum2Quest");
        break;
      case Season.Fall:
        this.bernardFurnitureFest.QuestReadyToTurnIn("FurnFestFall2Quest");
        break;
      case Season.Winter:
        this.bernardFurnitureFest.QuestReadyToTurnIn("FurnFestWin2Quest");
        break;
    }
    string seasonScene = "";
    this.bernardFurnitureFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_FurnitureFest_Dialogue
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsGo),
            action = (UnityAction) (() =>
            {
              switch (SingletonBehaviour<DayCycle>.Instance.Season)
              {
                case Season.Spring:
                  Player.Instance.QuestList.CompleteQuest("FurnFestSp2Quest");
                  seasonScene = "FurnitureFestival";
                  break;
                case Season.Summer:
                  Player.Instance.QuestList.CompleteQuest("FurnFestSum2Quest");
                  seasonScene = "FurnitureFestival_Summer";
                  break;
                case Season.Fall:
                  Player.Instance.QuestList.CompleteQuest("FurnFestFall2Quest");
                  seasonScene = "FurnitureFestival_Fall";
                  break;
                case Season.Winter:
                  Player.Instance.QuestList.CompleteQuest("FurnFestWin2Quest");
                  seasonScene = "FurnitureFestival_Winter";
                  break;
              }
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(248.375f, 207.0644f, 0.0f), seasonScene, onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.North;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardFurnitureFest);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardFurnitureFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardFurnitureFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardFurnitureFest);
  }

  private void SpawnBernardSnowFest(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || DayCycle.MonthDay != 14 || ((bool) (UnityEngine.Object) this.bernardSnowFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("SnowFest1Quest")) && ((bool) (UnityEngine.Object) this.bernardSnowFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("SnowFest2Quest")))
      return;
    this.bernardSnowFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardSnowFest.QuestReadyToTurnIn("SnowFest1Quest");
    this.bernardSnowFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SnowFest_Attend_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsGo),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("SnowFest1Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(174.1667f, 314.25f, 0.0f), "WinterFestival2", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.South;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardSnowFest);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardSnowFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardSnowFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardSnowFest);
  }

  private void SpawnBernardPetFest(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Summer || DayCycle.MonthDay != 7 || ((bool) (UnityEngine.Object) this.bernardPetFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("PetFestival2Quest")) && ((bool) (UnityEngine.Object) this.bernardPetFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("PetFestival3Quest")))
      return;
    this.bernardPetFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.bernardPetFest.QuestReadyToTurnIn("PetFestival2Quest");
    this.bernardPetFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.PetFest_Attend_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.PetFest_Attend_O1),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("PetFestival2Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(157.3333f, 436.1081f, 0.0f), "SummerFestival", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.South;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardPetFest);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnBernardPetFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.bernardPetFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernardPetFest);
  }

  private void SpawnCatherineGardenFest(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Spring || DayCycle.MonthDay != 14 || ((bool) (UnityEngine.Object) this.catherineGardenFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("GardenFestival2Quest")) && ((bool) (UnityEngine.Object) this.catherineGardenFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("GardenFestival3Quest")))
      return;
    this.catherineGardenFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.catherineGardenFest.QuestReadyToTurnIn("GardenFestival2Quest");
    this.catherineGardenFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.GardenFest_Attend_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsGo),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("GardenFestival2Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(15, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(205.3333f, 195.6329f, 0.0f), "SpringFestival", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.North;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.catherineGardenFest);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnCatherineGardenFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.catherineGardenFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.catherineGardenFest);
  }

  private void SpawnCordiMushroomFest(int hour, int minute)
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall || DayCycle.MonthDay != 14 || ((bool) (UnityEngine.Object) this.cordiMushroomFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("MushroomFestival2Quest")) && ((bool) (UnityEngine.Object) this.cordiMushroomFest || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("MushroomFestival3Quest")))
      return;
    this.cordiMushroomFest = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordi", new Vector3(267.5417f, 299.76f, 0.0f), "Town10");
    this.cordiMushroomFest.QuestReadyToTurnIn("MushroomFestival2Quest");
    this.cordiMushroomFest.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MushroomFest_Attend_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_Attend_O1A),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("MushroomFestival2Quest");
              DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
              DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
              int year = time.Year;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int month = time.Month;
              time = SingletonBehaviour<DayCycle>.Instance.Time;
              int day = time.Day;
              int hour1 = Mathf.Clamp(18, 6, 23);
              DateTime dateTime = new DateTime(year, month, day, hour1, 0, 0, DateTimeKind.Utc);
              instance.Time = dateTime;
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(436.5f, 177.5f, 0.0f), "FallFestival", onLoad: (UnityAction) (() =>
              {
                Player.Instance.facingDirection = Direction.South;
                SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cordiMushroomFest);
              }));
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  private void DespawnCordiMushroomFest(int hour, int minute)
  {
    if (!(bool) (UnityEngine.Object) this.cordiMushroomFest || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cordiMushroomFest);
  }

  private void SpawnRaimi(int hour)
  {
    if (Player.Instance.QuestList.HasQuestOrCompletedQuest("RaimiIntroQuest") || (bool) (UnityEngine.Object) this.raimi)
      return;
    this.raimi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Raimi", new Vector3(418f, 356.8532f, 0.0f), "Town10");
    this.raimi.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.QuestManager_RaimiIntro_D1,
        ScriptLocalization.QuestManager_RaimiIntro_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.QuestManager_RaimiIntro_O1),
            action = (UnityAction) (() =>
            {
              if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ObtainedWeapon"))
                DialogueController.Instance.PushDialogue(new DialogueNode()
                {
                  dialogueText = new List<string>()
                  {
                    ScriptLocalization.RNPC_Lucius_Cycle13_O1a
                  }
                }, (UnityAction) (() =>
                {
                  Player.Instance.QuestList.StartQuest(SingletonBehaviour<QuestManager>.Instance.GetQuest("RaimiIntroQuest"));
                  SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(57.70834f, 57.98276f), "Wilderness1", onFade: (UnityAction) (() => Player.Instance.facingDirection = Direction.East));
                }), ignoreDialogueOnGoing: true);
              else
                DialogueController.Instance.PushDialogue(new DialogueNode()
                {
                  dialogueText = new List<string>()
                  {
                    ScriptLocalization.QuestManager_RaimiIntro_D3
                  }
                }, ignoreDialogueOnGoing: true);
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuestManager_RaimiIntro_O2),
            action = (UnityAction) null
          }
        }
      }
    });
  }

  private void SpawnNathaniel(int hour)
  {
    if ((bool) (UnityEngine.Object) this.nathaniel)
      return;
    int day = DayCycle.Day;
  }

  private void SpawnSoupPot()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || !Player.Instance.QuestList.HasQuestOrCompletedQuest("HolidaySoup"))
      return;
    if (DayCycle.MonthDay == 1)
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => UnityEngine.Object.FindObjectOfType<SoupBundleController>().ResetBundles()));
    if (DayCycle.MonthDay < 3 || DayCycle.MonthDay > 27)
      return;
    this.soupPot.SetActive(true);
  }

  public int Order => 80 /*0x50*/;
}
