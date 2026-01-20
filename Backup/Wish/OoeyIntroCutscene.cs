// Decompiled with JetBrains decompiler
// Type: Wish.OoeyIntroCutscene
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

public class OoeyIntroCutscene : Cutscene
{
  [SerializeField]
  private GameObject OoeySlime;
  [SerializeField]
  private Animator OoeyAnimator;
  [SerializeField]
  private CinematicCamera cinCam1;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToMailBox;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    OoeyIntroCutscene ooeyIntroCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToMailBox[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.gameObject.SetActive(true);
      this.OoeySlime.SetActive(true);
    }), new UnityAction(((Cutscene) ooeyIntroCutscene).Continue));
    yield return (object) ooeyIntroCutscene.WaitForContinue();
    ooeyIntroCutscene.OoeyAnimator.Play("WalkWest");
    ooeyIntroCutscene.OoeySlime.transform.DOLocalMoveX(373.5f, 5f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      this.OoeyAnimator.Play("IdleWest");
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) ooeyIntroCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Ooey_Name);
    yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OoeyIntro_O1, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OoeyIntro_O2A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.OoeyIntro_O2B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) ooeyIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.OoeyIntro_D3, false);
    else
      yield return (object) ooeyIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.OoeyIntro_D4, false);
    yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OoeyIntro_O5, (UnityAction) null)
    }, false);
    yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OoeyIntro_O6, (UnityAction) null)
    }, false);
    yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OoeyIntro_O7A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.OoeyIntro_O7B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_O1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.OoeyIntro_O8, (UnityAction) null)
      }, false);
      yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D9, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.OoeyIntro_O10, (UnityAction) null)
      }, false);
    }
    else
      yield return (object) ooeyIntroCutscene.DialogueSingle(ScriptLocalization.OoeyIntro_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.OoeyIntro_O10, (UnityAction) null)
      }, false);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.OoeySlime.SetActive(false);
    }), new UnityAction(((Cutscene) ooeyIntroCutscene).Continue));
    yield return (object) ooeyIntroCutscene.WaitForContinue();
    Player.Instance.Inventory.AddItem(13078, 1, true);
    ooeyIntroCutscene.Complete();
  }
}
