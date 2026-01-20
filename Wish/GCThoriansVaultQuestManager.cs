// Decompiled with JetBrains decompiler
// Type: Wish.GCThoriansVaultQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class GCThoriansVaultQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject elyssiaInvestigationGroup;
  public NPCAI Elyssia;
  [SerializeField]
  private GameObject elyssiaQuestMaker;
  public NPCAI MageCristus;
  [SerializeField]
  private GameObject inspectStatuesGroup;
  [SerializeField]
  private GameObject answerKeyStatuesGroup;
  [SerializeField]
  private GameObject statueSolvedGroup;
  [SerializeField]
  private GameObject replayThoriansVaultCutsceneTrigger;
  [SerializeField]
  private GameObject gettingWarmerCutsceneTrigger;

  private void Awake()
  {
    ThoriansVaultStatue.OnOverallProgressComplete += new Action<string, string>(this.HandleOverallProgressComplete);
  }

  private void OnDestroy()
  {
    ThoriansVaultStatue.OnOverallProgressComplete -= new Action<string, string>(this.HandleOverallProgressComplete);
  }

  public void Initialize() => this.UpdateQuestStates();

  public int Order => 1000;

  private void HandleOverallProgressComplete(string questName, string progressTrigger)
  {
    this.UpdateQuestStates();
  }

  public void UpdateQuestStates()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ThoriansVaultVisionSeen"))
      this.ToggleElyssiaInvestigationGroup(true);
    this.elyssiaQuestMaker.SetActive(Player.Instance.QuestList.HasQuest("GettingWarmerQuest") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("InvestigatedTheMyriad"));
    this.replayThoriansVaultCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuest("ThoriansVaultQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("InvestigatedTheMyriad"));
    this.gettingWarmerCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuest("GettingWarmerQuest") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("InvestigatedTheMyriad"));
    if (!Player.Instance.QuestList.HasQuest("GettingWarmerQuest"))
      return;
    this.TurnOnStatueSolvedGroup();
  }

  public void ToggleElyssiaInvestigationGroup(bool isActive)
  {
    this.elyssiaInvestigationGroup.SetActive(isActive);
  }

  public void ToggleElyssiaQuestMaker(bool isActive) => this.elyssiaQuestMaker.SetActive(isActive);

  public void TurnOnStatueSolvedGroup()
  {
    this.statueSolvedGroup.SetActive(true);
    this.inspectStatuesGroup.SetActive(false);
    this.answerKeyStatuesGroup.SetActive(false);
  }

  public void ToggleAnswerKeyStatuesGroup(bool isActive)
  {
    this.answerKeyStatuesGroup.SetActive(isActive);
    this.inspectStatuesGroup.SetActive(!isActive);
  }
}
