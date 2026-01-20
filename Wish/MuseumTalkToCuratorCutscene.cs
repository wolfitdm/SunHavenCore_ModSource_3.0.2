// Decompiled with JetBrains decompiler
// Type: Wish.MuseumTalkToCuratorCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MuseumTalkToCuratorCutscene : Cutscene
{
  [SerializeField]
  private NPCAI covington;
  [SerializeField]
  private TextAsset postTalkedTo;
  [SerializeField]
  private DialogueDataType newPostTalkedTo;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MuseumTalkToCuratorCutscene toCuratorCutscene = this;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Covington);
    yield return (object) toCuratorCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumTalkToCurator_D01, false);
    toCuratorCutscene.covington.FacingDirection = Direction.North;
    yield return (object) toCuratorCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumTalkToCurator_D02, false);
    toCuratorCutscene.covington.FacingDirection = Direction.South;
    yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NeedAnyHelp, (UnityAction) null)
    }, false);
    int temp = 0;
    yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumTalkToCurator_O04A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.MuseumTalkToCurator_O04B, (UnityAction) (() => temp = 1))
    }, false);
    if (temp == 0)
      yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LetsDoIt, (UnityAction) null)
      }, false);
    else
      yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MuseumTalkToCurator_O06, (UnityAction) null)
      }, false);
    yield return (object) toCuratorCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumTalkToCurator_D07, false);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumTalkToCurator_O08A, (UnityAction) (() => { })),
      (ScriptLocalization.MuseumTalkToCurator_O08B, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Covington);
    yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumTalkToCurator_O09, (UnityAction) (() => { }))
    }, false);
    yield return (object) toCuratorCutscene.DialogueSingle(ScriptLocalization.MuseumTalkToCurator_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumTalkToCurator_O10A, (UnityAction) null),
      (ScriptLocalization.MuseumTalkToCurator_O10B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => { }), new UnityAction(((Cutscene) toCuratorCutscene).Continue));
    yield return (object) toCuratorCutscene.WaitForContinue();
    toCuratorCutscene.covington._currentCycle = toCuratorCutscene.newPostTalkedTo;
    toCuratorCutscene.Complete();
  }
}
