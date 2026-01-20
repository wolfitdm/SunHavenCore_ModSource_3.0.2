// Decompiled with JetBrains decompiler
// Type: Wish.TheWorldDragonCutscene2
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

public class TheWorldDragonCutscene2 : Cutscene
{
  private NPCAI gorwin;
  private NPCAI wesley;

  private void OnDisable()
  {
    if ((bool) (Object) this.gorwin)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
    if (!(bool) (Object) this.wesley)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.gorwin)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    Player.Instance.QuestList.CompleteQuest("TheWorldDragon3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheWorldDragonCutscene2 worldDragonCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene2).Continue));
    yield return (object) worldDragonCutscene2.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(59.5f, 64.05209f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    worldDragonCutscene2.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(256.125f, 72.18382f, 0.0f));
    worldDragonCutscene2.wesley.FacingDirection = Direction.East;
    worldDragonCutscene2.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", new Vector3(56.25f, 64.05209f, 0.0f));
    worldDragonCutscene2.gorwin.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.gorwin);
    yield return (object) worldDragonCutscene2.DialogueSingle(ScriptLocalization.TheWorldDragon2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O01A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon2_O01B, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon2_D02, true);
    worldDragonCutscene2.wesley._moveSpeedMultiplier = 1.8f;
    worldDragonCutscene2.wesley.transform.position = new Vector3(66.375f, 58.86664f);
    NPCAI wesley = worldDragonCutscene2.wesley;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(66.375f, 58.86664f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(63.5f, 58.86664f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(61.5f, 64.05209f, 0.0f)
    });
    UnityAction onComplete = new UnityAction(((Cutscene) worldDragonCutscene2).Continue);
    wesley.SetFullPath(path, onComplete, 0.0f, true);
    yield return (object) worldDragonCutscene2.WaitForContinue();
    worldDragonCutscene2.wesley._moveSpeedMultiplier = 1f;
    worldDragonCutscene2.wesley.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.wesley);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon2_D03, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.gorwin);
    yield return (object) worldDragonCutscene2.DialogueSingle(ScriptLocalization.TheWorldDragon2_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O04, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.wesley);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse("......", false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.gorwin);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon2_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.wesley);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon2_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.gorwin);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon2_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.wesley);
    yield return (object) worldDragonCutscene2.DialogueSingleNoResponse(ScriptLocalization.TheWorldDragon2_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene2.gorwin);
    yield return (object) worldDragonCutscene2.DialogueTreeNormal(ScriptLocalization.TheWorldDragon2_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O09A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon2_O09B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.TheWorldDragon2_D10,
      ScriptLocalization.TheWorldDragon2_D11
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatIsIt, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatIsIt, (UnityAction) null)
      }
    }, false);
    yield return (object) worldDragonCutscene2.DialogueSingle(ScriptLocalization.TheWorldDragon2_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O12A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon2_O12B, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene2.DialogueSingle(ScriptLocalization.TheWorldDragon2_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O13A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon2_O13B, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene2.DialogueSingle(ScriptLocalization.TheWorldDragon2_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O14A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon2_O14B, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene2.DialogueSingle(ScriptLocalization.TheWorldDragon2_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O15, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene2).Continue));
    yield return (object) worldDragonCutscene2.WaitForContinue();
    worldDragonCutscene2.Complete();
  }
}
