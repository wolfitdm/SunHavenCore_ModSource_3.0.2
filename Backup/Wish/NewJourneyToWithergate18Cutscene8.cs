// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate18Cutscene8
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

public class NewJourneyToWithergate18Cutscene8 : Cutscene
{
  private NPCAI _catherineAI;
  [Header("Catherine Paths")]
  [SerializeField]
  private List<PathDescription> _catherinePathExit;
  [Header("Player Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToFog;
  [Header("Game Objects")]
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private GameObject _darkFog;
  [SerializeField]
  private Animator dynusSigil;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate18Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearedDarkSigil", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene8", false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ClearedDarkSigil"))
      this._darkFog.SetActive(false);
    else
      this._darkFog.SetActive(true);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._catherineAI);
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate18Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate19Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearedDarkSigil", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate18Cutscene8 withergate18Cutscene8 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate18Cutscene8).Continue));
    yield return (object) withergate18Cutscene8.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(102.25f, 85.38314f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    withergate18Cutscene8._catherineAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", new Vector3(101.2917f, 98.8771f, 0.0f));
    withergate18Cutscene8._catherineAI.FacingDirection = Direction.North;
    Player.Instance.SetFullPath(withergate18Cutscene8._playerPathToFog, 2f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Catherine);
    DialogueController.Instance.SetDialogueBustVisuals(withergate18Cutscene8._catherineAI.Bust, withergate18Cutscene8._catherineAI.NPCName);
    yield return (object) withergate18Cutscene8.DialogueSingle(ScriptLocalization.NewJourneyToWithergate18_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate18_O1A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate18_O1B, (UnityAction) null)
    }, true);
    withergate18Cutscene8._catherineAI.FacingDirection = Direction.South;
    yield return (object) withergate18Cutscene8.DialogueSingle(ScriptLocalization.NewJourneyToWithergate18_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate18_O2A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate18_O2B, (UnityAction) null)
    }, false);
    withergate18Cutscene8.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    withergate18Cutscene8.cinCamera.cameraSpots[0].zoom = Player.Instance.Camera.orthographicSize;
    withergate18Cutscene8.cinCamera.cameraSpots[1].zoom = Player.Instance.Camera.orthographicSize;
    withergate18Cutscene8.cinCamera.cameraSpots[2].zoom = Player.Instance.Camera.orthographicSize;
    withergate18Cutscene8.cinCamera.cameraSpots[3].location = Player.Instance.CameraController.transform.position;
    withergate18Cutscene8.cinCamera.cameraSpots[3].zoom = Player.Instance.Camera.orthographicSize;
    withergate18Cutscene8.cinCamera.gameObject.SetActive(true);
    withergate18Cutscene8.cinCamera.CameraRoutine(new UnityAction(((Cutscene) withergate18Cutscene8).Continue));
    withergate18Cutscene8._catherineAI.SetLayer(1, true);
    withergate18Cutscene8._catherineAI.animator.SetBool("StartSpell", true);
    yield return (object) new WaitForSeconds(6.5f);
    withergate18Cutscene8._catherineAI.animator.SetBool("SpellFail", true);
    yield return (object) new WaitForSeconds(2f);
    withergate18Cutscene8._catherineAI.animator.SetBool("StartSpell", false);
    withergate18Cutscene8._catherineAI.animator.SetBool("SpellFail", false);
    withergate18Cutscene8._catherineAI.SetLayer(0, true);
    yield return (object) withergate18Cutscene8.WaitForContinue();
    withergate18Cutscene8.cinCamera.gameObject.SetActive(false);
    yield return (object) withergate18Cutscene8.DialogueSingle(ScriptLocalization.NewJourneyToWithergate18_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate18_O3A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate18_O3B, (UnityAction) null)
    }, false);
    yield return (object) withergate18Cutscene8.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate18_D4, true);
    withergate18Cutscene8.cinCamera.gameObject.SetActive(true);
    withergate18Cutscene8.cinCamera.CameraRoutine(new UnityAction(((Cutscene) withergate18Cutscene8).Continue));
    withergate18Cutscene8._catherineAI.SetLayer(1, true);
    withergate18Cutscene8._catherineAI.animator.SetBool("StartSpell", true);
    yield return (object) new WaitForSeconds(6.5f);
    withergate18Cutscene8._catherineAI.animator.SetBool("SpellSuccess", true);
    yield return (object) new WaitForSeconds(2f);
    withergate18Cutscene8._catherineAI.animator.SetBool("StartSpell", false);
    withergate18Cutscene8._catherineAI.animator.SetBool("SpellSuccess", false);
    withergate18Cutscene8._catherineAI.SetLayer(0, true);
    withergate18Cutscene8.dynusSigil.Play("DynusSigil_Fade");
    yield return (object) new WaitForSeconds(1.5f);
    withergate18Cutscene8._darkFog.SetActive(false);
    yield return (object) withergate18Cutscene8.WaitForContinue();
    withergate18Cutscene8.cinCamera.gameObject.SetActive(false);
    yield return (object) withergate18Cutscene8.DialogueSingle(ScriptLocalization.NewJourneyToWithergate18_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate18_O5A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate18_O5B, (UnityAction) null)
    }, false);
    yield return (object) withergate18Cutscene8.DialogueSingle(ScriptLocalization.NewJourneyToWithergate18_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate18_O6A, (UnityAction) null),
      ("I'll be fine.", (UnityAction) null)
    }, false);
    yield return (object) withergate18Cutscene8.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate18_D7, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    withergate18Cutscene8._catherineAI.SetFullPath(withergate18Cutscene8._catherinePathExit, new UnityAction(withergate18Cutscene8.\u003CSceneRoutine\u003Eb__8_1), 0.0f, true);
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    yield return (object) withergate18Cutscene8.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate18_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate18Cutscene8).Continue));
    yield return (object) withergate18Cutscene8.WaitForContinue();
    withergate18Cutscene8.Complete();
  }
}
