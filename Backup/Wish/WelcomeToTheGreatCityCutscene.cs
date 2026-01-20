// Decompiled with JetBrains decompiler
// Type: Wish.WelcomeToTheGreatCityCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WelcomeToTheGreatCityCutscene : Cutscene
{
  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DebriefingQuest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DebriefingCutscene", false);
  }

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WelcomeToTheGreatCityCutscene greatCityCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.ResetDialogue();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) greatCityCutscene.StartCoroutine("OpeningDialogue");
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator OpeningDialogue()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WelcomeToTheGreatCityCutscene greatCityCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rinari);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) greatCityCutscene.DialogueSingle(ScriptLocalization.WelcomeToTheGreatCity_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WelcomeToTheGreatCity_O01a, new UnityAction(greatCityCutscene.\u003COpeningDialogue\u003Eb__3_0)),
      (ScriptLocalization.WelcomeToTheGreatCity_O01b, new UnityAction(greatCityCutscene.\u003COpeningDialogue\u003Eb__3_1)),
      (ScriptLocalization.WelcomeToTheGreatCity_O01c, new UnityAction(greatCityCutscene.\u003COpeningDialogue\u003Eb__3_2)),
      (ScriptLocalization.WelcomeToTheGreatCity_O01d, new UnityAction(greatCityCutscene.\u003COpeningDialogue\u003Eb__3_3))
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator WhereAmI()
  {
    WelcomeToTheGreatCityCutscene greatCityCutscene = this;
    yield return (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D02, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Zenn);
    yield return (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.No_, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rinari);
    yield return (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D04, false);
    greatCityCutscene.StartCoroutine("OpeningDialogue");
  }

  private IEnumerator WhatIsThereToSee()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WelcomeToTheGreatCityCutscene greatCityCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      greatCityCutscene.StartCoroutine("OpeningDialogue");
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D05, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator HowDoIGetAround()
  {
    WelcomeToTheGreatCityCutscene greatCityCutscene = this;
    yield return (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Zenn);
    yield return (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rinari);
    yield return (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D08, false);
    greatCityCutscene.StartCoroutine("OpeningDialogue");
  }

  private IEnumerator Bye()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WelcomeToTheGreatCityCutscene greatCityCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      greatCityCutscene.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) greatCityCutscene.DialogueSingleNoResponse(ScriptLocalization.WelcomeToTheGreatCity_D09, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
