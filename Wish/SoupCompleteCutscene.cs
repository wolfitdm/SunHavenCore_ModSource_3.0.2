// Decompiled with JetBrains decompiler
// Type: Wish.SoupCompleteCutscene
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

public class SoupCompleteCutscene : Cutscene
{
  [SerializeField]
  private PathDescription _bernardPath;
  private NPCAI bernardAI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("HolidaySoup");
  }

  protected override IEnumerator SceneRoutine()
  {
    SoupCompleteCutscene completeCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(completeCutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) completeCutscene).Continue));
    yield return (object) completeCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) completeCutscene.DialogueSingle(ScriptLocalization.WinterFest_SoupComplete_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_SoupComplete_O1A, (UnityAction) (() => { })),
      (ScriptLocalization.WinterFest_SoupComplete_O1B, (UnityAction) (() => { }))
    }, false);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Bernard")), new UnityAction(((Cutscene) completeCutscene).Continue));
    yield return (object) completeCutscene.WaitForContinue();
    completeCutscene.Complete();
  }
}
