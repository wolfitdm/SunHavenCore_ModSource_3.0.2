// Decompiled with JetBrains decompiler
// Type: Wish.BossLeftCutscene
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

public class BossLeftCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private CinematicCamera cinCameraSquidBoss;
  private bool bossLeft;

  private void Start()
  {
    if ((bool) (Object) Player.Instance)
      this.CheckToSpawnBoss();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.CheckToSpawnBoss);
  }

  private void CheckToSpawnBoss()
  {
    this.bossLeft = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("BossHasLeft");
    if (!this.bossLeft || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(nameof (BossLeftCutscene)))
      return;
    Cutscene.DelayedStart = true;
    DOVirtual.DelayedCall(4f, (TweenCallback) (() =>
    {
      Cutscene.DelayedStart = false;
      this.Begin();
    }));
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", false);
  }

  public override void Complete()
  {
    base.Complete();
    Cutscene.DelayedStart = false;
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossLeftCutscene bossLeftCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("BossFishLeftCutscene"))
    {
      bossLeftCutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
      bossLeftCutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
      bossLeftCutscene.cinCamera.gameObject.SetActive(true);
      bossLeftCutscene.cinCamera.CameraRoutine();
    }
    else
    {
      bossLeftCutscene.cinCameraSquidBoss.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
      bossLeftCutscene.cinCameraSquidBoss.cameraSpots[0].zoom = 11.25f;
      bossLeftCutscene.cinCameraSquidBoss.gameObject.SetActive(true);
      bossLeftCutscene.cinCameraSquidBoss.CameraRoutine();
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossFishLeftCutscene", false);
    }
    yield return (object) new WaitForSeconds(5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.BossLeft_D1
    };
    UnityAction onComplete = new UnityAction(((Cutscene) bossLeftCutscene).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) bossLeftCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) bossLeftCutscene).Continue));
    yield return (object) bossLeftCutscene.WaitForContinue();
    bossLeftCutscene.cinCamera.gameObject.SetActive(false);
    bossLeftCutscene.Complete();
  }
}
