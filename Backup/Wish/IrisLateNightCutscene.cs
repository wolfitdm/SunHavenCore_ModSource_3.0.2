// Decompiled with JetBrains decompiler
// Type: Wish.IrisLateNightCutscene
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

public class IrisLateNightCutscene : Cutscene
{
  private NPCAI iris;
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
    IrisLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Iris", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.iris = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Iris", (Vector3) this.npcPath[0].location);
      this.iris.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.iris.Bust, lateNightCutscene.iris.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Iris_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Iris_O1A, (UnityAction) null),
      (ScriptLocalization.LateNight_Iris_O1B, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Iris_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Iris_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Iris_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Iris_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Iris_O3, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Iris_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Iris_O3, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Iris_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Iris_O5A, (UnityAction) null),
      (ScriptLocalization.LateNight_Iris_O5B, (UnityAction) null)
    }, false);
    lateNightCutscene.iris.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Iris_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Iris_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.iris.Bust, lateNightCutscene.iris.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Iris_D8, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Iris_D9, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(273.2917f, 218.5549f), "GrandTreeEntrance1", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.iris);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
