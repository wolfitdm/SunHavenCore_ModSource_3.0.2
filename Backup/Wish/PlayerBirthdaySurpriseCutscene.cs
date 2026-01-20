// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdaySurpriseCutscene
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

public class PlayerBirthdaySurpriseCutscene : Cutscene
{
  public NPCAI ronald;
  private NPCAI lucia;
  private NPCAI nathaniel;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PlayerBirthdaySurpriseCutscene surpriseCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(173.9167f, 185.6155f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) surpriseCutscene).Continue));
    yield return (object) surpriseCutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) surpriseCutscene.DialogueSingle(ScriptLocalization.Birthday_Surprise_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Surprise_O1A, (UnityAction) null),
      (ScriptLocalization.Birthday_Surprise_O1B, (UnityAction) null)
    }, false);
    yield return (object) surpriseCutscene.DialogueSingle(ScriptLocalization.Birthday_Surprise_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Surprise_O2, (UnityAction) null)
    }, false);
    yield return (object) surpriseCutscene.DialogueSingle(ScriptLocalization.Birthday_Surprise_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Surprise_O3A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Birthday_Surprise_O3B, (UnityAction) (() => response = 2))
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam1.gameObject.SetActive(true)), new UnityAction(((Cutscene) surpriseCutscene).Continue));
    yield return (object) surpriseCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (response == 1)
      yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D4, true);
    else if (response == 2)
      yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D5, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(271.38f, 325.92f, 0.0f), "BirthdayTavern", onLoad: (UnityAction) (() =>
    {
      this.ronald = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ronald", new Vector3(0.0f, 0.0f, 0.0f), "BirthdayTavern");
      this.ronald.FacingDirection = Direction.South;
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(272.375f, 328.51f, 0.0f), "BirthdayTavern");
      this.lucia.FacingDirection = Direction.South;
      this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", new Vector3(0.0f, 0.0f, 0.0f), "BirthdayTavern");
      this.nathaniel.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) surpriseCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) surpriseCutscene.DialogueSingle(ScriptLocalization.Birthday_Surprise_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AlrightTrailOff, (UnityAction) null),
      (ScriptLocalization.Birthday_Surprise_O6B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) surpriseCutscene).Continue));
    yield return (object) surpriseCutscene.WaitForContinue();
    PlayerBirthdayController.Instance.StartNPCClapping();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Everyone);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D7, false);
    Player.Instance.EmoteSurprised();
    yield return (object) surpriseCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Surprise_O7A, (UnityAction) null),
      (ScriptLocalization.Birthday_Surprise_O7B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(surpriseCutscene.lucia.Bust, surpriseCutscene.lucia._bustOffset, surpriseCutscene.lucia.NPCName);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) surpriseCutscene.DialogueSingle(ScriptLocalization.Birthday_Surprise_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Surprise_O9A, (UnityAction) null),
      (ScriptLocalization.Birthday_Surprise_O9B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(surpriseCutscene.lucia.Bust, surpriseCutscene.lucia._bustOffset, surpriseCutscene.lucia.NPCName);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(surpriseCutscene.nathaniel.Bust, surpriseCutscene.nathaniel._bustOffset, surpriseCutscene.nathaniel.NPCName);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(surpriseCutscene.lucia.Bust, surpriseCutscene.lucia._bustOffset, surpriseCutscene.lucia.NPCName);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(surpriseCutscene.nathaniel.Bust, surpriseCutscene.nathaniel._bustOffset, surpriseCutscene.nathaniel.NPCName);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D13, true);
    Player.Instance.facingDirection = Direction.East;
    surpriseCutscene.cinCam2.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) surpriseCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Surprise_O13, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(surpriseCutscene.lucia.Bust, surpriseCutscene.lucia._bustOffset, surpriseCutscene.lucia.NPCName);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D14, true);
    surpriseCutscene.lucia.SetLayer(1, true);
    surpriseCutscene.lucia.animator.SetBool("GlowSpell", true);
    yield return (object) new WaitForSeconds(0.7f);
    PlayerBirthdayController.Instance.LightCandles();
    yield return (object) new WaitForSeconds(0.7f);
    surpriseCutscene.lucia.animator.SetBool("GlowSpell", false);
    surpriseCutscene.lucia.SetLayer(0, true);
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D15, false);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) surpriseCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Surprise_D16, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam2.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.ronald);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nathaniel);
      PlayerBirthdayController.Instance.npcsSurpriseGO.SetActive(false);
      PlayerBirthdayController.Instance.npcsPreCakeGO.SetActive(true);
    }), new UnityAction(((Cutscene) surpriseCutscene).Continue));
    yield return (object) surpriseCutscene.WaitForContinue();
    surpriseCutscene.Complete();
  }
}
