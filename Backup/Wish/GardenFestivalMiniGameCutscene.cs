// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalMiniGameCutscene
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

public class GardenFestivalMiniGameCutscene : Cutscene
{
  [SerializeField]
  private GameObject raimiGO;
  [SerializeField]
  private GameObject oldRaimiGO;
  private bool isGameStarted;

  public override void Complete()
  {
    base.Complete();
    if (this.isGameStarted)
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => GardenFestivalPestMiniGame.Instance.SetUpGame()));
    else
      UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    GardenFestivalMiniGameCutscene miniGameCutscene = this;
    Player.Instance.transform.position = new Vector3(201.9167f, 200.7594f);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O1, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O2A, new UnityAction(miniGameCutscene.\u003CSceneRoutine\u003Eb__4_0)),
      (ScriptLocalization.GardenFest_Event_Starting_O2B, new UnityAction(miniGameCutscene.\u003CSceneRoutine\u003Eb__4_1))
    }, false);
  }

  private IEnumerator HearAboutMiniGame()
  {
    GardenFestivalMiniGameCutscene miniGameCutscene = this;
    int response = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O12A, (UnityAction) null),
      (ScriptLocalization.GardenFest_Event_Starting_O12B, (UnityAction) null)
    }, false);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Pinata_O1B, (UnityAction) null)
    }, false);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O5, (UnityAction) null)
    }, false);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O6A, (UnityAction) null),
      (ScriptLocalization.GardenFest_Event_Starting_O6B, (UnityAction) null)
    }, false);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O7, (UnityAction) null)
    }, false);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GardenFest_Event_Starting_O8A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.GardenFest_Event_Starting_O8B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      miniGameCutscene.isGameStarted = true;
      miniGameCutscene.Complete();
    }
    else if (response == 1)
    {
      miniGameCutscene.raimiGO.SetActive(true);
      miniGameCutscene.oldRaimiGO.SetActive(false);
      miniGameCutscene.Complete();
    }
  }

  private IEnumerator SkipHearingAboutTheGame()
  {
    GardenFestivalMiniGameCutscene miniGameCutscene = this;
    int response = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) miniGameCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Info_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Info_O6A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.GardenFest_Event_Starting_O3B, (UnityAction) (() => response = 0))
    }, false);
    if (response == 0)
    {
      miniGameCutscene.StartCoroutine(miniGameCutscene.HearAboutMiniGame());
    }
    else
    {
      miniGameCutscene.isGameStarted = true;
      miniGameCutscene.Complete();
    }
  }
}
