// Decompiled with JetBrains decompiler
// Type: Wish.WornhardtLateCutscene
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

public class WornhardtLateCutscene : Cutscene
{
  private NPCAI wornhardt;
  [SerializeField]
  private CinematicCamera cinCam;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WornhardtLateCutscene wornhardtLateCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(wornhardtLateCutscene.playerPath[0].location, "Wornhardt", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", (Vector3) this.npcPath[0].location);
      this.wornhardt.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) wornhardtLateCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(wornhardtLateCutscene.wornhardt.Bust, wornhardtLateCutscene.wornhardt.NPCName);
    int response = 0;
    yield return (object) wornhardtLateCutscene.DialogueSingle(ScriptLocalization.LateNight_Wornhardt_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Wornhardt_O1A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Wornhardt_O1B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) wornhardtLateCutscene.DialogueSingle(ScriptLocalization.LateNight_Wornhardt_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Wornhardt_O2A, (UnityAction) null),
        (ScriptLocalization.LateNight_Wornhardt_O2B, (UnityAction) null)
      }, false);
    else
      yield return (object) wornhardtLateCutscene.DialogueSingle(ScriptLocalization.LateNight_Wornhardt_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Wornhardt_O2A, (UnityAction) null),
        (ScriptLocalization.LateNight_Wornhardt_O2B, (UnityAction) null)
      }, false);
    yield return (object) wornhardtLateCutscene.DialogueSingle(ScriptLocalization.LateNight_Wornhardt_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Wornhardt_O4A, (UnityAction) null),
      (ScriptLocalization.LateNight_Wornhardt_O4B, (UnityAction) null)
    }, false);
    wornhardtLateCutscene.wornhardt.FacingDirection = Direction.West;
    yield return (object) wornhardtLateCutscene.DialogueSingle(ScriptLocalization.LateNight_Wornhardt_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.What, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) wornhardtLateCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Wornhardt_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(wornhardtLateCutscene.wornhardt.Bust, wornhardtLateCutscene.wornhardt.NPCName);
    yield return (object) wornhardtLateCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Wornhardt_D7, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) wornhardtLateCutscene).Continue));
    yield return (object) wornhardtLateCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) wornhardtLateCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Wornhardt_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(146.4583f, 104.4161f), "BeachTransition", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wornhardt);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) wornhardtLateCutscene.WaitForContinue();
    wornhardtLateCutscene.Complete();
  }
}
