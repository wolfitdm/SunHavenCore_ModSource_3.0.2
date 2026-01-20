// Decompiled with JetBrains decompiler
// Type: Wish.SummerBBQFireworksCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SummerBBQFireworksCutscene : Cutscene
{
  [SerializeField]
  private GameObject groupedNPCs;
  [SerializeField]
  private GameObject scatteredNPCs;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private CinematicCamera cinCamera0;
  [SerializeField]
  private CinematicCamera cinCamera1;
  [SerializeField]
  private GameObject[] fireworksGO;
  [SerializeField]
  private Animator[] fireworksAnim;
  [SerializeField]
  private AudioClip SFX_fireworks;
  private AudioSource fireworksAudio;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("SummerBBQ3Quest")), (UnityAction) (() =>
    {
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
      int year = time.Year;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int month = time.Month;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int day = time.Day;
      int hour = Mathf.Clamp(23, 6, 23);
      DateTime dateTime = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc);
      instance.Time = dateTime;
      Player.Instance.facingDirection = Direction.South;
    }));
    base.Complete();
  }

  protected override IEnumerator SceneRoutine()
  {
    SummerBBQFireworksCutscene fireworksCutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(fireworksCutscene.\u003CSceneRoutine\u003Eb__11_0), new UnityAction(((Cutscene) fireworksCutscene).Continue));
    yield return (object) fireworksCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(fireworksCutscene.lucia.Bust, fireworksCutscene.lucia._bustOffset, fireworksCutscene.lucia.NPCName, isSwimsuitBust: true);
    yield return (object) fireworksCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_Fireworks_D1, true);
    fireworksCutscene.lucia.FacingDirection = Direction.South;
    fireworksCutscene.bernard.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(fireworksCutscene.\u003CSceneRoutine\u003Eb__11_1), new UnityAction(((Cutscene) fireworksCutscene).Continue));
    yield return (object) fireworksCutscene.WaitForContinue();
    for (int i = 0; i < fireworksCutscene.fireworksGO.Length; ++i)
    {
      float endValue = UnityEngine.Random.Range(20f, 25f);
      fireworksCutscene.fireworksGO[i].transform.DOLocalMoveY(endValue, 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>();
      yield return (object) new WaitForSeconds(1.8f);
      fireworksCutscene.fireworksAnim[i].Play("Explode");
    }
    yield return (object) new WaitForSeconds(5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(fireworksCutscene.\u003CSceneRoutine\u003Eb__11_2), new UnityAction(((Cutscene) fireworksCutscene).Continue));
    yield return (object) fireworksCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    fireworksCutscene.Complete();
  }
}
