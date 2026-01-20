// Decompiled with JetBrains decompiler
// Type: Wish.ViviAssassinationCutscene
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

public class ViviAssassinationCutscene : Cutscene
{
  private NPCAI vivi;
  [SerializeField]
  private GameObject snaccoon;
  [SerializeField]
  private CinematicCamera cinCam1;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToVivi;
  [SerializeField]
  private List<PathDescription> playerPathToRight;
  [SerializeField]
  private List<PathDescription> playerPathToLeft;
  [SerializeField]
  private List<PathDescription> playerPathToMoreLeft;
  [SerializeField]
  private List<PathDescription> viviPathToPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.vivi);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    ViviAssassinationCutscene assassinationCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.vivi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vivi", (Vector3) this.viviPathToPlayer[0].location);
      this.vivi.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToVivi[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) assassinationCutscene).Continue));
    yield return (object) assassinationCutscene.WaitForContinue();
    Player.Instance.SetFullPath(assassinationCutscene.playerPathToVivi, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) assassinationCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MysteriousVoice);
    int response = 0;
    yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhosThere, (UnityAction) (() => response = 0)),
      (ScriptLocalization.ViviAssassination_O01B, (UnityAction) (() => response = 1))
    }, false);
    DialogueController.Instance.Emote(EmoteType.Mad);
    if (response == 0)
      yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatDoYouWant, (UnityAction) null)
      }, false);
    else
      yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatDoYouWant, (UnityAction) null)
      }, false);
    yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AlrightTrailOff, (UnityAction) null),
      (ScriptLocalization.ViviAssassination_O04B, (UnityAction) null)
    }, false);
    Player.Instance.SetFullPath(assassinationCutscene.playerPathToRight, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) assassinationCutscene.WaitForContinue();
    yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviAssassination_O05A, (UnityAction) null),
      (ScriptLocalization.ViviAssassination_O05B, (UnityAction) null)
    }, false);
    Player.Instance.SetFullPath(assassinationCutscene.playerPathToLeft, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) assassinationCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) assassinationCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviAssassination_O06, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MysteriousVoice);
    yield return (object) assassinationCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviAssassination_D07, false);
    Player.Instance.SetFullPath(assassinationCutscene.playerPathToMoreLeft, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) assassinationCutscene.WaitForContinue();
    yield return (object) assassinationCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviAssassination_D08, false);
    assassinationCutscene.vivi.SetFullPath(assassinationCutscene.viviPathToPlayer, (UnityAction) (() =>
    {
      this.vivi.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) assassinationCutscene.WaitForContinue();
    DialogueController.Instance.Emote(EmoteType.Mad);
    DialogueController.Instance.SetDialogueBustVisuals(assassinationCutscene.vivi.Bust, assassinationCutscene.vivi.NPCName);
    yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviAssassination_O09, (UnityAction) null)
    }, false);
    yield return (object) assassinationCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviAssassination_D10, false);
    assassinationCutscene.vivi.FacingDirection = Direction.South;
    yield return (object) assassinationCutscene.DialogueSingleNoResponse(ScriptLocalization.ViviAssassination_D11, false);
    assassinationCutscene.snaccoon.SetActive(true);
    assassinationCutscene.snaccoon.transform.DOLocalMoveZ(0.0f, 1f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      this.StartCoroutine(this.Shake(2f));
      this.Continue();
    }));
    yield return (object) assassinationCutscene.WaitForContinue();
    yield return (object) assassinationCutscene.DialogueSingle(ScriptLocalization.ViviAssassination_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ViviAssassination_O12, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.Complete();
    }), new UnityAction(((Cutscene) assassinationCutscene).Continue));
    yield return (object) assassinationCutscene.WaitForContinue();
  }

  private IEnumerator Shake(float duration)
  {
    yield return (object) new WaitForSeconds(0.1f);
    Vector3 originalPos = this.cinCam1.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.cinCam1.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    this.cinCam1.transform.position = originalPos;
  }
}
