// Decompiled with JetBrains decompiler
// Type: Wish.WelcomeToSunHaven2BCutscene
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

public class WelcomeToSunHaven2BCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  public NPCAI anneAi;
  [SerializeField]
  private TextAsset anneOneLiner;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WelcomeToSunHaven2BCutscene sunHaven2Bcutscene = this;
    UIHandler.Instance.HideAllUI(true);
    yield return (object) new WaitForSeconds(2f);
    sunHaven2Bcutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    sunHaven2Bcutscene.cinCamera.cameraSpots[0].zoom = Player.Instance.Camera.orthographicSize;
    sunHaven2Bcutscene.cinCamera.gameObject.SetActive(true);
    sunHaven2Bcutscene.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    DialogueController.Instance.SetDialogueBustVisuals(sunHaven2Bcutscene.anneAi.Bust, sunHaven2Bcutscene.anneAi.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven2B_D4
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(sunHaven2Bcutscene.\u003CSceneRoutine\u003Eb__4_0);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) sunHaven2Bcutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(sunHaven2Bcutscene.\u003CSceneRoutine\u003Eb__4_1), new UnityAction(((Cutscene) sunHaven2Bcutscene).Continue));
    yield return (object) sunHaven2Bcutscene.WaitForContinue();
    sunHaven2Bcutscene.Complete();
  }
}
