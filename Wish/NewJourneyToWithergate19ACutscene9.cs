// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate19ACutscene9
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

public class NewJourneyToWithergate19ACutscene9 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  private bool complete;
  [SerializeField]
  private Cutscene newJourneyToWithergateCutscene10;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate19Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene9", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene10", false);
    }
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!this.complete)
      return;
    this.newJourneyToWithergateCutscene10.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate19ACutscene9 withergate19Acutscene9 = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate19Acutscene9.playerPath, 4f, new UnityAction(withergate19Acutscene9.\u003CSceneRoutine\u003Eb__5_0));
    yield return (object) withergate19Acutscene9.WaitForContinue();
    yield return (object) new WaitForSeconds(0.9f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) withergate19Acutscene9.DialogueSingle(ScriptLocalization.NewJourneyToWithergate19A_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate19A_O1A, new UnityAction(withergate19Acutscene9.\u003CSceneRoutine\u003Eb__5_1)),
      (ScriptLocalization.NewJourneyToWithergate19A_O1B, new UnityAction(withergate19Acutscene9.\u003CSceneRoutine\u003Eb__5_2))
    }, true);
    yield return (object) withergate19Acutscene9.WaitForContinue();
    withergate19Acutscene9.Complete();
  }
}
