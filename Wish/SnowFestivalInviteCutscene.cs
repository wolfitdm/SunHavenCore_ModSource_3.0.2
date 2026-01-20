// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalInviteCutscene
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

public class SnowFestivalInviteCutscene : Cutscene
{
  [SerializeField]
  private PlayerFarmQuestManager manager;
  [SerializeField]
  private NPCAI emmett;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.StartQuest("SnowFest1Quest");
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    SnowFestivalInviteCutscene festivalInviteCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(357.8f, 123.9794f);
      Player.Instance.facingDirection = Direction.East;
      this.emmett.gameObject.SetActive(true);
      this.emmett.transform.position = new Vector3(360.63f, 123.9794f);
      this.emmett.FacingDirection = Direction.West;
    }), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
    yield return (object) festivalInviteCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.SnowFest_Invite_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnowFest_Invite_O1, (UnityAction) null)
    }, false);
    yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.SnowFest_Invite_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnowFest_Invite_O2A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.SnowFest_Invite_O23, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.SnowFest_Invite_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.SnowFest_Invite_O3_O4, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.SnowFest_Invite_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.SnowFest_Invite_O3_O4, (UnityAction) null)
      }, false);
    yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.SnowFest_Invite_D5, new List<(string, UnityAction)>()
    {
      ("Thanks Emmett!", (UnityAction) null)
    }, false);
    yield return (object) festivalInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.SnowFest_Invite_D6, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.emmett.gameObject.SetActive(false)), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
    yield return (object) festivalInviteCutscene.WaitForContinue();
    festivalInviteCutscene.Complete();
  }
}
