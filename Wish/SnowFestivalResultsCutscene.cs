// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalResultsCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SnowFestivalResultsCutscene : Cutscene
{
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI darius;
  [SerializeField]
  private GameObject bernardGO;
  [SerializeField]
  private GameObject cinCamera01;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    SnowFestivalResultsCutscene festivalResultsCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festivalResultsCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) festivalResultsCutscene).Continue));
    yield return (object) festivalResultsCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D1, false);
    if (SnowFestivalController.Instance.IsLuciaTeamWon)
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D2, false);
      DialogueController.Instance.SetDialogueBustVisuals(festivalResultsCutscene.lucia.Bust, festivalResultsCutscene.lucia.NPCName);
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D4, false);
    }
    else if (SnowFestivalController.Instance.IsDariusTeamWon)
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D3, false);
      DialogueController.Instance.SetDialogueBustVisuals(festivalResultsCutscene.darius.Bust, festivalResultsCutscene.darius.NPCName);
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D5, false);
    }
    if (SnowFestivalController.Instance.IsMiniGameWon)
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D6, false);
    }
    else
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
      yield return (object) festivalResultsCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Event_Results_D7, false);
    }
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festivalResultsCutscene.\u003CSceneRoutine\u003Eb__5_1), new UnityAction(((Cutscene) festivalResultsCutscene).Continue));
    yield return (object) festivalResultsCutscene.WaitForContinue();
    festivalResultsCutscene.Complete();
  }
}
