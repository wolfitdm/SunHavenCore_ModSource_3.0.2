// Decompiled with JetBrains decompiler
// Type: Wish.MushroomFestivalResultsCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MushroomFestivalResultsCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private NPCAI catherine;
  [SerializeField]
  private NPCAI claude;
  [SerializeField]
  private NPCAI iris;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    MushroomFestivalController.Instance.RemoveMushrooms();
  }

  protected override IEnumerator SceneRoutine()
  {
    MushroomFestivalResultsCutscene festivalResultsCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
    if (!MushroomFestivalController.Instance.EndGameEarly)
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 120f, new UnityAction(festivalResultsCutscene.\u003CSceneRoutine\u003Eb__5_0));
    yield return (object) festivalResultsCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) festivalResultsCutscene).Continue));
    yield return (object) festivalResultsCutscene.WaitForContinue();
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D2, false);
    if (!MushroomFestivalController.Instance.IsMiniGameWon)
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(festivalResultsCutscene.GetResultText(ScriptLocalization.MushroomFest_Event_Results_D12, MushroomFestivalMiniGame.Instance.score), false);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(festivalResultsCutscene.GetResultText(ScriptLocalization.MushroomFest_Event_Results_D3, MushroomFestivalMiniGame.Instance.CatherineScore), false);
    DialogueController.Instance.SetDialogueBustVisuals(festivalResultsCutscene.catherine.Bust, festivalResultsCutscene.catherine.NPCName);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D4, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D5, false);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(festivalResultsCutscene.GetResultText(ScriptLocalization.MushroomFest_Event_Results_D6, MushroomFestivalMiniGame.Instance.IrisScore), false);
    DialogueController.Instance.SetDialogueBustVisuals(festivalResultsCutscene.iris.Bust, festivalResultsCutscene.iris.NPCName);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D7, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D8, false);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(festivalResultsCutscene.GetResultText(ScriptLocalization.MushroomFest_Event_Results_D9, MushroomFestivalMiniGame.Instance.ClaudeScore), false);
    DialogueController.Instance.SetDialogueBustVisuals(festivalResultsCutscene.claude.Bust, festivalResultsCutscene.claude.NPCName);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Event_Results_D11, false);
    if (MushroomFestivalController.Instance.IsMiniGameWon)
    {
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(festivalResultsCutscene.GetResultText(ScriptLocalization.MushroomFest_Event_Results_D13, MushroomFestivalMiniGame.Instance.score), false);
      Player.Instance.Inventory.AddItem(4395, 1, true);
    }
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festivalResultsCutscene.\u003CSceneRoutine\u003Eb__5_1), new UnityAction(((Cutscene) festivalResultsCutscene).Continue));
    yield return (object) festivalResultsCutscene.WaitForContinue();
    festivalResultsCutscene.Complete();
  }

  private string GetResultText(string resultText, int amt)
  {
    return Regex.Replace(resultText, "1111", amt.ToString()) ?? "";
  }
}
