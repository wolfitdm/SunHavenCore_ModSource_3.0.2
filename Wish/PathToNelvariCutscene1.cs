// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene1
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

public class PathToNelvariCutscene1 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene1 nelvariCutscene1 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene1).Continue));
    yield return (object) nelvariCutscene1.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(186.875f, 104.2393f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) nelvariCutscene1.DialogueSingleWithResponse(ScriptLocalization.PathToNelvari1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari1_O01A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari1_O01B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.PathToNelvari1_D02,
      ScriptLocalization.PathToNelvari1_D03
    }, true);
    SingletonBehaviour<BookHandler>.Instance.ReadBook("<align=\"center\">Tel'ath e'so sendora,\nlesoss tel'es.\nAntal'a bashora,\nmar'a e'so o'olores.");
    BookHandler.onCloseBook += new UnityAction(((Cutscene) nelvariCutscene1).Continue);
    yield return (object) nelvariCutscene1.WaitForContinue();
    yield return (object) nelvariCutscene1.DialogueSingleWithResponse(ScriptLocalization.PathToNelvari1_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari1_O04A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari1_O04B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.PathToNelvari1_D05,
      ScriptLocalization.PathToNelvari1_D06
    }, false);
    yield return (object) nelvariCutscene1.DialogueSingle(ScriptLocalization.PathToNelvari1_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari1_O07, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene1.DialogueSingle(ScriptLocalization.PathToNelvari1_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari1_O08, (UnityAction) null)
    }, true);
    Player.Instance.QuestList.CompleteQuest("PathToNelvari3Quest", "Amanda", new UnityAction(((Cutscene) nelvariCutscene1).Continue));
    yield return (object) nelvariCutscene1.WaitForContinue();
    nelvariCutscene1.Complete();
  }
}
