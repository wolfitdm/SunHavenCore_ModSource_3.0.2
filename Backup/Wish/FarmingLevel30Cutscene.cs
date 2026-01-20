// Decompiled with JetBrains decompiler
// Type: Wish.FarmingLevel30Cutscene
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

public class FarmingLevel30Cutscene : Cutscene
{
  private NPCAI catherine;
  [SerializeField]
  private List<PathDescription> playerPathToPastShop;
  [SerializeField]
  private List<PathDescription> catherinePathToPlayer;

  private void OnDisable()
  {
    if (!(bool) (Object) this.catherine)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.catherine);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.catherine)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.catherine);
  }

  protected override IEnumerator SceneRoutine()
  {
    FarmingLevel30Cutscene farmingLevel30Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) farmingLevel30Cutscene).Continue));
    yield return (object) farmingLevel30Cutscene.WaitForContinue();
    farmingLevel30Cutscene.catherine = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", (Vector3) farmingLevel30Cutscene.catherinePathToPlayer[0].location);
    farmingLevel30Cutscene.catherine.FacingDirection = Direction.North;
    Player.Instance.SetFullPath(farmingLevel30Cutscene.playerPathToPastShop, 2.1f, (UnityAction) (() => { }));
    // ISSUE: reference to a compiler-generated method
    farmingLevel30Cutscene.catherine.SetFullPath(farmingLevel30Cutscene.catherinePathToPlayer, new UnityAction(farmingLevel30Cutscene.\u003CSceneRoutine\u003Eb__5_1), 0.0f, true);
    yield return (object) farmingLevel30Cutscene.WaitForContinue();
    farmingLevel30Cutscene.catherine.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(farmingLevel30Cutscene.catherine.Bust, farmingLevel30Cutscene.catherine.NPCName);
    yield return (object) farmingLevel30Cutscene.DialogueSingle(ScriptLocalization.FarmingLevel30_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmingLevel30_O1, (UnityAction) null)
    }, false);
    yield return (object) farmingLevel30Cutscene.DialogueSingle(ScriptLocalization.FarmingLevel30_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmingLevel30_O2A, (UnityAction) null),
      (ScriptLocalization.FarmingLevel30_O2B, (UnityAction) null)
    }, false);
    yield return (object) farmingLevel30Cutscene.DialogueSingle(ScriptLocalization.FarmingLevel30_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmingLevel30_O3, (UnityAction) null)
    }, false);
    yield return (object) farmingLevel30Cutscene.DialogueSingleNoResponse(ScriptLocalization.FarmingLevel30_D4, true);
    Player.Instance.QuestList.StartQuest("FarmersOrdersQuest");
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) farmingLevel30Cutscene).Continue));
    yield return (object) farmingLevel30Cutscene.WaitForContinue();
    farmingLevel30Cutscene.Complete();
  }
}
