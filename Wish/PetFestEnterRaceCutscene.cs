// Decompiled with JetBrains decompiler
// Type: Wish.PetFestEnterRaceCutscene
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

public class PetFestEnterRaceCutscene : Cutscene
{
  [SerializeField]
  private GameObject bernardGO;
  [SerializeField]
  private GameObject oldBernardGO;
  private bool isGameStarted;

  public override void Complete()
  {
    base.Complete();
    if (this.isGameStarted)
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PetFestController.Instance.PetFestPickEggCutscene.Begin()));
    else
      UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    PetFestEnterRaceCutscene enterRaceCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    Player.Instance.transform.position = new Vector3(191.3333f, 426.0908f);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) enterRaceCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Info_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Info_O1A, new UnityAction(enterRaceCutscene.\u003CSceneRoutine\u003Eb__4_0)),
      (ScriptLocalization.PetFest_Event_Info_O1B, new UnityAction(enterRaceCutscene.\u003CSceneRoutine\u003Eb__4_1))
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator HearAboutMiniGame()
  {
    PetFestEnterRaceCutscene enterRaceCutscene = this;
    int response = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) enterRaceCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Info_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Info_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.PetFest_Event_Info_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) enterRaceCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Info_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PetFest_Event_Info_O3, (UnityAction) (() => response = 2)),
        (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response = 3))
      }, false);
    else if (response == 1)
      enterRaceCutscene.StartCoroutine(enterRaceCutscene.HearAboutMiniGame());
    if (response == 2)
    {
      enterRaceCutscene.isGameStarted = true;
      enterRaceCutscene.Complete();
    }
    else if (response == 3)
    {
      enterRaceCutscene.bernardGO.SetActive(true);
      enterRaceCutscene.oldBernardGO.SetActive(false);
      enterRaceCutscene.Complete();
    }
  }

  private IEnumerator SkipHearingAboutTheGame()
  {
    PetFestEnterRaceCutscene enterRaceCutscene = this;
    int response = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) enterRaceCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Info_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Info_O6A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.PetFest_Event_Info_O6B, (UnityAction) (() => response = 0))
    }, false);
    if (response == 0)
    {
      enterRaceCutscene.StartCoroutine(enterRaceCutscene.HearAboutMiniGame());
    }
    else
    {
      enterRaceCutscene.isGameStarted = true;
      enterRaceCutscene.Complete();
    }
  }
}
