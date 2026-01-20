// Decompiled with JetBrains decompiler
// Type: Wish.KaiLateNightCutscene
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

public class KaiLateNightCutscene : Cutscene
{
  private NPCAI kai;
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
    KaiLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Kai", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this.npcPath[0].location);
      this.kai.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.kai.Bust, lateNightCutscene.kai.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Kai_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Kai_O1A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Kai_O1B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Kai_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Kai_O2, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Kai_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Kai_O4, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Kai_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Kai_O5A, (UnityAction) null),
      (ScriptLocalization.LateNight_Kai_O5B, (UnityAction) null)
    }, false);
    lateNightCutscene.kai.FacingDirection = Direction.East;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Kai_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Kai_O6, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Kai_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.kai.Bust, lateNightCutscene.kai.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Kai_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Kai_D9, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(72.625f, 197.8131f), "BeachHuntingGround2", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
