// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToWithergateCutscene2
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

public class JourneyToWithergateCutscene2 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  private bool complete;
  [SerializeField]
  private Cutscene journeyToWithergateCutscene3;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("JourneyToWithergate3Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (JourneyToWithergateCutscene2), false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene3", false);
    }
    if (!Player.Instance.QuestList.HasQuest("JourneyToWithergate2Quest"))
      return;
    Player.Instance.QuestList.CompleteQuest("JourneyToWithergate2Quest");
    Player.Instance.QuestList.StartQuest("JourneyToWithergate3Quest");
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!this.complete)
      return;
    this.journeyToWithergateCutscene3.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToWithergateCutscene2 withergateCutscene2 = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergateCutscene2.playerPath, 4f, new UnityAction(withergateCutscene2.\u003CSceneRoutine\u003Eb__5_0));
    yield return (object) withergateCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.9f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    // ISSUE: reference to a compiler-generated method
    yield return (object) withergateCutscene2.DialogueSingle("Eh? Ah... a traveler. Much time has passed since I last saw one such as yourself.[]You seek entry to the City of Darkness, yes? I am honorbound by the Demon King Minos to ferry wayward souls to Withergate until my debt is paid.[]Come aboard, traveler. Let us embark.", new List<(string, UnityAction)>()
    {
      ("I'm ready.", new UnityAction(withergateCutscene2.\u003CSceneRoutine\u003Eb__5_1))
    }, true);
    yield return (object) withergateCutscene2.WaitForContinue();
    withergateCutscene2.Complete();
  }
}
