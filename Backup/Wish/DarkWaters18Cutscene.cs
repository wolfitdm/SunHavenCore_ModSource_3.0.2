// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters18Cutscene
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

public class DarkWaters18Cutscene : Cutscene
{
  private NPCAI zaria;
  private NPCAI willie;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToZaria;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters18Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters18Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters18Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters19Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters18Cutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) waters18Cutscene).Continue));
    yield return (object) waters18Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(waters18Cutscene.playerPathToZaria, 3f, new UnityAction(waters18Cutscene.\u003CSceneRoutine\u003Eb__6_1));
    yield return (object) waters18Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName);
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O01A, (UnityAction) null),
      (ScriptLocalization.DarkWaters18_O01B, (UnityAction) null)
    }, false);
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O02A, (UnityAction) null),
      (ScriptLocalization.DarkWaters18_O02B, (UnityAction) null)
    }, false);
    waters18Cutscene.StartCoroutine(waters18Cutscene.RoundOne());
  }

  private IEnumerator RoundOne()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O03A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O03B, (UnityAction) (() => pick = 1)),
      (ScriptLocalization.DarkWaters18_O03C, (UnityAction) (() => pick = 2))
    }, false);
    switch (pick)
    {
      case 0:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundTwoA());
        break;
      case 1:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D04, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundOne());
        break;
      case 2:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundTwoB());
        break;
    }
  }

  private IEnumerator RoundTwoA()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O05A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O05B, (UnityAction) (() => pick = 1))
    }, false);
    switch (pick)
    {
      case 0:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundThreeA());
        break;
      case 1:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D06, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundTwoA());
        break;
    }
  }

  private IEnumerator RoundThreeA()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O07A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O07B, (UnityAction) (() => pick = 1))
    }, false);
    switch (pick)
    {
      case 0:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D08, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundThreeA());
        break;
      case 1:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFourA());
        break;
    }
  }

  private IEnumerator RoundFourA()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O09A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O09B, (UnityAction) (() => pick = 1)),
      (ScriptLocalization.DarkWaters18_O09C, (UnityAction) (() => pick = 2))
    }, false);
    switch (pick)
    {
      case 0:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D10, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFourA());
        break;
      case 1:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFiveA());
        break;
      case 2:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D11, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFourA());
        break;
    }
  }

  private IEnumerator RoundFiveA()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DarkWaters18Cutscene waters18Cutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      waters18Cutscene.StartCoroutine(waters18Cutscene.End());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_HelpKarish, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator RoundTwoB()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O13A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O13B, (UnityAction) (() => pick = 1))
    }, false);
    switch (pick)
    {
      case 0:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D14, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundTwoB());
        break;
      case 1:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundThreeB());
        break;
    }
  }

  private IEnumerator RoundThreeB()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O15A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O15B, (UnityAction) (() => pick = 1))
    }, false);
    switch (pick)
    {
      case 0:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFourB());
        break;
      case 1:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D16, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundThreeB());
        break;
    }
  }

  private IEnumerator RoundFourB()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    int pick = 0;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O17A, (UnityAction) (() => pick = 0)),
      (ScriptLocalization.DarkWaters18_O17B, (UnityAction) (() => pick = 1)),
      (ScriptLocalization.DarkWaters18_O17C, (UnityAction) (() => pick = 2))
    }, false);
    switch (pick)
    {
      case 0:
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFiveB());
        break;
      case 1:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D18, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFourB());
        break;
      case 2:
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D19, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
        yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_Wrong, false);
        DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
        waters18Cutscene.StartCoroutine(waters18Cutscene.RoundFourB());
        break;
    }
  }

  private IEnumerator RoundFiveB()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DarkWaters18Cutscene waters18Cutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      waters18Cutscene.StartCoroutine(waters18Cutscene.End());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_HelpKarish, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator End()
  {
    DarkWaters18Cutscene waters18Cutscene = this;
    yield return (object) waters18Cutscene.DialogueSingle(ScriptLocalization.DarkWaters18_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters18_O21, (UnityAction) null)
    }, false);
    yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.Huh, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, hideName: true, isRefreshBust: false);
    yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters18Cutscene.zaria.Bust, waters18Cutscene.zaria._bustOffset, waters18Cutscene.zaria.NPCName, isRefreshBust: false);
    yield return (object) waters18Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters18_D24, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters18Cutscene.\u003CEnd\u003Eb__16_0), new UnityAction(((Cutscene) waters18Cutscene).Continue));
    yield return (object) waters18Cutscene.WaitForContinue();
    waters18Cutscene.Complete();
  }
}
