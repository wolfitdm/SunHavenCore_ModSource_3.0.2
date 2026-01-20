// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvestTonyaFarmCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class AHerosHarvestTonyaFarmCutscene : Cutscene
{
  private string currentScene;
  private Vector2 currentPosition;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.Invincible = false;
    Player.Instance.QuestList.StartQuest("AHerosHarvest1AQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    AHerosHarvestTonyaFarmCutscene tonyaFarmCutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    tonyaFarmCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    tonyaFarmCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(357f, 124.3919f, 0.0f), "2Playerfarm", new UnityAction(tonyaFarmCutscene.\u003CSceneRoutine\u003Eb__3_0), onLoad: (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      Player.Instance.SetZoom(2f);
    }));
    yield return (object) tonyaFarmCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) tonyaFarmCutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvestTonyaFarm_D, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(tonyaFarmCutscene.currentPosition, tonyaFarmCutscene.currentScene, new UnityAction(tonyaFarmCutscene.\u003CSceneRoutine\u003Eb__3_2), onLoad: (UnityAction) (() =>
    {
      Player.Instance.ShowGraphics();
      Player.Instance.SetZoom((float) Settings.Zoom);
    }));
    yield return (object) tonyaFarmCutscene.WaitForContinue();
    Player.Instance.LeftBed = false;
    tonyaFarmCutscene.Complete();
  }
}
