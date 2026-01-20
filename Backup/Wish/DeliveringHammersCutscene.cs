// Decompiled with JetBrains decompiler
// Type: Wish.DeliveringHammersCutscene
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

public class DeliveringHammersCutscene : Cutscene
{
  [SerializeField]
  private GCWeaponShopQuestManager weaponShopQuestManager;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private GameObject tnpcs;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DeliveringHammersQuest");
    this.weaponShopQuestManager.CancelTheGreatSmithDialogueOverride();
  }

  protected override IEnumerator SceneRoutine()
  {
    DeliveringHammersCutscene deliveringHammersCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(deliveringHammersCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) deliveringHammersCutscene).Continue));
    yield return (object) deliveringHammersCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_TheGreatSmith);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D01, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(deliveringHammersCutscene.\u003CSceneRoutine\u003Eb__5_1), new UnityAction(((Cutscene) deliveringHammersCutscene).Continue));
    yield return (object) deliveringHammersCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D02, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(deliveringHammersCutscene.\u003CSceneRoutine\u003Eb__5_2), new UnityAction(((Cutscene) deliveringHammersCutscene).Continue));
    yield return (object) deliveringHammersCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D03, false);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D04, false);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_TheGreatSmith);
    yield return (object) deliveringHammersCutscene.DialogueSingle(ScriptLocalization.DeliveringHammers_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DeliveringHammers_O06, (UnityAction) null)
    }, false);
    yield return (object) deliveringHammersCutscene.DialogueSingle(ScriptLocalization.DeliveringHammers_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DeliveringHammers_O07, (UnityAction) null)
    }, false);
    yield return (object) deliveringHammersCutscene.DialogueSingle(ScriptLocalization.DeliveringHammers_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DeliveringHammers_O08, (UnityAction) null)
    }, false);
    yield return (object) deliveringHammersCutscene.DialogueSingle(ScriptLocalization.DeliveringHammers_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UhHuh, (UnityAction) null)
    }, false);
    yield return (object) deliveringHammersCutscene.DialogueSingle(ScriptLocalization.DeliveringHammers_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DeliveringHammers_O10, (UnityAction) null)
    }, false);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D11, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D12, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(deliveringHammersCutscene.\u003CSceneRoutine\u003Eb__5_3));
    yield return (object) deliveringHammersCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) deliveringHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveringHammers_D13, true);
    deliveringHammersCutscene.Complete();
  }
}
