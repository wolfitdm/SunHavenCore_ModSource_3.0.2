// Decompiled with JetBrains decompiler
// Type: Wish.AltarRoomRewardCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class AltarRoomRewardCutscene : Cutscene
{
  private Progress altar;
  public static List<(string, int)> altarProgress = new List<(string, int)>()
  {
    ("DynusAltarFarming", 11),
    ("DynusAltarWithergate", 26),
    ("DynusAltarGold", 9),
    ("DynusAltarMining", 9),
    ("DynusAltarFishing", 9),
    ("DynusAltarCooking", 9),
    ("DynusAltarForaging", 14),
    ("DynusAltarFruit", 22),
    ("DynusAltarRareItems", 14)
  };

  public void BeginCutscene(Progress progress)
  {
    this.altar = progress;
    this.Begin();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DynusAltarStatus.GetNumAltars() < 7 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EpilogueStarted"))
      return;
    Player.Instance.QuestList.StartQuest("Daybreak1AQuest");
  }

  public override void Complete()
  {
    Player.Instance.ShowPetGraphics();
    DialogueController.Instance.CancelDialogue();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    AltarRoomRewardCutscene roomRewardCutscene = this;
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_AltarKeeper);
    switch (roomRewardCutscene.altar.progressID)
    {
      case "DynusAltarCooking":
        Utilities.UnlockAcheivement(31 /*0x1F*/);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D06, false);
        break;
      case "DynusAltarFarming":
        Utilities.UnlockAcheivement(26);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D01, false);
        break;
      case "DynusAltarFishing":
        Utilities.UnlockAcheivement(25);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D05, false);
        break;
      case "DynusAltarForaging":
        Utilities.UnlockAcheivement(27);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D07, false);
        break;
      case "DynusAltarFruit":
        Utilities.UnlockAcheivement(30);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D08, false);
        break;
      case "DynusAltarGold":
        Utilities.UnlockAcheivement(28);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D03, false);
        break;
      case "DynusAltarMining":
        Utilities.UnlockAcheivement(24);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D04, false);
        break;
      case "DynusAltarRareItems":
        Utilities.UnlockAcheivement(32 /*0x20*/);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D09, false);
        break;
      case "DynusAltarWithergate":
        Utilities.UnlockAcheivement(29);
        yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D02, false);
        break;
    }
    int numAltars = DynusAltarStatus.GetNumAltars();
    if (numAltars < 7)
      yield return (object) roomRewardCutscene.DialogueSingleNoResponse($"{ScriptLocalization.AltarRoomReward_D10} {numAltars.ToString()} {ScriptLocalization.AltarRoomReward_D11}", true);
    else if (numAltars < 9)
    {
      yield return (object) roomRewardCutscene.DialogueSingleNoResponse($"{ScriptLocalization.AltarRoomReward_D12}  {numAltars.ToString()} {ScriptLocalization.AltarRoomReward_D13}", true);
    }
    else
    {
      yield return (object) roomRewardCutscene.DialogueSingleNoResponse(ScriptLocalization.AltarRoomReward_D14, true);
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EpilogueStarted"))
        Player.Instance.QuestList.StartQuest("Daybreak1AQuest");
    }
    roomRewardCutscene.Complete();
  }
}
