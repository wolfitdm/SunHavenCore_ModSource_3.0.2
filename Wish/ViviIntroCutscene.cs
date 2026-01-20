// Decompiled with JetBrains decompiler
// Type: Wish.ViviIntroCutscene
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

public class ViviIntroCutscene : Cutscene
{
  private NPCAI vivi;
  [SerializeField]
  private GameObject snaccoon;
  [SerializeField]
  private GameObject snaccoonSleepGraphics;
  [SerializeField]
  private GameObject snaccoonAwakeGraphics;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToSnaccoon;
  [SerializeField]
  private List<PathDescription> viviPathToStart;
  [SerializeField]
  private List<PathDescription> viviPathToExit;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.vivi);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedVivi", true);
    NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Vivi");
    realNpc.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
  }

  protected override IEnumerator SceneRoutine()
  {
    ViviIntroCutscene viviIntroCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.vivi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vivi", new Vector3(0.0f, 0.0f, 0.0f));
      this.vivi.FacingDirection = Direction.East;
      Player.Instance.transform.position = (Vector3) this.playerPathToSnaccoon[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam1.gameObject.SetActive(true);
      this.snaccoon.SetActive(true);
    }), new UnityAction(((Cutscene) viviIntroCutscene).Continue));
    yield return (object) viviIntroCutscene.WaitForContinue();
    viviIntroCutscene.vivi.SetLayer(1, true);
    yield return (object) new WaitForSeconds(0.25f);
    viviIntroCutscene.vivi.transform.position = (Vector3) viviIntroCutscene.viviPathToStart[0].location;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) viviIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviIntro_D01, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MuffledVoice);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhosThere, (UnityAction) null),
      (ScriptLocalization.ViviIntro_O02B, (UnityAction) null)
    }, false);
    viviIntroCutscene.vivi.animator.SetBool("StuckCrawl", true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MysteriousAssassin);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O03, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(viviIntroCutscene.vivi.Bust, viviIntroCutscene.vivi.NPCName);
    int response = 0;
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O04A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.ViviIntro_O04B, (UnityAction) (() => response = 1))
    }, false);
    viviIntroCutscene.vivi.animator.SetBool("StuckAngry", true);
    DialogueController.Instance.Emote(EmoteType.Mad);
    if (response == 0)
      yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ViviIntro_O05, (UnityAction) null)
      }, false);
    else
      yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ViviIntro_O06, (UnityAction) null)
      }, false);
    yield return (object) viviIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviIntro_D07, false);
    DialogueController.Instance.Emote(EmoteType.Mad);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O08, (UnityAction) null)
    }, false);
    viviIntroCutscene.vivi.animator.SetBool("StuckAngry", false);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O09A, (UnityAction) null),
      (ScriptLocalization.ViviIntro_O09B, (UnityAction) null)
    }, false);
    Player.Instance.SetFullPath(viviIntroCutscene.playerPathToSnaccoon, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) viviIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O10, (UnityAction) null)
    }, false);
    yield return (object) new WaitForSeconds(0.25f);
    viviIntroCutscene.snaccoonSleepGraphics.gameObject.SetActive(false);
    viviIntroCutscene.snaccoonAwakeGraphics.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.vivi.animator.SetBool("StuckCrawl", false);
      this.vivi.SetLayer(0, true);
      this.snaccoon.SetActive(false);
      this.vivi.transform.position = (Vector3) this.viviPathToExit[0].location;
      Player.Instance.transform.position = new Vector3(149.5f, 96f, 0.0f);
      Player.Instance.facingDirection = Direction.West;
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) viviIntroCutscene).Continue));
    yield return (object) viviIntroCutscene.WaitForContinue();
    yield return (object) viviIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviIntro_D11, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) viviIntroCutscene).Continue));
    yield return (object) viviIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(viviIntroCutscene.vivi.Bust, viviIntroCutscene.vivi.NPCName);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O12A, (UnityAction) null),
      (ScriptLocalization.ViviIntro_O12B, (UnityAction) null)
    }, false);
    yield return (object) viviIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviIntro_D13, true);
    viviIntroCutscene.vivi.SetLayer(2, true);
    viviIntroCutscene.vivi.animator.SetBool("Attack", true);
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) viviIntroCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouAlright, (UnityAction) null),
      (ScriptLocalization.ViviIntro_O13B, (UnityAction) null)
    }, false);
    viviIntroCutscene.vivi.animator.SetBool("Attack", false);
    viviIntroCutscene.vivi.animator.SetBool("Stand", true);
    yield return (object) new WaitForSeconds(3f);
    viviIntroCutscene.vivi.animator.SetBool("Stand", false);
    yield return (object) new WaitForSeconds(0.25f);
    viviIntroCutscene.vivi.SetLayer(0, true);
    DialogueController.Instance.SetDialogueBustVisuals(viviIntroCutscene.vivi.Bust, viviIntroCutscene.vivi.NPCName);
    yield return (object) viviIntroCutscene.DialogueSingle(ScriptLocalization.ViviIntro_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviIntro_O14A, (UnityAction) null),
      (ScriptLocalization.ViviIntro_O14B, (UnityAction) null)
    }, false);
    yield return (object) viviIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviIntro_D15, true);
    viviIntroCutscene.vivi.SetFullPath(viviIntroCutscene.viviPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) viviIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) viviIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviIntro_D16, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam1.gameObject.SetActive(false)), new UnityAction(((Cutscene) viviIntroCutscene).Continue));
    yield return (object) viviIntroCutscene.WaitForContinue();
    viviIntroCutscene.Complete();
  }
}
