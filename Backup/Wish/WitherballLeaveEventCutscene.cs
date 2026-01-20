// Decompiled with JetBrains decompiler
// Type: Wish.WitherballLeaveEventCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WitherballLeaveEventCutscene : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() => WitherballController.Instance.ReturnToPlayerFarm()));
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballLeaveEventCutscene leaveEventCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) leaveEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Leave_Cutscene_D1, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => WitherballDanceController.Instance.CinCam.gameObject.SetActive(false)), new UnityAction(((Cutscene) leaveEventCutscene).Continue));
    yield return (object) leaveEventCutscene.WaitForContinue();
    leaveEventCutscene.Complete();
  }
}
