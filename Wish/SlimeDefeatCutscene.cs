// Decompiled with JetBrains decompiler
// Type: Wish.SlimeDefeatCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SlimeDefeatCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private GameObject adventurer;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.adventurer.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    SlimeDefeatCutscene slimeDefeatCutscene = this;
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.SetFullPath(slimeDefeatCutscene.playerPath, 2.75f, new UnityAction(((Cutscene) slimeDefeatCutscene).Continue));
    yield return (object) slimeDefeatCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ryder);
    yield return (object) slimeDefeatCutscene.DialogueSingle(ScriptLocalization.BossSlime_Defeat_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossSlime_Defeat_O1, (UnityAction) null)
    }, false);
    yield return (object) slimeDefeatCutscene.DialogueSingleWithResponse(ScriptLocalization.BossSlime_Defeat_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossSlime_Defeat_O2A, (UnityAction) null),
      (ScriptLocalization.BossSlime_Defeat_O2B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.BossSlime_Defeat_D3,
      ScriptLocalization.BossSlime_Defeat_D4
    }, true);
    QuestRewards instance = SingletonBehaviour<QuestRewards>.Instance;
    List<SerializedItemDataAmount> questChoiceRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount1 = new SerializedItemDataAmount();
    serializedItemDataAmount1.id = 60000;
    serializedItemDataAmount1.amount = 500;
    questChoiceRewards.Add(serializedItemDataAmount1);
    SerializedItemDataAmount serializedItemDataAmount2 = new SerializedItemDataAmount();
    serializedItemDataAmount2.id = 60005;
    serializedItemDataAmount2.amount = 300;
    questChoiceRewards.Add(serializedItemDataAmount2);
    List<SerializedItemDataAmount> questGuaranteedRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount3 = new SerializedItemDataAmount();
    serializedItemDataAmount3.id = 13129;
    serializedItemDataAmount3.amount = 1;
    questGuaranteedRewards.Add(serializedItemDataAmount3);
    UnityAction onAccept = new UnityAction(((Cutscene) slimeDefeatCutscene).Continue);
    instance.SetRewards(questChoiceRewards, questGuaranteedRewards, onAccept);
    SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) slimeDefeatCutscene).Continue));
    yield return (object) slimeDefeatCutscene.WaitForContinue();
    slimeDefeatCutscene.Complete();
  }
}
