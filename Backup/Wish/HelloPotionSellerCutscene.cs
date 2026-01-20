// Decompiled with JetBrains decompiler
// Type: Wish.HelloPotionSellerCutscene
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

public class HelloPotionSellerCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  private NPCAI potionMaster;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("HelloPotionSellerQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    HelloPotionSellerCutscene potionSellerCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(potionSellerCutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) potionSellerCutscene).Continue));
    yield return (object) potionSellerCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MasterOfPotions);
    yield return (object) potionSellerCutscene.DialogueSingle(ScriptLocalization.NPC_MasterOfPotions_OL1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HelloPotionSeller_O01, (UnityAction) null)
    }, false);
    yield return (object) potionSellerCutscene.DialogueSingle(ScriptLocalization.HelloPotionSeller_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HelloPotionSeller_O02, (UnityAction) null)
    }, false);
    yield return (object) potionSellerCutscene.DialogueSingle(ScriptLocalization.HelloPotionSeller_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HelloPotionSeller_O03, (UnityAction) null)
    }, false);
    yield return (object) potionSellerCutscene.DialogueSingle(ScriptLocalization.HelloPotionSeller_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HelloPotionSeller_O04, (UnityAction) null)
    }, false);
    yield return (object) potionSellerCutscene.DialogueSingle(ScriptLocalization.HelloPotionSeller_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HelloPotionSeller_O05, (UnityAction) null)
    }, false);
    yield return (object) potionSellerCutscene.DialogueSingle(ScriptLocalization.HelloPotionSeller_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HelloPotionSeller_O06, (UnityAction) null)
    }, false);
    yield return (object) potionSellerCutscene.DialogueSingleNoResponse(ScriptLocalization.HelloPotionSeller_D09, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) potionSellerCutscene.DialogueSingleNoResponse(ScriptLocalization.HelloPotionSeller_D07, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(potionSellerCutscene.\u003CSceneRoutine\u003Eb__3_1));
    yield return (object) potionSellerCutscene.WaitForContinue();
    potionSellerCutscene.Complete();
  }
}
