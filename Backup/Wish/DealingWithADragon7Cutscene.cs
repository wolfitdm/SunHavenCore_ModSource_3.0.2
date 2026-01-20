// Decompiled with JetBrains decompiler
// Type: Wish.DealingWithADragon7Cutscene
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

public class DealingWithADragon7Cutscene : Cutscene
{
  private NPCAI solonAI;
  [SerializeField]
  private List<PathDescription> playerPathToSolon;
  [SerializeField]
  private List<PathDescription> playerPathToHiding;
  [SerializeField]
  private List<PathDescription> playerPathToPanic;
  [SerializeField]
  private List<PathDescription> solonPathToHiding;
  [SerializeField]
  private List<PathDescription> solonPathToDragon1;
  [SerializeField]
  private List<PathDescription> solonPathToDragon2;
  [SerializeField]
  private List<PathDescription> solonPathAwayFromDragon;
  [SerializeField]
  private Animator dragonControllerAnim;
  [SerializeField]
  private Animator dragonAnim;
  [SerializeField]
  private AudioClip sfx_Roar;
  [SerializeField]
  private GameObject trap;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("DealingWithADragon7Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DealingWithADragon7Cutscene), false);
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DealingWithADragon7Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DealingWithADragon7Cutscene adragon7Cutscene = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_0), new UnityAction(((Cutscene) adragon7Cutscene).Continue));
    yield return (object) adragon7Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(adragon7Cutscene.playerPathToSolon, 2.75f, new UnityAction(((Cutscene) adragon7Cutscene).Continue));
    yield return (object) adragon7Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(adragon7Cutscene.solonAI.Bust, adragon7Cutscene.solonAI.NPCName);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O01A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O01B, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O02A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O02B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_1), new UnityAction(((Cutscene) adragon7Cutscene).Continue));
    yield return (object) adragon7Cutscene.WaitForContinue();
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Alright, (UnityAction) null)
    }, true);
    adragon7Cutscene.solonAI._pathMoveSpeed = 3f;
    // ISSUE: reference to a compiler-generated method
    adragon7Cutscene.solonAI.SetFullPath(adragon7Cutscene.solonPathToHiding, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_2), 0.0f, true);
    Player.Instance.SetFullPath(adragon7Cutscene.playerPathToHiding, 3f, (UnityAction) (() => Player.Instance.facingDirection = Direction.East));
    yield return (object) adragon7Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    AudioManager.Instance.PlayOneShot(adragon7Cutscene.sfx_Roar, Player.Instance.transform.position, 0.5f);
    yield return (object) new WaitForSeconds(0.5f);
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 3)
      yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DealingWithADragon7_O04A, (UnityAction) null),
        (" <sprite=\"race_dialogue_naga_icon\" index=0>   " + ScriptLocalization.DealingWithADragon7_O04B, (UnityAction) null)
      }, true);
    else
      yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DealingWithADragon7_O04A, (UnityAction) null),
        (ScriptLocalization.DealingWithADragon7_O04C, (UnityAction) null)
      }, true);
    adragon7Cutscene.dragonControllerAnim.Play("FlyToTrap");
    yield return (object) new WaitForSeconds(5f);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O05A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O05B, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O06, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    adragon7Cutscene.solonAI.SetFullPath(adragon7Cutscene.solonPathToDragon1, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_4), 0.0f, true);
    yield return (object) adragon7Cutscene.WaitForContinue();
    adragon7Cutscene.solonAI.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D07, false);
    adragon7Cutscene.solonAI.SetLayer(1, true);
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(adragon7Cutscene.solonAI.Bust, adragon7Cutscene.solonAI.NPCName);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O09, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D10, new List<(string, UnityAction)>()
    {
      ("...", (UnityAction) null)
    }, true);
    adragon7Cutscene.solonAI.animator.SetBool("TurkeyLegEnd", true);
    yield return (object) new WaitForSeconds(0.4f);
    adragon7Cutscene.solonAI.animator.SetBool("TurkeyLegEnd", false);
    yield return (object) new WaitForSeconds(0.1f);
    // ISSUE: reference to a compiler-generated method
    adragon7Cutscene.solonAI.SetFullPath(adragon7Cutscene.solonPathToDragon2, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_5), 0.0f, true);
    yield return (object) adragon7Cutscene.WaitForContinue();
    adragon7Cutscene.solonAI.FacingDirection = Direction.East;
    Player.Instance.SetFullPath(adragon7Cutscene.playerPathToPanic, 5f);
    Player.Instance.facingDirection = Direction.East;
    adragon7Cutscene.dragonControllerAnim.Play("FaceSolon");
    adragon7Cutscene.solonAI.SetLayer(1, true);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O11, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O12, (UnityAction) null)
    }, false);
    adragon7Cutscene.solonAI.FacingDirection = Direction.West;
    adragon7Cutscene.solonAI.animator.SetBool("TurkeyLegEnd", true);
    yield return (object) new WaitForSeconds(0.4f);
    adragon7Cutscene.solonAI.animator.SetBool("TurkeyLegEnd", false);
    adragon7Cutscene.solonAI.SetLayer(0, true);
    yield return (object) adragon7Cutscene.DialogueSingleWithResponse(ScriptLocalization.WhyNotExcited, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O13A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O13B, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O13C, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.DealingWithADragon7_D14,
      ScriptLocalization.DealingWithADragon7_D15,
      ScriptLocalization.DealingWithADragon7_D16
    }, true);
    adragon7Cutscene.solonAI.FacingDirection = Direction.East;
    adragon7Cutscene.dragonAnim.Play("BabyDragon_PleadingStart");
    yield return (object) new WaitForSeconds(2.2f);
    adragon7Cutscene.dragonControllerAnim.Play("TowardsSolon1");
    // ISSUE: reference to a compiler-generated method
    adragon7Cutscene.solonAI.SetFullPath(adragon7Cutscene.solonPathAwayFromDragon, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_6), 0.0f, true);
    yield return (object) adragon7Cutscene.WaitForContinue();
    adragon7Cutscene.solonAI.FacingDirection = Direction.East;
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D17, false);
    adragon7Cutscene.dragonControllerAnim.Play("TowardsSolon2");
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D18, false);
    adragon7Cutscene.dragonControllerAnim.Play("TowardsSolon3");
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D19, false);
    adragon7Cutscene.dragonControllerAnim.Play("TowardsSolon4");
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D20, false);
    adragon7Cutscene.dragonAnim.Play("BabyDragon_PleadingStart");
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D21, false);
    adragon7Cutscene.solonAI.FacingDirection = Direction.West;
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O22A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O22B, (UnityAction) null)
    }, false);
    adragon7Cutscene.solonAI.FacingDirection = Direction.East;
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O23A, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingle("...[]...", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O23B, (UnityAction) null)
    }, false);
    adragon7Cutscene.solonAI.FacingDirection = Direction.West;
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D24, false);
    adragon7Cutscene.dragonControllerAnim.Play("TowardsSolon4");
    adragon7Cutscene.solonAI.FacingDirection = Direction.East;
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D25, true);
    adragon7Cutscene.dragonAnim.Play("BabyDragon_SitPleadingStart");
    yield return (object) new WaitForSeconds(2.2f);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O26, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O27, (UnityAction) null)
    }, false);
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D28, true);
    adragon7Cutscene.dragonAnim.Play("BabyDragon_Happy");
    Player.Instance.Emote((byte) 2);
    yield return (object) new WaitForSeconds(1f);
    adragon7Cutscene.solonAI.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) adragon7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon7_D29, true);
    adragon7Cutscene.dragonControllerAnim.Play("TowardsSolon5");
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) adragon7Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon7_D30, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O30A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon7_O30B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(adragon7Cutscene.\u003CSceneRoutine\u003Eb__14_7), new UnityAction(((Cutscene) adragon7Cutscene).Continue));
    yield return (object) adragon7Cutscene.WaitForContinue();
    adragon7Cutscene.Complete();
  }
}
