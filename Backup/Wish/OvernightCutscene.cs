// Decompiled with JetBrains decompiler
// Type: Wish.OvernightCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class OvernightCutscene : Cutscene
{
  private string currentScene;
  private Vector2 currentPosition;

  public override IEnumerator BeginRoutine()
  {
    OvernightCutscene overnightCutscene = this;
    if (!Cutscene.Active)
    {
      yield return (object) null;
      Cutscene.Active = true;
      Player.Instance?.UnMount();
      overnightCutscene.transform.SetParent((Transform) null);
      DialogueController.Instance?.CancelDialogue(false);
      UIHandler.Instance?.HideAllUI(gameManagerUI: overnightCutscene.hideTimeUI);
      yield return (object) overnightCutscene.SceneRoutine();
    }
  }

  public override void Complete()
  {
    this.ExitCutscene();
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
  }

  protected override IEnumerator SceneRoutine()
  {
    OvernightCutscene overnightCutscene = this;
    UIHandler.Instance.HideAllUI();
    UIHandler.Instance.CloseInventory();
    overnightCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    overnightCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.ResetDialogue();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(356.4167f, 124.2151f, 0.0f), "2playerfarm", new UnityAction(overnightCutscene.\u003CSceneRoutine\u003Eb__4_0), (UnityAction) (() =>
    {
      SingletonBehaviour<DayCycle>.Instance.OverrideLightSettings = true;
      SingletonBehaviour<DayCycle>.Instance.OverrideColor = new Color(0.3647059f, 0.521568656f, 1f, 1f);
      SingletonBehaviour<DayCycle>.Instance.OverrideIntensity = 0.45f;
    }), new UnityAction(overnightCutscene.\u003CSceneRoutine\u003Eb__4_2), SceneFadeType.None);
    yield return (object) overnightCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) overnightCutscene.OnMiddleOfOvernightCutscene();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, onFadeComplete: new UnityAction(overnightCutscene.\u003CSceneRoutine\u003Eb__4_3));
    yield return (object) overnightCutscene.WaitForContinue();
    overnightCutscene.Complete();
  }

  protected virtual void OnStartOvernightCutscene()
  {
  }

  protected virtual IEnumerator OnMiddleOfOvernightCutscene()
  {
    yield break;
  }

  protected virtual void OnEndOvernightCutscene()
  {
  }
}
