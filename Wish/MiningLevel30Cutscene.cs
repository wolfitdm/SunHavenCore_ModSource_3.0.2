// Decompiled with JetBrains decompiler
// Type: Wish.MiningLevel30Cutscene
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

public class MiningLevel30Cutscene : Cutscene
{
  private NPCAI solon;
  [SerializeField]
  private List<PathDescription> playerPathToPastShop;
  [SerializeField]
  private List<PathDescription> solonPathToPlayer;

  private void OnDisable()
  {
    if (!(bool) (Object) this.solon)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.solon);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.solon)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.solon);
  }

  protected override IEnumerator SceneRoutine()
  {
    MiningLevel30Cutscene miningLevel30Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) miningLevel30Cutscene).Continue));
    yield return (object) miningLevel30Cutscene.WaitForContinue();
    miningLevel30Cutscene.solon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) miningLevel30Cutscene.solonPathToPlayer[0].location);
    miningLevel30Cutscene.solon.FacingDirection = Direction.North;
    Player.Instance.SetFullPath(miningLevel30Cutscene.playerPathToPastShop, 2.1f, (UnityAction) (() => { }));
    // ISSUE: reference to a compiler-generated method
    miningLevel30Cutscene.solon.SetFullPath(miningLevel30Cutscene.solonPathToPlayer, new UnityAction(miningLevel30Cutscene.\u003CSceneRoutine\u003Eb__5_1), 0.0f, true);
    yield return (object) miningLevel30Cutscene.WaitForContinue();
    miningLevel30Cutscene.solon.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) miningLevel30Cutscene.DialogueSingle(ScriptLocalization.MiningLevel30_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiningLevel30_O1, (UnityAction) null)
    }, false);
    yield return (object) miningLevel30Cutscene.DialogueSingle(ScriptLocalization.MiningLevel30_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiningLevel30_O2, (UnityAction) null)
    }, false);
    yield return (object) miningLevel30Cutscene.DialogueSingle(ScriptLocalization.MiningLevel30_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiningLevel30_O3, (UnityAction) null)
    }, false);
    yield return (object) miningLevel30Cutscene.DialogueSingleNoResponse(ScriptLocalization.MiningLevel30_D4, true);
    Player.Instance.QuestList.StartQuest("SmithsSkillsQuest");
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) miningLevel30Cutscene).Continue));
    yield return (object) miningLevel30Cutscene.WaitForContinue();
    miningLevel30Cutscene.Complete();
  }
}
