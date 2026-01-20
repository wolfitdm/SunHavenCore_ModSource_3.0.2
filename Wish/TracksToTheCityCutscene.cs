// Decompiled with JetBrains decompiler
// Type: Wish.TracksToTheCityCutscene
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

public class TracksToTheCityCutscene : Cutscene
{
  [SerializeField]
  private NPCAI conductor;
  [SerializeField]
  private Animator frankieAnim;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TracksToTheCityQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TracksToTheCityCutscene toTheCityCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(toTheCityCutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) toTheCityCutscene).Continue));
    yield return (object) toTheCityCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Conductor);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorCutscene10"))
    {
      yield return (object) toTheCityCutscene.DialogueSingle(ScriptLocalization.TracksToTheCity_D01, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TracksToTheCity_O01A, (UnityAction) null),
        (ScriptLocalization.TracksToTheCity_O01B, (UnityAction) null)
      }, false);
      yield return (object) toTheCityCutscene.DialogueSingle(ScriptLocalization.TracksToTheCity_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TracksToTheCity_O02, (UnityAction) null)
      }, true);
    }
    else
    {
      yield return (object) toTheCityCutscene.DialogueSingle(ScriptLocalization.TracksToTheCity_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TracksToTheCity_O01A, (UnityAction) null),
        (ScriptLocalization.TracksToTheCity_O01B, (UnityAction) null)
      }, false);
      yield return (object) toTheCityCutscene.DialogueSingle(ScriptLocalization.TracksToTheCity_D09, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TracksToTheCity_O02, (UnityAction) null)
      }, true);
    }
    toTheCityCutscene.frankieAnim.Play("Quick_Snort");
    yield return (object) new WaitForSeconds(2f);
    yield return (object) toTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.TracksToTheCity_D03, false);
    yield return (object) toTheCityCutscene.DialogueSingle(ScriptLocalization.TracksToTheCity_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TracksToTheCity_O04, (UnityAction) null)
    }, false);
    yield return (object) toTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.TracksToTheCity_D05, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) toTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.TracksToTheCity_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Conductor);
    yield return (object) toTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.TracksToTheCity_D07, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(toTheCityCutscene.\u003CSceneRoutine\u003Eb__3_1), new UnityAction(((Cutscene) toTheCityCutscene).Continue));
    yield return (object) toTheCityCutscene.WaitForContinue();
    toTheCityCutscene.Complete();
  }
}
