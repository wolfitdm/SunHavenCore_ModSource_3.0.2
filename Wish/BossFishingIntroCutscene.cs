// Decompiled with JetBrains decompiler
// Type: Wish.BossFishingIntroCutscene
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

public class BossFishingIntroCutscene : Cutscene
{
  [SerializeField]
  private NPCAI peter;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private Cutscene travelToHerman;
  private bool fightSquidBoss;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!this.fightSquidBoss)
      return;
    this.travelToHerman.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossFishingIntroCutscene fishingIntroCutscene = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(fishingIntroCutscene._playerPath, 5f, new UnityAction(fishingIntroCutscene.\u003CSceneRoutine\u003Eb__5_0));
    yield return (object) fishingIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingIntroCutscene.DialogueSingle(ScriptLocalization.BossFishingIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingIntro_O1A, (UnityAction) (() => { })),
      (ScriptLocalization.BossFishingIntro_O1B, (UnityAction) (() => { }))
    }, false);
    yield return (object) fishingIntroCutscene.DialogueSingle(ScriptLocalization.BossFishingIntro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingIntro_O2, (UnityAction) (() => { }))
    }, false);
    yield return (object) fishingIntroCutscene.DialogueSingle(ScriptLocalization.BossFishingIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingIntro_O3A, (UnityAction) (() => { })),
      (ScriptLocalization.BossFishingIntro_O3B, (UnityAction) (() => { }))
    }, false);
    yield return (object) fishingIntroCutscene.DialogueSingle(ScriptLocalization.BossFishingIntro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NeedAnyHelp, (UnityAction) (() => { }))
    }, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) fishingIntroCutscene.DialogueSingle(ScriptLocalization.BossFishingIntro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingIntro_O5A, new UnityAction(fishingIntroCutscene.\u003CSceneRoutine\u003Eb__5_7)),
      (ScriptLocalization.BossFishingIntro_O5B, new UnityAction(fishingIntroCutscene.\u003CSceneRoutine\u003Eb__5_8))
    }, true);
    fishingIntroCutscene.Complete();
  }
}
