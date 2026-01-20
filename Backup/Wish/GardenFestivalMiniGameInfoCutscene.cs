// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalMiniGameInfoCutscene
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

public class GardenFestivalMiniGameInfoCutscene : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    GardenFestivalMiniGameInfoCutscene gameInfoCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 120f, new UnityAction(gameInfoCutscene.\u003CSceneRoutine\u003Eb__1_0));
    yield return (object) gameInfoCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) gameInfoCutscene).Continue));
    yield return (object) gameInfoCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) gameInfoCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Starting_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ImReady, (UnityAction) (() => { }))
    }, false);
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => GardenFestivalPestMiniGame.Instance.StartGame()), new UnityAction(((Cutscene) gameInfoCutscene).Continue));
    yield return (object) gameInfoCutscene.WaitForContinue();
    gameInfoCutscene.Complete();
  }
}
