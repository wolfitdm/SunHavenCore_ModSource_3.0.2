// Decompiled with JetBrains decompiler
// Type: Wish.TheWorldDragonCutscene4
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

public class TheWorldDragonCutscene4 : Cutscene
{
  [SerializeField]
  private GameObject stopPlayer;
  private NPCAI wilt;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.stopPlayer.SetActive(false);
    Player.Instance.QuestList.CompleteQuest("TheWorldDragon7Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheWorldDragonCutscene4 worldDragonCutscene4 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene4).Continue));
    yield return (object) worldDragonCutscene4.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(263.5f, 239.5411f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    worldDragonCutscene4.wilt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wilt", new Vector3(263.5f, 243.5394f, 0.0f));
    worldDragonCutscene4.wilt.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene4.wilt);
    yield return (object) worldDragonCutscene4.DialogueSingle("...", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon4_O00, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene4.DialogueSingle(ScriptLocalization.TheWorldDragon4_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon4_O01, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene4.DialogueSingle(ScriptLocalization.TheWorldDragon4_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon4_O02, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene4.DialogueSingle(ScriptLocalization.TheWorldDragon4_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon4_O03A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon4_O03B, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene4.DialogueSingle(ScriptLocalization.TheWorldDragon4_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon4_O04, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene4.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon4_D05, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene4).Continue));
    yield return (object) worldDragonCutscene4.WaitForContinue();
    worldDragonCutscene4.wilt.transform.position = new Vector3(261f, 248.0766f, 0.0f);
    yield return (object) new WaitForSeconds(1f);
    yield return (object) worldDragonCutscene4.DialogueSingle(ScriptLocalization.TheWorldDragon4_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon4_O06, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene4).Continue));
    yield return (object) worldDragonCutscene4.WaitForContinue();
    worldDragonCutscene4.Complete();
  }
}
