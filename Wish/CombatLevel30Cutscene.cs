// Decompiled with JetBrains decompiler
// Type: Wish.CombatLevel30Cutscene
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

public class CombatLevel30Cutscene : Cutscene
{
  private NPCAI roza;
  [SerializeField]
  private List<PathDescription> playerPathToRoza;
  [SerializeField]
  private List<PathDescription> rozaPathToPlayer;

  private void OnDisable()
  {
    if (!(bool) (Object) this.roza)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.roza)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
  }

  protected override IEnumerator SceneRoutine()
  {
    CombatLevel30Cutscene combatLevel30Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) combatLevel30Cutscene).Continue));
    yield return (object) combatLevel30Cutscene.WaitForContinue();
    combatLevel30Cutscene.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", (Vector3) combatLevel30Cutscene.rozaPathToPlayer[0].location);
    combatLevel30Cutscene.roza.FacingDirection = Direction.South;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(combatLevel30Cutscene.playerPathToRoza, 2.1f, new UnityAction(combatLevel30Cutscene.\u003CSceneRoutine\u003Eb__5_0));
    combatLevel30Cutscene.roza.SetFullPath(combatLevel30Cutscene.rozaPathToPlayer, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) combatLevel30Cutscene.WaitForContinue();
    combatLevel30Cutscene.roza.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) combatLevel30Cutscene.DialogueSingle(ScriptLocalization.CombatLevel30_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CombatLevel30_O1, (UnityAction) null)
    }, false);
    yield return (object) combatLevel30Cutscene.DialogueSingle(ScriptLocalization.CombatLevel30_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CombatLevel30_O2, (UnityAction) null)
    }, false);
    yield return (object) combatLevel30Cutscene.DialogueSingleNoResponse(ScriptLocalization.CombatLevel30_D3, true);
    Player.Instance.QuestList.StartQuest("WarriorsRequestQuest");
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) combatLevel30Cutscene).Continue));
    yield return (object) combatLevel30Cutscene.WaitForContinue();
    combatLevel30Cutscene.Complete();
  }
}
