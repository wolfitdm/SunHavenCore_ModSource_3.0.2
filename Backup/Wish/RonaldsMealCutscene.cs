// Decompiled with JetBrains decompiler
// Type: Wish.RonaldsMealCutscene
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

public class RonaldsMealCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private PathDescription playerPath;

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    Player.Instance.QuestList.CompleteQuest("DinnerOnRonaldQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RonaldsMealCutscene ronaldsMealCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) ronaldsMealCutscene).Continue));
    yield return (object) ronaldsMealCutscene.WaitForContinue();
    UIHandler.Instance.HideAllUI();
    Player.Instance.facingDirection = Direction.North;
    Player.Instance.SetPosition((Vector3) ronaldsMealCutscene.playerPath.location);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) ronaldsMealCutscene.DialogueTreeNormal(ScriptLocalization.RonaldsMeal_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RonaldsMeal_O01, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.RonaldsMeal_D02
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.RonaldsMeal_O02A, (UnityAction) null),
        (ScriptLocalization.RonaldsMeal_O02B, (UnityAction) null)
      }
    }, false);
    yield return (object) ronaldsMealCutscene.DialogueSingleWithResponse(ScriptLocalization.RonaldsMeal_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RonaldsMeal_O03A, (UnityAction) null),
      (ScriptLocalization.RonaldsMeal_O03B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.RonaldsMeal_D04,
      ScriptLocalization.RonaldsMeal_D05
    }, true);
    yield return (object) new WaitForSeconds(0.75f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, new UnityAction(((Cutscene) ronaldsMealCutscene).Continue));
    yield return (object) ronaldsMealCutscene.WaitForContinue();
    ronaldsMealCutscene.cinCamera.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) ronaldsMealCutscene.DialogueSingleNoResponse(ScriptLocalization.RonaldsMeal_D06, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, new UnityAction(((Cutscene) ronaldsMealCutscene).Continue));
    yield return (object) ronaldsMealCutscene.WaitForContinue();
    ronaldsMealCutscene.cinCamera.gameObject.SetActive(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) ronaldsMealCutscene.DialogueTreeNormal(ScriptLocalization.RonaldsMeal_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RonaldsMeal_O07A, (UnityAction) null),
      (ScriptLocalization.RonaldsMeal_O07B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.RonaldsMeal_D08,
      ScriptLocalization.RonaldsMeal_D08
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.RonaldsMeal_O08A, (UnityAction) null),
        (ScriptLocalization.RonaldsMeal_O08B, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.RonaldsMeal_O08A, (UnityAction) null),
        (ScriptLocalization.RonaldsMeal_O08B, (UnityAction) null)
      }
    }, true);
    ronaldsMealCutscene.Complete();
  }
}
