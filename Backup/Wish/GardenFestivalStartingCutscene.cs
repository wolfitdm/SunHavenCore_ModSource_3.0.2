// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalStartingCutscene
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

public class GardenFestivalStartingCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private NPCAI catherine;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    GardenFestivalStartingCutscene startingCutscene = this;
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      Player.Instance.transform.position = new Vector3(205.3333f, 195.6329f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) startingCutscene).Continue));
    yield return (object) startingCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(startingCutscene.catherine.Bust, startingCutscene.catherine.NPCName);
    yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.GardenFest_Welcome_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExcitedGotIt, (UnityAction) (() => response = 1)),
      (ScriptLocalization.GardenFest_Welcome_O1, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.GardenFest_Welcome_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonPerspective1_O05B, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) startingCutscene.DialogueSingle(ScriptLocalization.GardenFest_Welcome_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonPerspective1_O05B, (UnityAction) null)
      }, true);
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Object.Destroy((Object) this.catherine.gameObject);
      GardenFestivalController.Instance.npcsStartingGO.SetActive(true);
      this.cinCamera01.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) startingCutscene).Continue));
    yield return (object) startingCutscene.WaitForContinue();
    startingCutscene.Complete();
  }
}
