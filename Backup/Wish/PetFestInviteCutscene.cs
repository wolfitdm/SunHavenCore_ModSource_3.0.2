// Decompiled with JetBrains decompiler
// Type: Wish.PetFestInviteCutscene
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

public class PetFestInviteCutscene : Cutscene
{
  [SerializeField]
  private PlayerFarmQuestManager manager;
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private List<PathDescription> emmettPath;
  [SerializeField]
  private List<PathDescription> emmettExitPath;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject petEgg;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    PetFestInviteCutscene festInviteCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festInviteCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) festInviteCutscene).Continue));
    yield return (object) festInviteCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) festInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Invite_D1, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festInviteCutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) festInviteCutscene).Continue));
    yield return (object) festInviteCutscene.WaitForContinue();
    festInviteCutscene.emmett.SetFullPath(festInviteCutscene.emmettPath, new UnityAction(((Cutscene) festInviteCutscene).Continue), 0.0f, true);
    yield return (object) festInviteCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.PetFest_Invite_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Invite_O2, (UnityAction) null)
    }, false);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.PetFest_Invite_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Invite_O3A, (UnityAction) null),
      (ScriptLocalization.PetFest_Invite_O3B, (UnityAction) null)
    }, false);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.PetFest_Invite_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Invite_O4, (UnityAction) null)
    }, false);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.PetFest_Invite_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Invite_O5, (UnityAction) null)
    }, false);
    yield return (object) festInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Invite_D6, true);
    festInviteCutscene.emmett.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.25f);
    festInviteCutscene.petEgg.SetActive(false);
    festInviteCutscene.emmett.SetFullPath(festInviteCutscene.emmettExitPath, new UnityAction(((Cutscene) festInviteCutscene).Continue), 0.0f, true);
    yield return (object) festInviteCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festInviteCutscene.\u003CSceneRoutine\u003Eb__7_2), new UnityAction(((Cutscene) festInviteCutscene).Continue));
    yield return (object) festInviteCutscene.WaitForContinue();
    festInviteCutscene.Complete();
  }
}
