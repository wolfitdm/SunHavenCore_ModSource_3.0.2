// Decompiled with JetBrains decompiler
// Type: Wish.BossCraftingBundleRewardCutscene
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

public class BossCraftingBundleRewardCutscene : Cutscene
{
  [SerializeField]
  private GameObject CraftingBoss;
  [SerializeField]
  private BossCraftingController craftingBossCraftingController;
  private Progress bundle;

  public void BeginCutscene(Progress progress)
  {
    this.bundle = progress;
    this.Begin();
  }

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossCraftingBundleRewardCutscene bundleRewardCutscene = this;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_HungrySlime);
    switch (bundleRewardCutscene.bundle.progressID)
    {
      case "HungrySlimeBundleOne":
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D01, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O01, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D02, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O02, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D03, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O03A, (UnityAction) (() => { })),
          (ScriptLocalization.BossCraftingBundleReward_O03B, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D04, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O04, (UnityAction) (() => { }))
        }, true);
        yield return (object) new WaitForSeconds(1f);
        break;
      case "HungrySlimeBundleTwo":
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D05, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O05, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D06, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O06, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D07, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O07A, (UnityAction) (() => { })),
          (ScriptLocalization.BossCraftingBundleReward_O07B, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D08, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O08, (UnityAction) (() => { }))
        }, true);
        yield return (object) new WaitForSeconds(1f);
        break;
      case "HungrySlimeBundleThree":
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D09, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O09A, (UnityAction) (() => { })),
          (ScriptLocalization.BossCraftingBundleReward_O09B, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D10, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O10A, (UnityAction) (() => { })),
          (ScriptLocalization.BossCraftingBundleReward_O10B, (UnityAction) (() => { }))
        }, false);
        yield return (object) bundleRewardCutscene.DialogueSingle(ScriptLocalization.BossCraftingBundleReward_D11, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossCraftingBundleReward_O11A, (UnityAction) (() => { })),
          (ScriptLocalization.BossCraftingBundleReward_O11B, (UnityAction) (() => { }))
        }, true);
        yield return (object) new WaitForSeconds(1f);
        // ISSUE: reference to a compiler-generated method
        SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(bundleRewardCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) bundleRewardCutscene).Continue));
        yield return (object) bundleRewardCutscene.WaitForContinue();
        bundleRewardCutscene.StartCoroutine(bundleRewardCutscene.craftingBossCraftingController.GiveRewards());
        break;
    }
    bundleRewardCutscene.Complete();
  }
}
