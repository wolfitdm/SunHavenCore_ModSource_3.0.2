// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalMiniGameEndCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GardenFestivalMiniGameEndCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private NPCAI catherine;
  [SerializeField]
  private GameObject npcs;
  [SerializeField]
  private GameObject[] planterSeeds;
  [SerializeField]
  private GameObject[] planterFlowers;
  [SerializeField]
  private AudioClip _SFX_Sparkle;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  private string GetResultText(string resultText, int amt)
  {
    return Regex.Replace(resultText, "1111", amt.ToString()) ?? "";
  }

  protected override IEnumerator SceneRoutine()
  {
    GardenFestivalMiniGameEndCutscene miniGameEndCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (GardenFestivalController.Instance.IsPestGameWon)
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(miniGameEndCutscene.GetResultText(ScriptLocalization.GardenFest_Event_Results_D10, GardenFestivalPestMiniGame.Instance.score), true);
    else
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(miniGameEndCutscene.GetResultText(ScriptLocalization.GardenFest_Event_Results_D11, GardenFestivalPestMiniGame.Instance.score), true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(miniGameEndCutscene.\u003CSceneRoutine\u003Eb__9_0), new UnityAction(((Cutscene) miniGameEndCutscene).Continue));
    yield return (object) miniGameEndCutscene.WaitForContinue();
    if (GardenFestivalController.Instance.IsPestGameWon)
    {
      DialogueController.Instance.SetDialogueBustVisuals(miniGameEndCutscene.catherine.Bust, miniGameEndCutscene.catherine.NPCName);
      yield return (object) miniGameEndCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Results_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Event_Results_O1, (UnityAction) null)
      }, false);
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D2, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D3, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D4, false);
      DialogueController.Instance.SetDialogueBustVisuals(miniGameEndCutscene.catherine.Bust, miniGameEndCutscene.catherine.NPCName);
      yield return (object) miniGameEndCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Results_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LetsDoIt, (UnityAction) null)
      }, true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(miniGameEndCutscene.\u003CSceneRoutine\u003Eb__9_1), new UnityAction(((Cutscene) miniGameEndCutscene).Continue));
      yield return (object) miniGameEndCutscene.WaitForContinue();
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D12, false);
      AudioManager.Instance.PlayAudio(miniGameEndCutscene._SFX_Sparkle, 1f);
      yield return (object) new WaitForSeconds(1f);
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D13, true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(miniGameEndCutscene.\u003CSceneRoutine\u003Eb__9_2), new UnityAction(((Cutscene) miniGameEndCutscene).Continue));
      yield return (object) miniGameEndCutscene.WaitForContinue();
      miniGameEndCutscene.Complete();
    }
    else
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDialogueBustVisuals(miniGameEndCutscene.catherine.Bust, miniGameEndCutscene.catherine.NPCName);
      yield return (object) miniGameEndCutscene.DialogueSingle(ScriptLocalization.GardenFest_Event_Results_D7, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Event_Results_O7, (UnityAction) null)
      }, false);
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D8, (bool) (Object) miniGameEndCutscene.transform);
      yield return (object) new WaitForSeconds(0.25f);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(miniGameEndCutscene.\u003CSceneRoutine\u003Eb__9_3), new UnityAction(((Cutscene) miniGameEndCutscene).Continue));
      yield return (object) miniGameEndCutscene.WaitForContinue();
      yield return (object) miniGameEndCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Event_Results_D9, true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(miniGameEndCutscene.\u003CSceneRoutine\u003Eb__9_4), new UnityAction(((Cutscene) miniGameEndCutscene).Continue));
      yield return (object) miniGameEndCutscene.WaitForContinue();
      miniGameEndCutscene.Complete();
    }
  }
}
