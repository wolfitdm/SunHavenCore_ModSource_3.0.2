// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalInviteCutscene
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

public class GardenFestivalInviteCutscene : Cutscene
{
  [SerializeField]
  private PlayerFarmQuestManager manager;
  [SerializeField]
  private NPCAI catherine;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    GardenFestivalInviteCutscene festivalInviteCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(357.8f, 123.9794f);
      Player.Instance.facingDirection = Direction.East;
      this.catherine = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", new Vector3(360.63f, 123.9794f, 0.0f), "2playerfarm");
      this.catherine.FacingDirection = Direction.West;
    }), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
    yield return (object) festivalInviteCutscene.WaitForContinue();
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Married") && progressStringCharacter == "Catherine")
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDialogueBustVisuals(festivalInviteCutscene.catherine.Bust, festivalInviteCutscene.catherine.NPCName);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Married_Invite_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Married_Invite_O1, (UnityAction) null),
        (ScriptLocalization.GardenFest_Invite_O1B, (UnityAction) null)
      }, false);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Married_Invite_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Invite_O2A, (UnityAction) (() => response = 1)),
        (ScriptLocalization.GardenFest_Invite_O2B, (UnityAction) (() => response = 2))
      }, false);
      if (response == 1)
        yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D3, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WhatDoYouNeed, (UnityAction) null)
        }, false);
      else if (response == 2)
        yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D4, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WhatDoYouNeed, (UnityAction) null)
        }, false);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Invite_O5, (UnityAction) null)
      }, false);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D6, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Invite_O6, (UnityAction) null)
      }, false);
      yield return (object) festivalInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Married_Invite_D3, true);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.catherine)), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
      yield return (object) festivalInviteCutscene.WaitForContinue();
      festivalInviteCutscene.Complete();
    }
    else
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDialogueBustVisuals(festivalInviteCutscene.catherine.Bust, festivalInviteCutscene.catherine.NPCName);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatIsIt, (UnityAction) null),
        (ScriptLocalization.GardenFest_Invite_O1B, (UnityAction) null)
      }, false);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Invite_O2A, (UnityAction) (() => response = 1)),
        (ScriptLocalization.GardenFest_Invite_O2B, (UnityAction) (() => response = 2))
      }, false);
      if (response == 1)
        yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D3, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WhatDoYouNeed, (UnityAction) null)
        }, false);
      else if (response == 2)
        yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D4, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WhatDoYouNeed, (UnityAction) null)
        }, false);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Invite_O5, (UnityAction) null)
      }, false);
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.GardenFest_Invite_D6, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GardenFest_Invite_O6, (UnityAction) null)
      }, false);
      yield return (object) festivalInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Invite_D7, true);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.catherine)), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
      yield return (object) festivalInviteCutscene.WaitForContinue();
      festivalInviteCutscene.Complete();
    }
  }
}
