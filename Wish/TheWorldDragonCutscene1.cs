// Decompiled with JetBrains decompiler
// Type: Wish.TheWorldDragonCutscene1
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

public class TheWorldDragonCutscene1 : Cutscene
{
  private NPCAI wesley;
  private NPCAI slate;

  private void OnDisable()
  {
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    if (!(bool) (Object) this.slate)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.slate);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    if ((bool) (Object) this.slate)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.slate);
    Player.Instance.QuestList.CompleteQuest("TheWorldDragon1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheWorldDragonCutscene1 worldDragonCutscene1 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene1).Continue));
    yield return (object) worldDragonCutscene1.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(50.08334f, 60.28085f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    worldDragonCutscene1.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(50.08334f, 62.16647f, 0.0f));
    worldDragonCutscene1.wesley.FacingDirection = Direction.North;
    worldDragonCutscene1.slate = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Slate", new Vector3(50.08334f, 65.58415f, 0.0f));
    worldDragonCutscene1.slate.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(2f);
    worldDragonCutscene1.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene1.wesley);
    yield return (object) worldDragonCutscene1.DialogueTreeNormal(ScriptLocalization.TheWorldDragon1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O01A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon1_O01B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.TheWorldDragon1_D02,
      ScriptLocalization.TheWorldDragon1_D03
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheWorldDragon1_O03, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheWorldDragon1_O03, (UnityAction) null)
      }
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon1_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene1.slate);
    yield return (object) worldDragonCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon1_D05, false);
    worldDragonCutscene1.wesley.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene1.wesley);
    yield return (object) worldDragonCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon1_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene1.slate);
    yield return (object) worldDragonCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon1_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene1.wesley);
    yield return (object) worldDragonCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon1_D08, true);
    worldDragonCutscene1.wesley.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(50.08334f, 62.16647f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(56f, 62.16647f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(56f, 77.66389f, 0.0f)
      }
    }, (UnityAction) null, 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene1.slate);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.Hmm, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O09, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.TheWorldDragon1_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O10, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.TheWorldDragon1_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O11, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.TheWorldDragon1_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O12, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.TheWorldDragon1_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O13, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.TheWorldDragon1_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O14, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene1.DialogueSingle(ScriptLocalization.TheWorldDragon1_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon1_O15A, (UnityAction) null),
      (ScriptLocalization.BeFine, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene1).Continue));
    yield return (object) worldDragonCutscene1.WaitForContinue();
    worldDragonCutscene1.Complete();
  }
}
