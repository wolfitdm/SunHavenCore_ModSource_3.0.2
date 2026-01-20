// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters16Cutscene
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

public class DarkWaters16Cutscene : Cutscene
{
  private NPCAI guard01;
  private NPCAI guard02;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> playerPathToBD;
  [Header("Guard Walk Paths")]
  [SerializeField]
  private List<PathDescription> guard01PathToPlayer;
  [SerializeField]
  private List<PathDescription> guard01PathToExit;
  [SerializeField]
  private List<PathDescription> guard02PathToPlayer;
  [SerializeField]
  private List<PathDescription> guard02PathToExit;

  public override void Initialize()
  {
    base.Initialize();
    if ((bool) (Object) Player.Instance)
      this.FixQuests();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.FixQuests);
  }

  private void FixQuests()
  {
    if (!Player.Instance.QuestList.HasQuest("DarkWaters16Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters16Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters16Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters17Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneWhirlpoolLocked", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsGNQSlug", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters16Cutscene waters16Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_0), new UnityAction(((Cutscene) waters16Cutscene).Continue));
    yield return (object) waters16Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int id = Player.Instance.Inventory.Items[51].item.ID();
    if (id != 0)
    {
      Player.Instance.Inventory.RemoveItemAt(51);
      Player.Instance.Inventory.AddItem(id);
    }
    Player.Instance.Inventory.AddItemToSpecificSlot(5024, 1, 51);
    Player.Instance.PlayerInventory.SetHatDisableTemporarily();
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.PlayerInventory.SetHatEnabledTemporarily();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters16Cutscene.DialogueSingle(ScriptLocalization.DarkWaters16_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters16_O01A, (UnityAction) null),
      (ScriptLocalization.DarkWaters16_O01B, (UnityAction) null),
      (ScriptLocalization.DarkWaters16_O01C, (UnityAction) null),
      (ScriptLocalization.DarkWaters16_O01D, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(waters16Cutscene.playerPathToWhirlpool, 3f, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_1));
    Player.Instance.JumpRopeJump(4f);
    yield return (object) waters16Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters16Cutscene.playerPathToBD[0].location, "UnderwaterWhirlpool", onLoad: new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_2));
    yield return (object) waters16Cutscene.WaitForContinue();
    yield return (object) waters16Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters16_D02, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_3), new UnityAction(((Cutscene) waters16Cutscene).Continue));
    yield return (object) waters16Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    waters16Cutscene.guard01._pathMoveSpeed = 4f;
    waters16Cutscene.guard02._pathMoveSpeed = 4f;
    // ISSUE: reference to a compiler-generated method
    waters16Cutscene.guard01.SetFullPath(waters16Cutscene.guard01PathToPlayer, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_4), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    waters16Cutscene.guard02.SetFullPath(waters16Cutscene.guard02PathToPlayer, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_5), 0.0f, true);
    Player.Instance.facingDirection = Direction.East;
    yield return (object) waters16Cutscene.WaitForContinue();
    yield return (object) waters16Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BrinestoneDeepsGuard);
    yield return (object) waters16Cutscene.DialogueSingle(ScriptLocalization.DarkWaters16_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters16_O03A, (UnityAction) null),
      (ScriptLocalization.DarkWaters16_O03B, (UnityAction) null)
    }, false);
    yield return (object) waters16Cutscene.DialogueSingle(ScriptLocalization.DarkWaters16_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters16_O04, (UnityAction) null)
    }, false);
    yield return (object) waters16Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters16_D05, true);
    waters16Cutscene.guard01._pathMoveSpeed = 3f;
    waters16Cutscene.guard02._pathMoveSpeed = 3f;
    // ISSUE: reference to a compiler-generated method
    waters16Cutscene.guard01.SetFullPath(waters16Cutscene.guard01PathToExit, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_6), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    waters16Cutscene.guard02.SetFullPath(waters16Cutscene.guard02PathToExit, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_7), 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters16Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters16_D06, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters16Cutscene.\u003CSceneRoutine\u003Eb__14_8), new UnityAction(((Cutscene) waters16Cutscene).Continue));
    yield return (object) waters16Cutscene.WaitForContinue();
    waters16Cutscene.Complete();
  }
}
