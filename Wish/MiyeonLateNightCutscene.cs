// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonLateNightCutscene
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

public class MiyeonLateNightCutscene : Cutscene
{
  private NPCAI miyeon;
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
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    MiyeonLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "miyeon", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.miyeon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Miyeon", (Vector3) this.npcPath[0].location);
      this.miyeon.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.miyeon.Bust, lateNightCutscene.miyeon._bustOffset, lateNightCutscene.miyeon.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Miyeon_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Miyeon_O1, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Miyeon_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Miyeon_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Miyeon_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Miyeon_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Miyeon_O3A, (UnityAction) null),
        (ScriptLocalization.LateNight_Miyeon_O3B, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Miyeon_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Miyeon_O4A, (UnityAction) null),
        (ScriptLocalization.LateNight_Miyeon_O4B, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Miyeon_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Miyeon_O5, (UnityAction) null)
    }, false);
    lateNightCutscene.miyeon.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Miyeon_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.miyeon.Bust, lateNightCutscene.miyeon._bustOffset, lateNightCutscene.miyeon.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Miyeon_D7, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Miyeon_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(192.64f, 146.47f), "MiyeonExterior", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.miyeon);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
