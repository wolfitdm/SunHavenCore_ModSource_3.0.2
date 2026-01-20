// Decompiled with JetBrains decompiler
// Type: Wish.MushroomFestivalStartingCutscene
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

public class MushroomFestivalStartingCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => MushroomFestivalMiniGame.Instance.StartGame()));
  }

  protected override IEnumerator SceneRoutine()
  {
    MushroomFestivalStartingCutscene startingCutscene = this;
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
    yield return (object) startingCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_PreEvent_Cordi_R1, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 120f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      MushroomFestivalMiniGame.Instance.SetUpGame();
      MushroomFestivalController.Instance.npcsGroupedGO.SetActive(true);
      MushroomFestivalController.Instance.npcsScatteredPreEventGO.SetActive(false);
      Player.Instance.transform.position = new Vector3(439.2083f, 159.9829f);
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) startingCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) startingCutscene).Continue));
    yield return (object) startingCutscene.WaitForContinue();
    yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.MushroomFest_Event_Starting_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MushroomFest_Event_Starting_O1A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.MushroomFest_Event_Starting_O1B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.MushroomFest_Event_Starting_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MushroomFest_Event_Starting_O1, (UnityAction) null)
      }, false);
    else if (response == 2)
    {
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.MushroomFest_Event_Starting_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MushroomFest_Event_Starting_O3A, (UnityAction) null),
        (ScriptLocalization.MushroomFest_Event_Starting_O3B, (UnityAction) (() => response = 3))
      }, false);
      if (response == 3)
      {
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
        yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.MushroomFest_Event_Starting_D2, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.MushroomFest_Event_Starting_O1, (UnityAction) null)
        }, false);
      }
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      MushroomFestivalController.Instance.cameraZoom.SetActive(true);
      foreach (NPCAI merchant in MushroomFestivalController.Instance.merchants)
        merchant.canInteract = false;
      MushroomFestivalController.Instance.npcsGroupedGO.SetActive(false);
      MushroomFestivalController.Instance.npcsScatteredEventGO.SetActive(true);
      Player.Instance.transform.position = new Vector3(438.5417f, 181.8443f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) startingCutscene).Continue));
    yield return (object) startingCutscene.WaitForContinue();
    startingCutscene.Complete();
  }
}
