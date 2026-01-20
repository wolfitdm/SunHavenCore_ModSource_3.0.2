// Decompiled with JetBrains decompiler
// Type: Wish.BossRockIntroCutscene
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

public class BossRockIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private Camera shakeCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossRockIntroCutscene rockIntroCutscene = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(rockIntroCutscene._playerPath, 5f, new UnityAction(rockIntroCutscene.\u003CSceneRoutine\u003Eb__4_0));
    yield return (object) rockIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    BossRockController.Instance.Shake();
    rockIntroCutscene.StartCoroutine(rockIntroCutscene.Shake(1.5f));
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Krusty);
    if (DayCycle.Year <= 1)
    {
      yield return (object) rockIntroCutscene.DialogueSingle(ScriptLocalization.BossRockIntro_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhoAreYou, (UnityAction) (() => { })),
        (ScriptLocalization.BossRockIntro_O1B, (UnityAction) (() => { }))
      }, false);
      BossRockController.Instance.Shake();
      rockIntroCutscene.StartCoroutine(rockIntroCutscene.Shake(1.5f));
      yield return (object) rockIntroCutscene.DialogueSingle(ScriptLocalization.BossRockIntro_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossRockIntro_O2, (UnityAction) (() => { }))
      }, false);
    }
    yield return (object) rockIntroCutscene.DialogueSingle(ScriptLocalization.BossRockIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockIntro_O3A, (UnityAction) (() => { })),
      (ScriptLocalization.GetOutOfHere, (UnityAction) (() => { }))
    }, false);
    BossRockController.Instance.Shake();
    rockIntroCutscene.StartCoroutine(rockIntroCutscene.Shake(1.5f));
    yield return (object) rockIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockIntro_D1, false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    yield return (object) rockIntroCutscene.DialogueSingle(ScriptLocalization.BossRockIntro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockIntro_O4, (UnityAction) (() => { }))
    }, false);
    Player.Instance.QuestList.StartQuest("PickaxePartner1Quest");
    Player.Instance.QuestList.StartQuest("BladeBuddy1Quest");
    yield return (object) new WaitForSeconds(1f);
    rockIntroCutscene.Complete();
  }

  private IEnumerator Shake(float duration)
  {
    this.shakeCam.orthographicSize = Player.Instance.Camera.orthographicSize;
    this.shakeCam.transform.position = this.cinCamera.transform.position;
    this.shakeCam.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.1f);
    Vector3 originalPos = this.shakeCam.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.shakeCam.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    this.shakeCam.transform.position = originalPos;
    this.shakeCam.gameObject.SetActive(false);
  }
}
