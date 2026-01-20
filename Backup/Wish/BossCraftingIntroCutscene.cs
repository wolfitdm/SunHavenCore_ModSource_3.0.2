// Decompiled with JetBrains decompiler
// Type: Wish.BossCraftingIntroCutscene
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

public class BossCraftingIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossCraftingIntroCutscene craftingIntroCutscene = this;
    Player.Instance.SetFullPath(craftingIntroCutscene._playerPath, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) craftingIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_HungrySlime);
    int response = 0;
    yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossCraftingIntro_O1A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.BossCraftingIntro_O1B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossCraftingIntro_O3, (UnityAction) (() => { }))
      }, false);
    else
      yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossCraftingIntro_O3, (UnityAction) (() => { }))
      }, false);
    yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossCraftingIntro_O4A, (UnityAction) (() => { })),
      (ScriptLocalization.BossCraftingIntro_O4B, (UnityAction) (() => { }))
    }, false);
    yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossCraftingIntro_O5, (UnityAction) (() => { }))
    }, false);
    yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouOkay, (UnityAction) (() => { }))
    }, false);
    yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossCraftingIntro_O7A, (UnityAction) (() => { })),
      (ScriptLocalization.BossCraftingIntro_O7B, (UnityAction) (() => { }))
    }, false);
    yield return (object) craftingIntroCutscene.DialogueSingle(ScriptLocalization.BossCraftingIntro_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossCraftingIntro_O8, (UnityAction) (() => { }))
    }, true);
    yield return (object) new WaitForSeconds(1f);
    craftingIntroCutscene.Complete();
  }
}
