// Decompiled with JetBrains decompiler
// Type: Wish.GCTrainInteriorEntranceQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class GCTrainInteriorEntranceQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject elyssiaInvestigationGroup;
  [SerializeField]
  private GameObject elyssiaQuestMaker;
  [SerializeField]
  private GameObject debreifingCutsceneTrigger;
  [SerializeField]
  private GameObject replayGrandMetroVisionCutsceneTrigger;
  [SerializeField]
  private GameObject whatAnAnomalyCutsceneTrigger;

  public void Initialize() => this.UpdateQuestStates();

  public int Order => 1000;

  public void UpdateQuestStates()
  {
    this.elyssiaInvestigationGroup.SetActive(Player.Instance.QuestList.HasQuest("FarmerOrDetectiveQuest") || Player.Instance.QuestList.HasQuest("DebriefingQuest") || Player.Instance.QuestList.HasQuest("WhatAnAnomalyQuest"));
    bool flag = Player.Instance.QuestList.HasQuest("DebriefingQuest") || Player.Instance.QuestList.QuestComplete("WhatAnAnomalyQuest");
    if (!Cutscene.Active)
      this.elyssiaQuestMaker.SetActive(flag);
    this.debreifingCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuest("DebriefingQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DebriefingCutscene"));
    this.replayGrandMetroVisionCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuest("WhatAnAnomalyQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GrandMetroAnomalysFound"));
    this.whatAnAnomalyCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuestAndCompletedQuest("WhatAnAnomalyQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WhatAnAnomalyCutscene"));
  }

  public void TurnOffElyssiaQuestMaker() => this.elyssiaQuestMaker.SetActive(false);

  public void TurnOffElyssiaInvestigationGroup() => this.elyssiaInvestigationGroup.SetActive(false);

  public void TurnOffAllTriggers()
  {
    this.elyssiaInvestigationGroup.SetActive(false);
    this.elyssiaQuestMaker.SetActive(false);
    this.debreifingCutsceneTrigger.SetActive(false);
    this.replayGrandMetroVisionCutsceneTrigger.SetActive(false);
    this.whatAnAnomalyCutsceneTrigger.SetActive(false);
  }

  public void ToggleDebriefingCutsceneTrigger(bool active)
  {
    this.debreifingCutsceneTrigger.SetActive(active);
    this.elyssiaQuestMaker.SetActive(active);
  }
}
