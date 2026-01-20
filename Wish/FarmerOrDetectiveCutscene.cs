// Decompiled with JetBrains decompiler
// Type: Wish.FarmerOrDetectiveCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FarmerOrDetectiveCutscene : Cutscene
{
  [SerializeField]
  private GCTrainInteriorEntranceQuestManager gcTrainInteriorEntranceQuestManager;
  private NPCAI elyssia;
  [SerializeField]
  private GameObject cinCam;
  private bool askedAboutCase;
  private bool askedAboutHelping;
  private bool askedAboutSuspicious;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("FarmerOrDetectiveQuest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (FarmerOrDetectiveCutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("FarmerOrDetectiveQuest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedGCApartment", true);
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      this.gcTrainInteriorEntranceQuestManager.UpdateQuestStates();
      this.gcTrainInteriorEntranceQuestManager.ToggleDebriefingCutsceneTrigger(true);
    }));
  }

  protected override IEnumerator SceneRoutine()
  {
    FarmerOrDetectiveCutscene detectiveCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(detectiveCutscene.\u003CSceneRoutine\u003Eb__8_0), new UnityAction(((Cutscene) detectiveCutscene).Continue));
    yield return (object) detectiveCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(detectiveCutscene.elyssia.Bust, detectiveCutscene.elyssia.NPCName);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O01, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingleNoResponse(ScriptLocalization.FarmerOrDetective_D02, false);
    detectiveCutscene.StartCoroutine("Questions");
  }

  private IEnumerator Questions()
  {
    FarmerOrDetectiveCutscene detectiveCutscene = this;
    List<(string, UnityAction)> options = new List<(string, UnityAction)>();
    if (!detectiveCutscene.askedAboutCase)
    {
      // ISSUE: reference to a compiler-generated method
      options.Add((ScriptLocalization.FarmerOrDetective_O03A, new UnityAction(detectiveCutscene.\u003CQuestions\u003Eb__9_0)));
    }
    if (!detectiveCutscene.askedAboutHelping)
    {
      // ISSUE: reference to a compiler-generated method
      options.Add((ScriptLocalization.FarmerOrDetective_O03B, new UnityAction(detectiveCutscene.\u003CQuestions\u003Eb__9_1)));
    }
    if (!detectiveCutscene.askedAboutSuspicious)
    {
      // ISSUE: reference to a compiler-generated method
      options.Add((ScriptLocalization.FarmerOrDetective_O03C, new UnityAction(detectiveCutscene.\u003CQuestions\u003Eb__9_2)));
    }
    // ISSUE: reference to a compiler-generated method
    options.Add((ScriptLocalization.FarmerOrDetective_O03D, new UnityAction(detectiveCutscene.\u003CQuestions\u003Eb__9_3)));
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D03, options, false);
  }

  private IEnumerator AskAboutCase()
  {
    FarmerOrDetectiveCutscene detectiveCutscene = this;
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O04, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ISee, new UnityAction(detectiveCutscene.\u003CAskAboutCase\u003Eb__10_0))
    }, false);
  }

  private IEnumerator AskAboutHelping()
  {
    FarmerOrDetectiveCutscene detectiveCutscene = this;
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O06, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ISee, new UnityAction(detectiveCutscene.\u003CAskAboutHelping\u003Eb__11_0))
    }, false);
  }

  private IEnumerator AskAboutSuspicious()
  {
    FarmerOrDetectiveCutscene detectiveCutscene = this;
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O08, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O09, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O10, new UnityAction(detectiveCutscene.\u003CAskAboutSuspicious\u003Eb__12_0))
    }, false);
  }

  private IEnumerator AdvanceQuest()
  {
    FarmerOrDetectiveCutscene detectiveCutscene = this;
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O11, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O12, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O13, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O14, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon2_O09A, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Alright, (UnityAction) null)
    }, false);
    yield return (object) detectiveCutscene.DialogueSingleNoResponse(ScriptLocalization.FarmerOrDetective_D17, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MageCristus);
    yield return (object) detectiveCutscene.DialogueSingle(ScriptLocalization.Quest_SpeakToCristusQuest_EndText, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Quest_SpeakToCristusQuest_FarewellText, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(detectiveCutscene.elyssia.Bust, detectiveCutscene.elyssia.NPCName);
    yield return (object) detectiveCutscene.DialogueSingleNoResponse(ScriptLocalization.FarmerOrDetective_D20, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(detectiveCutscene.\u003CAdvanceQuest\u003Eb__13_0));
  }
}
