// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedIntroCutscene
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

public class BossWeedIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossWeedIntroCutscene weedIntroCutscene = this;
    Player.Instance.SetFullPath(weedIntroCutscene._playerPath, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) weedIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhoAreYou, (UnityAction) (() => { })),
      (ScriptLocalization.BossWeedIntro_O01B, (UnityAction) (() => { }))
    }, false);
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedIntro_O02, (UnityAction) (() => { }))
    }, false);
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedIntro_O03A, (UnityAction) (() => { })),
      (ScriptLocalization.BossWeedIntro_O03B, (UnityAction) (() => { }))
    }, false);
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedIntro_O04, (UnityAction) (() => { }))
    }, false);
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedIntro_O05, (UnityAction) (() => { }))
    }, false);
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedIntro_O06, (UnityAction) (() => { }))
    }, false);
    bool play = false;
    bool recruit = false;
    yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedIntro_O07A, (UnityAction) (() => play = true)),
      (ScriptLocalization.BossWeedIntro_O07B, (UnityAction) (() => recruit = true)),
      (ScriptLocalization.BossWeedIntro_O07C, (UnityAction) (() => this.Complete()))
    }, false);
    if (play)
    {
      yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LeadTheWay, (UnityAction) (() => BossWeedController.Instance.TeleportToWeedBoss()))
      }, false);
      yield return (object) new WaitForSeconds(1f);
    }
    if (recruit)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilSoloJumpCutscene", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHelpJumpCutscene", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelpCutscene", false);
      yield return (object) weedIntroCutscene.DialogueSingle(ScriptLocalization.BossWeedIntro_D09, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NPC_Weedil_O2, (UnityAction) (() =>
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", true);
          Player.Instance.QuestList.StartQuest("ANeighborsAid1Quest");
        }))
      }, false);
    }
    weedIntroCutscene.Complete();
  }
}
