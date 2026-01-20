// Decompiled with JetBrains decompiler
// Type: Wish.FishingLevel30Cutscene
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

public class FishingLevel30Cutscene : Cutscene
{
  private NPCAI peter;
  [SerializeField]
  private List<PathDescription> playerPathToPeter;
  [SerializeField]
  private List<PathDescription> peterPathToPlayer;
  [SerializeField]
  private List<PathDescription> peterPathToBeach;

  private void OnDisable()
  {
    if (!(bool) (Object) this.peter)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.peter);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.peter)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.peter);
  }

  protected override IEnumerator SceneRoutine()
  {
    FishingLevel30Cutscene fishingLevel30Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) fishingLevel30Cutscene).Continue));
    yield return (object) fishingLevel30Cutscene.WaitForContinue();
    fishingLevel30Cutscene.peter = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Peter", (Vector3) fishingLevel30Cutscene.peterPathToPlayer[0].location);
    fishingLevel30Cutscene.peter.FacingDirection = Direction.South;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(fishingLevel30Cutscene.playerPathToPeter, 2.1f, new UnityAction(fishingLevel30Cutscene.\u003CSceneRoutine\u003Eb__6_0));
    fishingLevel30Cutscene.peter.SetFullPath(fishingLevel30Cutscene.peterPathToPlayer, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) fishingLevel30Cutscene.WaitForContinue();
    fishingLevel30Cutscene.peter.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingLevel30Cutscene.DialogueSingle(ScriptLocalization.FishingLevel30_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingLevel30_O1, (UnityAction) null)
    }, false);
    yield return (object) fishingLevel30Cutscene.DialogueSingle(ScriptLocalization.FishingLevel30_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingLevel30_O2, (UnityAction) null)
    }, false);
    yield return (object) fishingLevel30Cutscene.DialogueSingle(ScriptLocalization.FishingLevel30_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FishingLevel30_O3, (UnityAction) null)
    }, false);
    yield return (object) fishingLevel30Cutscene.DialogueSingleNoResponse(ScriptLocalization.FishingLevel30_D4, true);
    Player.Instance.QuestList.StartQuest("AnglersBetQuest");
    yield return (object) new WaitForSeconds(0.5f);
    fishingLevel30Cutscene.peter.SetFullPath(fishingLevel30Cutscene.peterPathToBeach, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) fishingLevel30Cutscene).Continue));
    yield return (object) fishingLevel30Cutscene.WaitForContinue();
    fishingLevel30Cutscene.Complete();
  }
}
