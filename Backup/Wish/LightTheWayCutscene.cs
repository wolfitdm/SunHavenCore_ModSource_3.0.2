// Decompiled with JetBrains decompiler
// Type: Wish.LightTheWayCutscene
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

public class LightTheWayCutscene : Cutscene
{
  [SerializeField]
  private NPCAI conductor;
  [SerializeField]
  private GameObject giantLantern;
  [SerializeField]
  private GameObject giantLanternFlame;
  [SerializeField]
  private Animator trainAnim;
  [SerializeField]
  private GameObject fadeCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("LightTheWayQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    LightTheWayCutscene lightTheWayCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Player.Instance.Transform.position = new Vector3(107.4583f, 131.92f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) lightTheWayCutscene).Continue));
    yield return (object) lightTheWayCutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Conductor);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O01, (UnityAction) null)
    }, false);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O02A, (UnityAction) null),
      (ScriptLocalization.LightTheWay_O02B, (UnityAction) null)
    }, false);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O03A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.LightTheWay_O03B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LetsDoIt, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LetsDoIt, (UnityAction) null)
      }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.giantLantern.SetActive(true);
      this.giantLanternFlame.SetActive(false);
      this.trainAnim.Play("dragon_train_centertrack");
      Player.Instance.transform.position = new Vector3(111.63f, 129.46f, 0.0f);
      this.conductor.transform.position = new Vector3(109.5f, 129.46f, 0.0f);
      this.conductor.FacingDirection = Direction.North;
      this.fadeCam.SetActive(true);
    }), new UnityAction(((Cutscene) lightTheWayCutscene).Continue));
    yield return (object) lightTheWayCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O06, (UnityAction) null)
    }, false);
    yield return (object) lightTheWayCutscene.DialogueSingleNoResponse(ScriptLocalization.LightTheWay_D07, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.fadeCam.SetActive(false)), new UnityAction(((Cutscene) lightTheWayCutscene).Continue));
    yield return (object) lightTheWayCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O08, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Conductor);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O09, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.trainAnim.Play("dragon_train_idle");
      Player.Instance.transform.position = new Vector3(107.4583f, 131.92f, 0.0f);
      this.conductor.transform.position = new Vector3(107.4583f, 134.1146f, 0.0f);
      this.conductor.FacingDirection = Direction.South;
    }), new UnityAction(((Cutscene) lightTheWayCutscene).Continue));
    yield return (object) lightTheWayCutscene.WaitForContinue();
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O10A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.LightTheWay_O10B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) lightTheWayCutscene.DialogueSingleNoResponse(ScriptLocalization.LightTheWay_D11, false);
    else if (response == 2)
      yield return (object) lightTheWayCutscene.DialogueSingleNoResponse(ScriptLocalization.LightTheWay_D12, false);
    yield return (object) lightTheWayCutscene.DialogueSingle(ScriptLocalization.LightTheWay_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LightTheWay_O13, (UnityAction) null)
    }, false);
    yield return (object) lightTheWayCutscene.DialogueSingleNoResponse(ScriptLocalization.LightTheWay_D14, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lightTheWayCutscene.DialogueSingleNoResponse(ScriptLocalization.LightTheWay_D15, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => { }), new UnityAction(((Cutscene) lightTheWayCutscene).Continue));
    yield return (object) lightTheWayCutscene.WaitForContinue();
    lightTheWayCutscene.Complete();
  }
}
