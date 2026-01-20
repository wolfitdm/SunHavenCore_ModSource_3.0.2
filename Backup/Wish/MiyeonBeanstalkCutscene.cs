// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonBeanstalkCutscene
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

public class MiyeonBeanstalkCutscene : Cutscene
{
  private NPCAI guard;
  private string currentScene;
  private Vector2 currentPosition;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [SerializeField]
  private AudioClip SFX_RocksFalling;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> guardPathToBeanstalk;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.Invincible = false;
    Player.Instance.QuestList.CompleteQuest("MiyeonsGrowBeanstalkQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    MiyeonBeanstalkCutscene beanstalkCutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    beanstalkCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    beanstalkCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(162.4167f, 207.7715f, 0.0f), "MiyeonEntrance", new UnityAction(beanstalkCutscene.\u003CSceneRoutine\u003Eb__8_0), onLoad: new UnityAction(beanstalkCutscene.\u003CSceneRoutine\u003Eb__8_1));
    yield return (object) beanstalkCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.75f);
    // ISSUE: reference to a compiler-generated method
    beanstalkCutscene.guard.SetFullPath(beanstalkCutscene.guardPathToBeanstalk, new UnityAction(beanstalkCutscene.\u003CSceneRoutine\u003Eb__8_2), 0.0f, true);
    yield return (object) beanstalkCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    yield return (object) beanstalkCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonBeanstalk_D1, true);
    beanstalkCutscene.StartCoroutine(beanstalkCutscene.ShakeOne(3f));
    beanstalkCutscene.guard.EmoteSurprised();
    yield return (object) new WaitForSeconds(1.75f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(beanstalkCutscene.\u003CSceneRoutine\u003Eb__8_3), new UnityAction(((Cutscene) beanstalkCutscene).Continue));
    yield return (object) beanstalkCutscene.WaitForContinue();
    yield return (object) beanstalkCutscene.WaitForContinue();
    beanstalkCutscene.StopCoroutine(beanstalkCutscene.ShakeOne(0.0f));
    yield return (object) beanstalkCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonBeanstalk_D2, true);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropPopupSound, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(1f);
    yield return (object) beanstalkCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonBeanstalk_D3, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) beanstalkCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonBeanstalk_D4, true);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(beanstalkCutscene.currentPosition, beanstalkCutscene.currentScene, new UnityAction(beanstalkCutscene.\u003CSceneRoutine\u003Eb__8_4), onLoad: new UnityAction(beanstalkCutscene.\u003CSceneRoutine\u003Eb__8_5));
    yield return (object) beanstalkCutscene.WaitForContinue();
    Player.Instance.LeftBed = false;
    beanstalkCutscene.Complete();
  }

  private IEnumerator ShakeOne(float duration)
  {
    MiyeonBeanstalkCutscene beanstalkCutscene = this;
    yield return (object) new WaitForSeconds(0.1f);
    float elapsed = 0.0f;
    AudioManager.Instance.PlayAudio(beanstalkCutscene.SFX_RocksFalling, 0.75f);
    while ((double) elapsed < (double) duration)
    {
      Vector3 strength = new Vector3(0.25f, 0.25f, 0.0f);
      beanstalkCutscene.cinCam1.transform.DOShakePosition(0.5f, strength, 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    beanstalkCutscene.cinCam1.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
    beanstalkCutscene.cinCam1.gameObject.SetActive(false);
    beanstalkCutscene.cinCam2.gameObject.SetActive(true);
    beanstalkCutscene.Continue();
  }
}
