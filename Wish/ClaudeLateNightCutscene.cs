// Decompiled with JetBrains decompiler
// Type: Wish.ClaudeLateNightCutscene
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

public class ClaudeLateNightCutscene : Cutscene
{
  private NPCAI claude;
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
    ClaudeLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Claude", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.claude = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Claude", (Vector3) this.npcPath[0].location);
      this.claude.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.claude.Bust, lateNightCutscene.claude.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Claude_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Claude_O1, (UnityAction) (() => { }))
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Claude_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Claude_O2A, (UnityAction) null),
      (ScriptLocalization.LateNight_Claude_O2B, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Claude_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Claude_O3A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Claude_O3B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Claude_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Claude_O4A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.LateNight_Claude_O4B, (UnityAction) (() => response = 1))
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Claude_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Claude_O4A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.LateNight_Claude_O4B, (UnityAction) (() => response = 1))
      }, false);
    lateNightCutscene.claude.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Claude_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.What, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Claude_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.claude.Bust, lateNightCutscene.claude.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Claude_D8, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Claude_D9, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(229.4167f, 337.8203f), "WheatFieldRevamp", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.claude);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
