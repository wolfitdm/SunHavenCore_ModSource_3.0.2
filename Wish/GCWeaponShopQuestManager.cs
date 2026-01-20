// Decompiled with JetBrains decompiler
// Type: Wish.GCWeaponShopQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GCWeaponShopQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject elyssiaInvestigationGroup;
  [SerializeField]
  private GameObject elyssiaQuestMaker;
  public GameObject smitheryAnomalies;
  [SerializeField]
  private GameObject replaySmitheryVisionCutsceneTrigger;
  [SerializeField]
  private GameObject moreAnomaliesVisionCutsceneTrigger;
  private NPCAI theGreatSmith;
  public GameObject tnpcPreUnlockedWeaponShop;
  public GameObject tnpcPostUnlockedWeaponShop;
  public GameObject[] anvilsGO;

  public void Initialize()
  {
    this.UpdateQuestStates();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWeaponShop"))
    {
      this.UpdateTheGreatSmithDialogue();
      this.tnpcPreUnlockedWeaponShop.SetActive(true);
      this.tnpcPostUnlockedWeaponShop.SetActive(false);
      foreach (GameObject gameObject in this.anvilsGO)
        gameObject.SetActive(true);
    }
    else
    {
      this.tnpcPreUnlockedWeaponShop.SetActive(false);
      this.tnpcPostUnlockedWeaponShop.SetActive(true);
      foreach (GameObject gameObject in this.anvilsGO)
        gameObject.SetActive(false);
    }
  }

  public int Order => 1000;

  private void OnEnable()
  {
    QuestInspect.OnOverallProgressComplete += new Action<string, string>(this.HandleQuestProgressComplete);
  }

  private void OnDisable()
  {
    QuestInspect.OnOverallProgressComplete -= new Action<string, string>(this.HandleQuestProgressComplete);
  }

  private void HandleQuestProgressComplete(string questName, string trigger)
  {
    this.UpdateQuestStates();
  }

  private void UpdateTheGreatSmithDialogue()
  {
    this.theGreatSmith = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(ScriptLocalization.NPCName_TheGreatSmith);
    this.theGreatSmith.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "The forge is closed for now. We're… not exactly equipped to keep up with the orders at the moment."
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NoProblem),
            action = (UnityAction) (() => this.theGreatSmith.EndInteract(0))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.theGreatSmith.EndInteract(0))
          }
        }
      }
    });
  }

  public void CancelTheGreatSmithDialogueOverride() => this.theGreatSmith.CancelDialogueOverride();

  public void UpdateQuestStates()
  {
    this.UpdateAnomaliesActive();
    this.elyssiaInvestigationGroup.SetActive(Player.Instance.QuestList.HasQuest("TheGreatSmitheryQuest") || Player.Instance.QuestList.HasQuest("MoreAnomaliesQuest"));
    bool flag = Player.Instance.QuestList.HasQuest("TheGreatSmitheryQuest") || Player.Instance.QuestList.HasQuestAndCompletedQuest("MoreAnomaliesQuest");
    if (!Cutscene.Active)
      this.elyssiaQuestMaker.SetActive(flag);
    this.replaySmitheryVisionCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuest("MoreAnomaliesQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SmitheryAnomalysFound"));
    this.moreAnomaliesVisionCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuestAndCompletedQuest("MoreAnomaliesQuest"));
  }

  public void UpdateAnomaliesActive()
  {
    this.smitheryAnomalies.SetActive((!Player.Instance.QuestList.HasQuest("TheGreatSmitheryQuest") || !Cutscene.Active) && (!Player.Instance.QuestList.HasQuest("MoreAnomaliesQuest") || !Cutscene.Active));
  }

  public void TurnOffElyssiaQuestMaker() => this.elyssiaQuestMaker.SetActive(false);

  public void ToggleElyssiaInvestigationGroup(bool isActive)
  {
    this.elyssiaInvestigationGroup.SetActive(isActive);
  }

  public void TurnOffAllTriggers()
  {
    this.elyssiaInvestigationGroup.SetActive(false);
    this.elyssiaQuestMaker.SetActive(false);
    this.replaySmitheryVisionCutsceneTrigger.SetActive(false);
    this.moreAnomaliesVisionCutsceneTrigger.SetActive(false);
  }
}
