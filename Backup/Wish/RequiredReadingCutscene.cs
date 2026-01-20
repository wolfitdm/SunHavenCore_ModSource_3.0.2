// Decompiled with JetBrains decompiler
// Type: Wish.RequiredReadingCutscene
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

public class RequiredReadingCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  private NPCAI potionMaster;
  [SerializeField]
  private GameObject potioncraftTome;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RequiredReadingQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RequiredReadingCutscene requiredReadingCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(requiredReadingCutscene.\u003CSceneRoutine\u003Eb__4_0), new UnityAction(((Cutscene) requiredReadingCutscene).Continue));
    yield return (object) requiredReadingCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MasterOfPotions);
    yield return (object) requiredReadingCutscene.DialogueSingle(ScriptLocalization.RequiredReading_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RequiredReading_O01, (UnityAction) null)
    }, false);
    yield return (object) requiredReadingCutscene.DialogueSingle(ScriptLocalization.RequiredReading_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RequiredReading_O02, (UnityAction) null)
    }, false);
    yield return (object) requiredReadingCutscene.DialogueSingle(ScriptLocalization.RequiredReading_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O04, (UnityAction) null)
    }, false);
    yield return (object) requiredReadingCutscene.DialogueSingleNoResponse(ScriptLocalization.RequiredReading_D04, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(requiredReadingCutscene.\u003CSceneRoutine\u003Eb__4_1));
    yield return (object) requiredReadingCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) requiredReadingCutscene.DialogueSingleNoResponse(ScriptLocalization.RequiredReading_D05, true);
    requiredReadingCutscene.Complete();
  }
}
