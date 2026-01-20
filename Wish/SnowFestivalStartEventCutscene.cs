// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalStartEventCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SnowFestivalStartEventCutscene : Cutscene
{
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI darius;
  [SerializeField]
  private GameObject bernardGO;
  [SerializeField]
  private GameObject cinCamera01;
  [SerializeField]
  private GameObject cinCamera02;
  private bool readRulesAgain;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DOVirtual.DelayedCall(1f, (TweenCallback) (() => SnowFestivalSnowballFight.Instance.StartSnowballFight()));
  }

  protected override IEnumerator SceneRoutine()
  {
    SnowFestivalStartEventCutscene startEventCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(startEventCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) startEventCutscene).Continue));
    yield return (object) startEventCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Starting_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.lucia.Bust, startEventCutscene.lucia.NPCName);
    yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Starting_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.darius.Bust, startEventCutscene.darius.NPCName);
    yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Starting_D4, false);
    startEventCutscene.StartCoroutine(startEventCutscene.PickATeam());
  }

  private IEnumerator PickATeam()
  {
    SnowFestivalStartEventCutscene startEventCutscene = this;
    int response = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.SnowFest_Event_Starting_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnowFest_Event_Starting_O5A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.SnowFest_Event_Starting_O5B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      SnowFestivalController.Instance.IsOnLuciaTeam = true;
      DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.lucia.Bust, startEventCutscene.lucia.NPCName);
      yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Starting_D6, false);
      startEventCutscene.StartCoroutine(startEventCutscene.StartGame());
    }
    else if (response == 2)
    {
      SnowFestivalController.Instance.IsOnDariusTeam = true;
      DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.darius.Bust, startEventCutscene.darius.NPCName);
      yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Starting_D7, false);
      startEventCutscene.StartCoroutine(startEventCutscene.StartGame());
    }
  }

  private IEnumerator StartGame()
  {
    SnowFestivalStartEventCutscene startEventCutscene = this;
    int response = 0;
    if (!startEventCutscene.readRulesAgain)
    {
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        SnowFestivalController.Instance.npcsGroupedGO.SetActive(false);
        this.bernardGO.SetActive(true);
        if (SnowFestivalController.Instance.IsOnLuciaTeam)
        {
          Player.Instance.transform.position = new Vector3(217.9583f, 673.9906f);
          Player.Instance.facingDirection = Direction.South;
        }
        else
        {
          Player.Instance.transform.position = new Vector3(196.18f, 654.66f);
          Player.Instance.facingDirection = Direction.North;
        }
        SnowFestivalSnowballFight.Instance.StartMiniGameMusic();
        this.cinCamera01.gameObject.SetActive(false);
        this.cinCamera02.gameObject.SetActive(true);
      }), new UnityAction(((Cutscene) startEventCutscene).Continue));
      yield return (object) startEventCutscene.WaitForContinue();
    }
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.SnowFest_Event_Starting_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnowFest_Event_Starting_O10A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.SnowFest_Event_Starting_O10B, (UnityAction) (() =>
      {
        this.readRulesAgain = true;
        this.StartCoroutine(this.StartGame());
      }))
    }, false);
    if (response == 1)
    {
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        this.bernardGO.SetActive(false);
        this.Complete();
      }), new UnityAction(((Cutscene) startEventCutscene).Continue));
      yield return (object) startEventCutscene.WaitForContinue();
    }
  }
}
