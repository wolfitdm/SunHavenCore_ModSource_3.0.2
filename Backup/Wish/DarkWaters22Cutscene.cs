// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters22Cutscene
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

public class DarkWaters22Cutscene : Cutscene
{
  public NPCAI karish;
  [SerializeField]
  private GameObject breakOutNotes;
  [SerializeField]
  private GameObject normalNotes;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  private bool isUnlocked;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters22Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters22Cutscene), false);
    this.breakOutNotes.SetActive(true);
    this.normalNotes.SetActive(false);
  }

  public override void Complete()
  {
    this.ExitCutscene();
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
    if (!this.isUnlocked)
      return;
    Player.Instance.QuestList.CompleteQuest("DarkWaters22Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters23Quest");
    this.breakOutNotes.SetActive(false);
    this.normalNotes.SetActive(true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneThroneRoomUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DarkWaters22Cutscene waters22Cutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      waters22Cutscene.StartCoroutine(waters22Cutscene.RoundOne());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator RoundOne()
  {
    DarkWaters22Cutscene waters22Cutscene = this;
    int pick = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters22Cutscene.DialogueSingle(ScriptLocalization.DarkWaters22_D01, new List<(string, UnityAction)>()
    {
      ("1", (UnityAction) (() => pick = 1)),
      ("2", (UnityAction) (() => pick = 2)),
      ("3", (UnityAction) (() => pick = 3)),
      ("4", (UnityAction) (() => pick = 4))
    }, false);
    switch (pick)
    {
      case 1:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 2:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 3:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 4:
        waters22Cutscene.StartCoroutine(waters22Cutscene.RoundTwo());
        break;
    }
  }

  private IEnumerator RoundTwo()
  {
    DarkWaters22Cutscene waters22Cutscene = this;
    int pick = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters22Cutscene.DialogueSingle(ScriptLocalization.DarkWaters22_D02, new List<(string, UnityAction)>()
    {
      ("5", (UnityAction) (() => pick = 1)),
      ("6", (UnityAction) (() => pick = 2)),
      ("7", (UnityAction) (() => pick = 3)),
      ("8", (UnityAction) (() => pick = 4))
    }, false);
    switch (pick)
    {
      case 1:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 2:
        waters22Cutscene.StartCoroutine(waters22Cutscene.RoundThree());
        break;
      case 3:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 4:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
    }
  }

  private IEnumerator RoundThree()
  {
    DarkWaters22Cutscene waters22Cutscene = this;
    int pick = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters22Cutscene.DialogueSingle(ScriptLocalization.DarkWaters22_D02, new List<(string, UnityAction)>()
    {
      ("1", (UnityAction) (() => pick = 1)),
      ("2", (UnityAction) (() => pick = 2)),
      ("3", (UnityAction) (() => pick = 3)),
      ("4", (UnityAction) (() => pick = 4))
    }, false);
    switch (pick)
    {
      case 1:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 2:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 3:
        waters22Cutscene.StartCoroutine(waters22Cutscene.RoundFour());
        break;
      case 4:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
    }
  }

  private IEnumerator RoundFour()
  {
    DarkWaters22Cutscene waters22Cutscene = this;
    int pick = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters22Cutscene.DialogueSingle(ScriptLocalization.DarkWaters22_D02, new List<(string, UnityAction)>()
    {
      ("1", (UnityAction) (() => pick = 1)),
      ("2", (UnityAction) (() => pick = 2)),
      ("3", (UnityAction) (() => pick = 3)),
      ("4", (UnityAction) (() => pick = 4))
    }, false);
    switch (pick)
    {
      case 1:
        waters22Cutscene.StartCoroutine(waters22Cutscene.End());
        break;
      case 2:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 3:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
      case 4:
        waters22Cutscene.StartCoroutine(waters22Cutscene.WrongAnswer());
        break;
    }
  }

  private IEnumerator WrongAnswer()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DarkWaters22Cutscene waters22Cutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      waters22Cutscene.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox((string) null);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) waters22Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters22_D03, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator End()
  {
    DarkWaters22Cutscene waters22Cutscene = this;
    yield return (object) waters22Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters22_D04, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters22Cutscene.\u003CEnd\u003Eb__14_0), new UnityAction(((Cutscene) waters22Cutscene).Continue));
    yield return (object) waters22Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters22Cutscene.karish.Bust, waters22Cutscene.karish._bustOffset, waters22Cutscene.karish.NPCName);
    yield return (object) waters22Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters22_D05, false);
    waters22Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    waters22Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    // ISSUE: reference to a compiler-generated method
    waters22Cutscene.karish.SetFullPath(waters22Cutscene.karishPathToPlayer, new UnityAction(waters22Cutscene.\u003CEnd\u003Eb__14_1), 0.0f, true);
    yield return (object) waters22Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters22Cutscene.\u003CEnd\u003Eb__14_2), new UnityAction(((Cutscene) waters22Cutscene).Continue));
    yield return (object) waters22Cutscene.WaitForContinue();
    waters22Cutscene.isUnlocked = true;
    waters22Cutscene.Complete();
  }
}
