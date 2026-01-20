// Decompiled with JetBrains decompiler
// Type: Wish.WesleyLateNightCutscene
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

public class WesleyLateNightCutscene : Cutscene
{
  private NPCAI wesley;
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
    WesleyLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Wesley", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", (Vector3) this.npcPath[0].location);
      this.wesley.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.wesley.Bust, lateNightCutscene.wesley.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Wesley_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Wesley_O1A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Wesley_O1B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Wesley_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Wesley_O2, (UnityAction) null)
      }, false);
    }
    else
    {
      DialogueController.Instance.Emote(EmoteType.Embarrassed);
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Wesley_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Wesley_O3, (UnityAction) null)
      }, false);
    }
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Wesley_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Wesley_O4A, (UnityAction) null),
      (ScriptLocalization.LateNight_Wesley_O4B, (UnityAction) null)
    }, false);
    lateNightCutscene.wesley.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Wesley_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LikeWhat, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Wesley_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.wesley.Bust, lateNightCutscene.wesley.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Wesley_D7, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Wesley_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(270.7083f, 240.5342f), "GrandTreeEntrance1", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wesley);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
