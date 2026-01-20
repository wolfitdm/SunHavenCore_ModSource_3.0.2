// Decompiled with JetBrains decompiler
// Type: Wish.WelcomeToSunHaven4Cutscene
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

public class WelcomeToSunHaven4Cutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera1;
  [SerializeField]
  private CinematicCamera cinCamera2;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WelcomeToSunHaven4Cutscene sunHaven4Cutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    sunHaven4Cutscene.cinCamera1.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    sunHaven4Cutscene.cinCamera1.cameraSpots[0].zoom = Player.Instance.Camera.orthographicSize;
    sunHaven4Cutscene.cinCamera1.gameObject.SetActive(true);
    sunHaven4Cutscene.cinCamera1.CameraRoutine();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven4_D1
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(sunHaven4Cutscene.\u003CSceneRoutine\u003Eb__3_0);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) sunHaven4Cutscene.WaitForContinue();
    sunHaven4Cutscene.cinCamera2.cameraSpots[1].location = Player.Instance.CameraController.transform.position;
    sunHaven4Cutscene.cinCamera2.cameraSpots[1].zoom = Player.Instance.Camera.orthographicSize;
    sunHaven4Cutscene.cinCamera2.gameObject.SetActive(true);
    sunHaven4Cutscene.cinCamera1.gameObject.SetActive(false);
    sunHaven4Cutscene.cinCamera2.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    sunHaven4Cutscene.cinCamera2.gameObject.SetActive(false);
    Player.Instance.QuestList.CompleteQuest("WelcomeToSunHaven4Quest");
    Player.Instance.QuestList.StartQuest("WelcomeToSunHaven5Quest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(77.5f, 58.55f), "GeneralStore", onFade: new UnityAction(sunHaven4Cutscene.\u003CSceneRoutine\u003Eb__3_1), onLoad: (UnityAction) (() => { }), fadeType: SceneFadeType.Fade);
    yield return (object) sunHaven4Cutscene.WaitForContinue();
    sunHaven4Cutscene.Complete();
  }
}
