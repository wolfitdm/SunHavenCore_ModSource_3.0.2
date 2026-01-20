// Decompiled with JetBrains decompiler
// Type: Wish.ExplorationLevel50Cutscene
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

public class ExplorationLevel50Cutscene : Cutscene
{
  private NPCAI lucia;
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
    ExplorationLevel50Cutscene explorationLevel50Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(explorationLevel50Cutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) explorationLevel50Cutscene).Continue));
    yield return (object) explorationLevel50Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.8f);
    explorationLevel50Cutscene.lucia.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    explorationLevel50Cutscene.lucia.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    explorationLevel50Cutscene.lucia.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.75f);
    explorationLevel50Cutscene.lucia.SetFullPath(new List<PathDescription>()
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
    DialogueController.Instance.SetDialogueBustVisuals(explorationLevel50Cutscene.lucia.Bust, explorationLevel50Cutscene.lucia.NPCName);
    yield return (object) explorationLevel50Cutscene.DialogueSingle(ScriptLocalization.ExplorationLevel50_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExplorationLevel50_O1, (UnityAction) null)
    }, false);
    yield return (object) explorationLevel50Cutscene.DialogueSingle(ScriptLocalization.ExplorationLevel50_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExplorationLevel50_O2A, (UnityAction) null),
      (ScriptLocalization.ExplorationLevel50_O2B, (UnityAction) null)
    }, false);
    yield return (object) explorationLevel50Cutscene.DialogueSingle(ScriptLocalization.ExplorationLevel50_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExplorationLevel50_O3A, (UnityAction) null),
      (ScriptLocalization.ExplorationLevel50_O3B, (UnityAction) null)
    }, true);
    Player.Instance.Inventory.AddItem(42024);
    explorationLevel50Cutscene.lucia.SetFullPath(new List<PathDescription>()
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
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(explorationLevel50Cutscene.\u003CSceneRoutine\u003Eb__3_1), new UnityAction(((Cutscene) explorationLevel50Cutscene).Continue));
    yield return (object) explorationLevel50Cutscene.WaitForContinue();
    explorationLevel50Cutscene.Complete();
  }
}
