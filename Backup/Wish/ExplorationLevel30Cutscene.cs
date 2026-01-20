// Decompiled with JetBrains decompiler
// Type: Wish.ExplorationLevel30Cutscene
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

public class ExplorationLevel30Cutscene : Cutscene
{
  private NPCAI lucia;
  [SerializeField]
  private List<PathDescription> playerPathToLucia;
  [SerializeField]
  private List<PathDescription> luicaPathToPlayer;

  private void OnDisable()
  {
    if (!(bool) (Object) this.lucia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.lucia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
  }

  protected override IEnumerator SceneRoutine()
  {
    ExplorationLevel30Cutscene explorationLevel30Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) explorationLevel30Cutscene).Continue));
    yield return (object) explorationLevel30Cutscene.WaitForContinue();
    explorationLevel30Cutscene.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) explorationLevel30Cutscene.luicaPathToPlayer[0].location);
    explorationLevel30Cutscene.lucia.FacingDirection = Direction.South;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(explorationLevel30Cutscene.playerPathToLucia, 2.1f, new UnityAction(explorationLevel30Cutscene.\u003CSceneRoutine\u003Eb__5_0));
    explorationLevel30Cutscene.lucia.SetFullPath(explorationLevel30Cutscene.luicaPathToPlayer, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) explorationLevel30Cutscene.WaitForContinue();
    explorationLevel30Cutscene.lucia.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(explorationLevel30Cutscene.lucia.Bust, explorationLevel30Cutscene.lucia.NPCName);
    yield return (object) explorationLevel30Cutscene.DialogueSingle(ScriptLocalization.ExplorationLevel30_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExplorationLevel30_O1, (UnityAction) null)
    }, false);
    yield return (object) explorationLevel30Cutscene.DialogueSingle(ScriptLocalization.ExplorationLevel30_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExplorationLevel30_O2A, (UnityAction) null),
      (ScriptLocalization.ExplorationLevel30_O2B, (UnityAction) null)
    }, false);
    yield return (object) explorationLevel30Cutscene.DialogueSingle(ScriptLocalization.ExplorationLevel30_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExplorationLevel30_O3, (UnityAction) null)
    }, false);
    yield return (object) explorationLevel30Cutscene.DialogueSingleNoResponse(ScriptLocalization.ExplorationLevel30_D4, true);
    Player.Instance.QuestList.StartQuest("ExplorersTreasureQuest");
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) explorationLevel30Cutscene).Continue));
    yield return (object) explorationLevel30Cutscene.WaitForContinue();
    explorationLevel30Cutscene.Complete();
  }
}
