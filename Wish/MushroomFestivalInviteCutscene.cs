// Decompiled with JetBrains decompiler
// Type: Wish.MushroomFestivalInviteCutscene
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

public class MushroomFestivalInviteCutscene : Cutscene
{
  [SerializeField]
  private PlayerFarmQuestManager manager;
  [SerializeField]
  private NPCAI cordi;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    MushroomFestivalInviteCutscene festivalInviteCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(367.8f, 123.9794f);
      Player.Instance.facingDirection = Direction.North;
      this.cordi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordi", new Vector3(367.73f, 126f, 0.0f), "2playerfarm");
      this.cordi.FacingDirection = Direction.South;
    }), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
    yield return (object) festivalInviteCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MushroomFest_Cordi_Name);
    yield return (object) festivalInviteCutscene.DialogueSingle(ScriptLocalization.MushroomFest_Invite_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MushroomFest_Invite_O1A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.MushroomFest_Invite_O1B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) festivalInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Invite_D2, false);
    else if (response == 2)
      yield return (object) festivalInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.MushroomFest_Invite_D3, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cordi)), new UnityAction(((Cutscene) festivalInviteCutscene).Continue));
    yield return (object) festivalInviteCutscene.WaitForContinue();
    festivalInviteCutscene.Complete();
  }
}
