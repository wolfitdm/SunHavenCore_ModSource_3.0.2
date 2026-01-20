// Decompiled with JetBrains decompiler
// Type: Wish.PetFestRaceFinishCutscene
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

public class PetFestRaceFinishCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCamera01;
  [SerializeField]
  private GameObject bernardGO;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI anne;
  [SerializeField]
  private NPCAI jun;
  [SerializeField]
  private NPCAI lucia;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PetFestRaceFinishCutscene raceFinishCutscene = this;
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.ResetDialogue();
    if (PetFestPetRace.Instance.IsPlayerInLastPlace)
    {
      yield return (object) new WaitForSeconds(0.5f);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D8, false);
    }
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(raceFinishCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) raceFinishCutscene).Continue));
    yield return (object) raceFinishCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    if (PetFestController.Instance.IsPlayerGameWon)
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D1, false);
    else if (PetFestController.Instance.AnneIsWinner)
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D2, false);
    else if (PetFestController.Instance.JunIsWinner)
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D3, false);
    else if (PetFestController.Instance.LuciaIsWinner)
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D4, false);
    yield return (object) new WaitForSeconds(0.5f);
    if (PetFestController.Instance.IsPlayerGameWon)
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D5, false);
    else
      yield return (object) raceFinishCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Results_D7, false);
    switch (PetFestPetRace.Instance.PlayerPetName)
    {
      case "Blitz":
        Player.Instance.Inventory.AddItem(13330, 1, true);
        break;
      case "Zipps":
        Player.Instance.Inventory.AddItem(13331, 1, true);
        break;
      case "Dashie":
        Player.Instance.Inventory.AddItem(13332, 1, true);
        break;
      case "Miles":
        Player.Instance.Inventory.AddItem(13333, 1, true);
        break;
    }
    yield return (object) raceFinishCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Results_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Results_O6, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(raceFinishCutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) raceFinishCutscene).Continue));
    yield return (object) raceFinishCutscene.WaitForContinue();
    raceFinishCutscene.Complete();
  }
}
