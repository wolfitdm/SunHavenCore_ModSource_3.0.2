// Decompiled with JetBrains decompiler
// Type: Wish.KaiIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class KaiIntroCutscene : Cutscene
{
  [SerializeField]
  private NPCAI kai;
  [SerializeField]
  private IntroKaiController kaiController;
  [SerializeField]
  private List<PathDescription> _playerPathToKai;
  [SerializeField]
  private List<PathDescription> _kaiPathPathToWater;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private GameObject crab;
  [SerializeField]
  private Animator crabAnim;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
    Player.Instance.QuestList.StartQuest("AStrangerInTown");
  }

  protected override IEnumerator SceneRoutine()
  {
    KaiIntroCutscene kaiIntroCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", new Vector3(0.0f, 0.0f, 0.0f));
      this.kai.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this._playerPathToKai[0].location;
      Player.Instance.facingDirection = Direction.South;
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) kaiIntroCutscene).Continue));
    yield return (object) kaiIntroCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O01, (UnityAction) null)
    }, true);
    kaiIntroCutscene.crabAnim.SetBool("RunAway", true);
    kaiIntroCutscene.crab.transform.DOLocalMoveX(8f, 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) this.crab);
      this.Continue();
    }));
    yield return (object) kaiIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) kaiIntroCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouAlright, (UnityAction) null),
      (ScriptLocalization.KaiIntro_O02B, (UnityAction) null)
    }, false);
    kaiIntroCutscene.kaiController.WakeUp();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Kai);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O03A, (UnityAction) null),
      (ScriptLocalization.KaiIntro_O03B, (UnityAction) null)
    }, false);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O04A, (UnityAction) null),
      (ScriptLocalization.KaiIntro_O04B, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.kaiController.HidePassedOutKai();
      this.kai.transform.position = (Vector3) this._kaiPathPathToWater[0].location;
      this.kai.FacingDirection = Direction.East;
      Player.Instance.transform.position = (Vector3) this._playerPathToKai[1].location;
      Player.Instance.facingDirection = Direction.West;
    }), new UnityAction(((Cutscene) kaiIntroCutscene).Continue));
    yield return (object) kaiIntroCutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(kaiIntroCutscene.kai.Bust, kaiIntroCutscene.kai._bustOffset, kaiIntroCutscene.kai.NPCName);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O05A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.KaiIntro_O05B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiIntro_O08, (UnityAction) null)
      }, false);
    else if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 3)
      yield return (object) kaiIntroCutscene.DialogueSingle(" <sprite=\"race_dialogue_naga_icon\" index=0>   " + ScriptLocalization.KaiIntro_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiIntro_O08, (UnityAction) null)
      }, false);
    else
      yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiIntro_O08, (UnityAction) null)
      }, false);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O9A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.KaiIntro_O9B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiIntro_O11, (UnityAction) null)
      }, false);
    else
      yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiIntro_O11, (UnityAction) null)
      }, false);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O12, (UnityAction) null)
    }, false);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O13, (UnityAction) null)
    }, false);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouOkay, (UnityAction) null)
    }, false);
    yield return (object) kaiIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.KaiIntro_D15, true);
    kaiIntroCutscene.kai.SetFullPath(kaiIntroCutscene._kaiPathPathToWater, (UnityAction) (() =>
    {
      this.kai.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) kaiIntroCutscene.WaitForContinue();
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O16A, (UnityAction) null),
      (ScriptLocalization.KaiIntro_O16B, (UnityAction) null)
    }, false);
    yield return (object) kaiIntroCutscene.DialogueSingle(ScriptLocalization.KaiIntro_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiIntro_O17, (UnityAction) null)
    }, false);
    yield return (object) new WaitForSeconds(0.25f);
    kaiIntroCutscene.kai.SetLayer(1, true);
    kaiIntroCutscene.kai.GetComponentInChildren<MeshGenerator>().SetDefault();
    yield return (object) new WaitForSeconds(0.5f);
    kaiIntroCutscene.kai.animator.SetBool("Dive", true);
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.kai.animator.SetBool("Dive", false);
      this.kai.SetLayer(0, true);
      this.cinCam1.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.Continue();
    }));
    yield return (object) kaiIntroCutscene.WaitForContinue();
    kaiIntroCutscene.Complete();
  }
}
