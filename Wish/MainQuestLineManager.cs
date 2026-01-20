// Decompiled with JetBrains decompiler
// Type: Wish.MainQuestLineManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MainQuestLineManager : SingletonBehaviour<MainQuestLineManager>
{
  [SerializeField]
  private Cutscene part2Cutscene;
  [SerializeField]
  private Cutscene timeOfNeedCutscene;
  [SerializeField]
  private Cutscene creditsCutscene;
  [SerializeField]
  private Cutscene nivaraGrowthCutscene2;
  [SerializeField]
  private Cutscene darknessCutscene;
  [SerializeField]
  private Cutscene firstTimePassedOutCutscene;
  [SerializeField]
  private Cutscene epilogueNivaraSummons;
  [SerializeField]
  private Cutscene epilogueTonyaSummons;
  [SerializeField]
  private Cutscene miyeonBeanstalkCutscene;
  [SerializeField]
  private Cutscene witherballInviteCutscene;
  [SerializeField]
  private Cutscene dayOfRestCutscene;

  private new void Awake()
  {
    CharacterData.onLevelUp += (UnityAction<ProfessionType, int>) ((profession, level) => this.CheckToStartPart2(level));
    Player.onCompleteSleep += new UnityAction(this.OnCompleteSleep);
    Player.onDying += new UnityAction(this.OnDying);
  }

  private void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    if (Player.Instance.QuestList.HasQuestAndCompletedQuest("PathToNelvari12Quest"))
      Player.Instance.QuestList.CompleteQuest("PathToNelvari12Quest");
    else if (Player.Instance.QuestList.HasQuestAndCompletedQuest("PathToNelvari18Quest"))
    {
      Player.Instance.QuestList.CompleteQuest("PathToNelvari18Quest");
    }
    else
    {
      if (!Player.Instance.QuestList.HasQuestAndCompletedQuest("DarkWaters15Quest") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DarkWaters15Cutscene"))
        return;
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.DarkWaters15_D01
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.GotIt),
              action = (UnityAction) (() =>
              {
                Player.Instance.QuestList.CompleteQuest("DarkWaters15Quest");
                SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DarkWaters15Cutscene", true);
              })
            }
          }
        }
      });
    }
  }

  private void OnEnable()
  {
    WateringCan.onWater += new UnityAction<int>(this.OnWater);
    Crop.onCropWatered += new UnityAction<int>(this.OnWater);
    Crop.onCropInfused += new UnityAction<int>(this.OnCropInfused);
    Crop.onCropPickedUp += new UnityAction<int>(this.OnCropPickedUp);
    Seeds.onPlant += new UnityAction<int>(this.OnPlantSeeds);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorCutscene8"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorAttack", false);
    }
    else
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorCutscene10"))
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorDarkness", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorAttack", true);
    }
  }

  private void OnCropPickedUp(int cropID)
  {
    switch (cropID)
    {
      case 12000:
        if (!Player.Instance.QuestList.HasQuest("HarvestingWheat1Quest"))
          break;
        Quest quest1 = Player.Instance.QuestList.GetQuest("HarvestingWheat1Quest");
        quest1.SetProgress("harvest", quest1.GetProgress("harvest") + 1f);
        break;
      case 12022:
        if (!Player.Instance.QuestList.HasQuest("PathToNelvari13Quest"))
          break;
        Quest quest = Player.Instance.QuestList.GetQuest("PathToNelvari13Quest");
        Player.Instance.PausePlayerWithDialogue("grapes", ScriptLocalization.QuestManager_GrapesQuest, (UnityAction) (() =>
        {
          quest.SetProgress("grow", 1f);
          DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => Player.Instance.QuestList.CompleteQuest("PathToNelvari13Quest")));
        }));
        break;
    }
  }

  private void OnDisable()
  {
    WateringCan.onWater -= new UnityAction<int>(this.OnWater);
    Crop.onCropWatered -= new UnityAction<int>(this.OnWater);
    Crop.onCropInfused -= new UnityAction<int>(this.OnCropInfused);
    Crop.onCropPickedUp -= new UnityAction<int>(this.OnCropPickedUp);
    Seeds.onPlant -= new UnityAction<int>(this.OnPlantSeeds);
  }

  private void OnWater(int cropID)
  {
    switch (cropID)
    {
      case 12000:
        if (Player.Instance.QuestList.HasQuest("Intro1Quest"))
        {
          Quest quest = Player.Instance.QuestList.GetQuest("Intro1Quest");
          quest.SetProgress("water", quest.GetProgress("water") + 1f);
        }
        if (!Player.Instance.QuestList.HasQuest("WelcomeToSunHaven3Quest"))
          break;
        Quest quest1 = Player.Instance.QuestList.GetQuest("WelcomeToSunHaven3Quest");
        quest1.SetProgress("water", quest1.GetProgress("water") + 1f);
        break;
      case 12022:
        if (Player.Instance.QuestList.HasQuest("PathToNelvari12Quest"))
        {
          Quest quest2 = Player.Instance.QuestList.GetQuest("PathToNelvari12Quest");
          quest2.SetProgress("water", quest2.GetProgress("water") + 1f);
          break;
        }
        if (!Player.Instance.QuestList.HasQuest("PathToNelvari18Quest"))
          break;
        Quest quest3 = Player.Instance.QuestList.GetQuest("PathToNelvari18Quest");
        quest3.SetProgress("water", quest3.GetProgress("water") + 1f);
        break;
    }
  }

  private void OnPlantSeeds(int cropID)
  {
    switch (cropID)
    {
      case 12000:
        if (Player.Instance.QuestList.HasQuest("Intro1Quest"))
        {
          Quest quest = Player.Instance.QuestList.GetQuest("Intro1Quest");
          quest.SetProgress("plant", quest.GetProgress("plant") + 1f);
        }
        if (!Player.Instance.QuestList.HasQuest("WelcomeToSunHaven3Quest"))
          break;
        Quest quest1 = Player.Instance.QuestList.GetQuest("WelcomeToSunHaven3Quest");
        quest1.SetProgress("plant", quest1.GetProgress("plant") + 1f);
        break;
      case 12022:
        if (Player.Instance.QuestList.HasQuest("PathToNelvari12Quest"))
        {
          Quest quest2 = Player.Instance.QuestList.GetQuest("PathToNelvari12Quest");
          quest2.SetProgress("plant", quest2.GetProgress("plant") + 1f);
          break;
        }
        if (!Player.Instance.QuestList.HasQuest("PathToNelvari18Quest"))
          break;
        Quest quest3 = Player.Instance.QuestList.GetQuest("PathToNelvari18Quest");
        quest3.SetProgress("plant", quest3.GetProgress("plant") + 1f);
        break;
      case 12031:
        if (!Player.Instance.QuestList.HasQuest("ANewHome3Quest"))
          break;
        Quest quest4 = Player.Instance.QuestList.GetQuest("ANewHome3Quest");
        quest4.SetProgress("plant", quest4.GetProgress("plant") + 1f);
        break;
    }
  }

  private void OnCropInfused(int cropID)
  {
    if (cropID != 12022 || !Player.Instance.QuestList.HasQuest("PathToNelvari18Quest"))
      return;
    Quest quest = Player.Instance.QuestList.GetQuest("PathToNelvari18Quest");
    quest.SetProgress("infuse", quest.GetProgress("infuse") + 1f);
  }

  private void OnCompleteSleep()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TimeOfNeedCutscene1") && Player.Instance.QuestList.HasQuestAndCompletedQuest("TheSunDragonsProtection8Quest"))
      this.timeOfNeedCutscene.Begin();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NivarasLessonGrowthCutscene2") && Player.Instance.QuestList.HasQuestAndCompletedQuest("NivarasLessonGrowth3Quest"))
      this.nivaraGrowthCutscene2.Begin();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorDarknessCutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorDarkness"))
      this.darknessCutscene.Begin();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FirstTimePassedOut") && ScenePortalManager.ActiveSceneName.Equals("Hospital") && (Object) this.firstTimePassedOutCutscene != (Object) null)
      this.firstTimePassedOutCutscene.Begin();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManaGem") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PeaceWithWithergate8Cutscene") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FriendsToNelvariSummonsCutscene"))
      this.epilogueNivaraSummons.Begin();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EpilogueSpawnTonya") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AHerosHarvestTonyaFarmCutscene"))
      this.epilogueTonyaSummons.Begin();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiyeonsBeanStalkCutscene") && Player.Instance.QuestList.HasQuest("MiyeonsGrowBeanstalkQuest"))
      this.miyeonBeanstalkCutscene.Begin();
    if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Fall && DayCycle.MonthDay == 4 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WitherballInviteCutscene") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Apartment"))
      this.witherballInviteCutscene.Begin();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MoreAnomaliesCutscene") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DayOfRestCutscene") || !Player.Instance.QuestList.HasQuest("DayOfRestQuest"))
      return;
    this.dayOfRestCutscene.Begin();
  }

  private void OnDying()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FirstTimePassedOut") || !ScenePortalManager.ActiveSceneName.Equals("Hospital"))
      return;
    this.firstTimePassedOutCutscene.Begin();
  }

  private void CheckToStartPart2(int level)
  {
    if (Player.Instance.MaxLevel() < 15 || !Player.Instance.QuestList.HasQuest("TheSunDragonsProtection3Quest"))
      return;
    this.StartPart2();
  }

  public void StartPart2() => this.part2Cutscene.Begin();

  public void PlayCredits() => this.creditsCutscene.Begin();
}
