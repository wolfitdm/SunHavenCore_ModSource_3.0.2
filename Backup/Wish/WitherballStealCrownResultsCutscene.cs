// Decompiled with JetBrains decompiler
// Type: Wish.WitherballStealCrownResultsCutscene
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

public class WitherballStealCrownResultsCutscene : Cutscene
{
  [SerializeField]
  private NPCAI darius;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private GameObject darius_caught;
  [SerializeField]
  private GameObject xyla_caught;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    WitherballController.Instance.SetUpDanceCutscene();
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballStealCrownResultsCutscene crownResultsCutscene = this;
    WitherballController.Instance.SetPostEventOLs();
    DialogueController.Instance.ResetDialogue();
    yield return (object) new WaitForSeconds(0.25f);
    if (WitherballStealCrownController.Instance.StoleCrown)
    {
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D1, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
      yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D2, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_1), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
      yield return (object) crownResultsCutscene.DialogueSingle(ScriptLocalization.Witherball_Results_Cutscene_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.CliveBrokenTaxi3_O06A, (UnityAction) null)
      }, false);
      Player.Instance.Inventory.AddItem(62126, 1, true);
    }
    else if (WitherballStealCrownController.Instance.CaughtByDarius)
    {
      crownResultsCutscene.darius.EmoteSurprised();
      Player.Instance.EmoteSurprised();
      yield return (object) new WaitForSeconds(1.75f);
      DialogueController.Instance.SetDialogueBustVisuals(crownResultsCutscene.darius.Bust, crownResultsCutscene.darius.NPCName, isWitherballBust: true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_2), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
      if (WitherballController.Instance.MarriedToDarius)
        yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D5, false);
      else
        yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D4, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_3), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D8, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_4), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
    }
    else if (WitherballStealCrownController.Instance.CaughtByXyla)
    {
      crownResultsCutscene.xyla.EmoteSurprised();
      Player.Instance.EmoteSurprised();
      yield return (object) new WaitForSeconds(1.75f);
      DialogueController.Instance.SetDialogueBustVisuals(crownResultsCutscene.xyla.Bust, crownResultsCutscene.xyla.NPCName, isWitherballBust: true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_5), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
      if (WitherballController.Instance.MarriedToXyla)
        yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D7, false);
      else
        yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D6, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_6), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) crownResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Results_Cutscene_D8, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(crownResultsCutscene.\u003CSceneRoutine\u003Eb__6_7), new UnityAction(((Cutscene) crownResultsCutscene).Continue));
      yield return (object) crownResultsCutscene.WaitForContinue();
    }
    crownResultsCutscene.Complete();
  }
}
