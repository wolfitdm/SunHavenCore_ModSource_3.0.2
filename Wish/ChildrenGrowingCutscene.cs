// Decompiled with JetBrains decompiler
// Type: Wish.ChildrenGrowingCutscene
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

public class ChildrenGrowingCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private HouseChildrenRooms houseChildrenRooms;
  [SerializeField]
  private OpenKidCharacterCreator kidUI;
  private NPCAI kid;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKid;
  [Header("Kid Walk Paths")]
  [SerializeField]
  private List<PathDescription> kidPathToPlayer;

  public override void Complete()
  {
    this.ExitCutscene();
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    this.kidUI.OpenUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ChildrenGrowingCutscene childrenGrowingCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(childrenGrowingCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) childrenGrowingCutscene).Continue));
    yield return (object) childrenGrowingCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) childrenGrowingCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenGrowing_D1, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(childrenGrowingCutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) childrenGrowingCutscene).Continue));
    yield return (object) childrenGrowingCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) childrenGrowingCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ChildrenGrowing_O1, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(childrenGrowingCutscene.\u003CSceneRoutine\u003Eb__7_2), new UnityAction(((Cutscene) childrenGrowingCutscene).Continue));
    yield return (object) childrenGrowingCutscene.WaitForContinue();
    childrenGrowingCutscene.Complete();
  }
}
