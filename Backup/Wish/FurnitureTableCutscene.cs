// Decompiled with JetBrains decompiler
// Type: Wish.FurnitureTableCutscene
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

public class FurnitureTableCutscene : Cutscene
{
  private NPCAI anneAI;
  [SerializeField]
  private BoxCollider2D trigger;

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day >= 3)
      this.trigger.enabled = true;
    else
      this.trigger.enabled = false;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.BasicFurnitureTable_Name, ScriptLocalization.Tooltips_BasicFurnitureTable_Text, new List<(Transform, Vector3, Direction)>(), 65, (UnityAction) (() => { }));
  }

  protected override IEnumerator SceneRoutine()
  {
    FurnitureTableCutscene furnitureTableCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.SetPosition(new Vector3(357.6667f, 124.0383f, 0.0f));
      Player.Instance.facingDirection = Direction.East;
      this.anneAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne");
      this.anneAI.transform.position = new Vector3(365.75f, 123.9205f, 0.0f);
      this.anneAI.FacingDirection = Direction.West;
      this.anneAI.SetFullPath(new List<PathDescription>()
      {
        new PathDescription()
        {
          location = (Vector2) new Vector3(365.75f, 123.9205f, 0.0f)
        },
        new PathDescription()
        {
          location = (Vector2) new Vector3(359.75f, 123.9205f, 0.0f)
        }
      }, (UnityAction) (() => { }), 0.0f, true);
    }), new UnityAction(((Cutscene) furnitureTableCutscene).Continue));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FurnitureTable_O01A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.FurnitureTable_O01B, (UnityAction) (() => response = 2))
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(furnitureTableCutscene.anneAI.Bust, furnitureTableCutscene.anneAI._bustOffset, furnitureTableCutscene.anneAI.NPCName);
    if (response == 1)
      yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FurnitureTable_O03, (UnityAction) (() => response = 1))
      }, false);
    else
      yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FurnitureTable_O03, (UnityAction) (() => response = 2))
      }, false);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FurnitureTable_O04A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.FurnitureTable_O04B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FurnitureTable_O05, (UnityAction) (() => response = 1))
      }, false);
    else
      yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FurnitureTable_O06, (UnityAction) (() => response = 1))
      }, false);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FurnitureTable_O07A, (UnityAction) null),
      (ScriptLocalization.FurnitureTable_O07B, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(10703);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.FurnitureTable_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FurnitureTable_O08A, (UnityAction) null),
      (ScriptLocalization.FurnitureTable_O08B, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(1f);
    furnitureTableCutscene.anneAI.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(359.75f, 123.9205f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(381.75f, 123.9205f, 0.0f)
      }
    }, (UnityAction) (() => { }), 0.0f, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Anne")), new UnityAction(((Cutscene) furnitureTableCutscene).Continue));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    furnitureTableCutscene.Complete();
  }
}
