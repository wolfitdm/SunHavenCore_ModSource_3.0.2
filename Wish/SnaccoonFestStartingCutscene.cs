// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonFestStartingCutscene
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

public class SnaccoonFestStartingCutscene : Cutscene
{
  [SerializeField]
  private GameObject gorwinGO;
  [SerializeField]
  private GameObject oldGorwinGO;
  private bool isGameStarted;

  public override void Complete()
  {
    base.Complete();
    if (this.isGameStarted)
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => SnaccoonFestController.Instance.SetUpMiniGame()));
    else
      UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    SnaccoonFestStartingCutscene startingCutscene = this;
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(237.3333f, 331.4563f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) startingCutscene).Continue));
    yield return (object) startingCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.SnaccoonFest_Event_Starting_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnaccoonFest_Event_Starting_R1a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.NotYet, (UnityAction) (() => this.StartCoroutine(this.ComeBackLater())))
    }, false);
    if (response == 1)
      yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.SnaccoonFest_Event_Starting_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.SnaccoonFest_Event_Starting_R2, (UnityAction) (() => this.StartCoroutine(this.StartMiniGame()))),
        (ScriptLocalization.ImNotReadyYet, (UnityAction) (() => this.StartCoroutine(this.ComeBackLater())))
      }, false);
  }

  private IEnumerator StartMiniGame()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SnaccoonFestStartingCutscene startingCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      startingCutscene.isGameStarted = true;
      startingCutscene.gorwinGO.transform.localPosition = startingCutscene.oldGorwinGO.transform.localPosition;
      startingCutscene.oldGorwinGO.SetActive(false);
      startingCutscene.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) startingCutscene.DialogueSingleNoResponse(ScriptLocalization.SnaccoonFest_Event_Starting_D4, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator ComeBackLater()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SnaccoonFestStartingCutscene startingCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      startingCutscene.isGameStarted = false;
      startingCutscene.gorwinGO.transform.localPosition = startingCutscene.oldGorwinGO.transform.localPosition;
      startingCutscene.oldGorwinGO.SetActive(false);
      startingCutscene.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) startingCutscene.DialogueSingleNoResponse(ScriptLocalization.SnaccoonFest_Event_Starting_D3, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
