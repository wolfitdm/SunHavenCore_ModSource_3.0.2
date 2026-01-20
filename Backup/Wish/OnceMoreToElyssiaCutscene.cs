// Decompiled with JetBrains decompiler
// Type: Wish.OnceMoreToElyssiaCutscene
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

public class OnceMoreToElyssiaCutscene : Cutscene
{
  [SerializeField]
  private GCDockDistrictQuestManager questManager;
  private NPCAI thorian;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private GameObject startDashFX;
  [SerializeField]
  private GameObject endDashFX;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("OnceMoreToElyssiaQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    OnceMoreToElyssiaCutscene toElyssiaCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 40f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", new Vector3(791.4584f, 208.7144f, 0.0f));
      this.thorian.FacingDirection = Direction.East;
      Player.Instance.Transform.position = new Vector3(795.5417f, 208.7144f, 0.0f);
      Player.Instance.facingDirection = Direction.West;
      this.fadeCam.SetActive(true);
    }), new UnityAction(((Cutscene) toElyssiaCutscene).Continue));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.05f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 40f, (UnityAction) (() =>
    {
      this.fadeCam.SetActive(false);
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) toElyssiaCutscene).Continue));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.thorian.Bust, toElyssiaCutscene.thorian.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OnceMoreToElyssia_O01a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.OnceMoreToElyssia_O01b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatIsIt, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatIsIt, (UnityAction) null)
      }, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OnceMoreToElyssia_O04, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.OnceMoreToElyssia_D05, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OnceMoreToElyssia_O06a, (UnityAction) null),
      (ScriptLocalization.OnceMoreToElyssia_O06b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.thorian.Bust, toElyssiaCutscene.thorian.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OnceMoreToElyssia_O07, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.OnceMoreToElyssia_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OnceMoreToElyssia_O08a, (UnityAction) null),
      (ScriptLocalization.OnceMoreToElyssia_O08b, (UnityAction) null)
    }, false);
    toElyssiaCutscene.thorian.FacingDirection = Direction.West;
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.OnceMoreToElyssia_D09, false);
    toElyssiaCutscene.thorian.SetAnimationStatePermanent(8, Direction.West);
    yield return (object) new WaitForSeconds(0.45f);
    toElyssiaCutscene.startDashFX.SetActive(true);
    toElyssiaCutscene.thorian.gameObject.transform.DOMove(new Vector3(786.8984f, 208.7144f, 0.0f), 0.2f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      this.thorian.gameObject.SetActive(false);
      this.endDashFX.SetActive(true);
      this.Continue();
    }));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.OnceMoreToElyssia_D10, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.questManager.ToggleElyssiaMyraidGroup(true);
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    toElyssiaCutscene.Complete();
  }
}
