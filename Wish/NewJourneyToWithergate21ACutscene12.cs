// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate21ACutscene12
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

public class NewJourneyToWithergate21ACutscene12 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  private bool complete;
  [SerializeField]
  private Cutscene newJourneyToWithergateCutscene13;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate21Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene12", false);
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!this.complete)
      return;
    this.newJourneyToWithergateCutscene13.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate21ACutscene12 withergate21Acutscene12 = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate21Acutscene12.playerPath, 4f, new UnityAction(withergate21Acutscene12.\u003CSceneRoutine\u003Eb__5_0));
    yield return (object) withergate21Acutscene12.WaitForContinue();
    yield return (object) new WaitForSeconds(0.9f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    // ISSUE: reference to a compiler-generated method
    yield return (object) withergate21Acutscene12.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21A_D1, new List<(string, UnityAction)>()
    {
      ("Let's go!", new UnityAction(withergate21Acutscene12.\u003CSceneRoutine\u003Eb__5_1))
    }, true);
    yield return (object) withergate21Acutscene12.WaitForContinue();
    withergate21Acutscene12.Complete();
  }
}
