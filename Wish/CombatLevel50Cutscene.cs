// Decompiled with JetBrains decompiler
// Type: Wish.CombatLevel50Cutscene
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

public class CombatLevel50Cutscene : Cutscene
{
  private NPCAI roza;
  [SerializeField]
  private PlayerFarmQuestManager manager;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    CombatLevel50Cutscene combatLevel50Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(combatLevel50Cutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) combatLevel50Cutscene).Continue));
    yield return (object) combatLevel50Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.8f);
    combatLevel50Cutscene.roza.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    combatLevel50Cutscene.roza.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    combatLevel50Cutscene.roza.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.75f);
    combatLevel50Cutscene.roza.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 5f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 1.7f, 0.0f)
      }
    });
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) combatLevel50Cutscene.DialogueSingle("XX.", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CombatLevel50_O1, (UnityAction) null)
    }, false);
    yield return (object) combatLevel50Cutscene.DialogueSingle(ScriptLocalization.CombatLevel50_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CombatLevel50_O2A, (UnityAction) null),
      (ScriptLocalization.CombatLevel50_O2B, (UnityAction) null)
    }, false);
    yield return (object) combatLevel50Cutscene.DialogueSingle(ScriptLocalization.CombatLevel50_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CombatLevel50_O3, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(42021);
    yield return (object) combatLevel50Cutscene.DialogueSingle(ScriptLocalization.CombatLevel50_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CombatLevel50_O4A, (UnityAction) null),
      (ScriptLocalization.CombatLevel50_O4B, (UnityAction) null)
    }, true);
    combatLevel50Cutscene.roza.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 1.7f, 0.0f)
      },
      new PathDescription()
      {
        location = (Vector2) new Vector3(Player.Instance.transform.position.x, Player.Instance.transform.position.y - 5f, 0.0f)
      }
    });
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(combatLevel50Cutscene.\u003CSceneRoutine\u003Eb__3_1), new UnityAction(((Cutscene) combatLevel50Cutscene).Continue));
    yield return (object) combatLevel50Cutscene.WaitForContinue();
    combatLevel50Cutscene.Complete();
  }
}
