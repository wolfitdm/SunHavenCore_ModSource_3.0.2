// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene11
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

public class PathToNelvariCutscene11 : Cutscene
{
  [SerializeField]
  protected GameObject barrier;
  [SerializeField]
  protected ManaInfusable friend;
  [SerializeField]
  protected NPCAI salix;

  private void OnEnable() => this.friend.onInfuse += new UnityAction(((Cutscene) this).Begin);

  public override void Initialize()
  {
    base.Initialize();
    this.salix.gameObject.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this._cutsceneProgress.progressID));
    this.friend.gameObject.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this._cutsceneProgress.progressID) && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PathToNelvariCutscene10"));
  }

  private void OnDisable() => this.friend.onInfuse -= new UnityAction(((Cutscene) this).Begin);

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Cutscene.WithinMultipartCutscene = false;
    this.barrier.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene11 nelvariCutscene11 = this;
    nelvariCutscene11.barrier.SetActive(true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene11).Continue));
    yield return (object) nelvariCutscene11.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(292.9583f, 202.8807f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Salix);
    yield return (object) nelvariCutscene11.DialogueSingle(ScriptLocalization.PathToNelvari11_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari11_O01, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ulmus);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D02, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Salix);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ulmus);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D04, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Salix);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ulmus);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Salix);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ulmus);
    yield return (object) nelvariCutscene11.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari11_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Salix);
    yield return (object) nelvariCutscene11.DialogueSingle(ScriptLocalization.PathToNelvari11_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari11_O09A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari11_O09B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ulmus);
    yield return (object) nelvariCutscene11.DialogueSingle(ScriptLocalization.PathToNelvari11_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari11_O10A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari11_O10B, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene11.DialogueSingle(ScriptLocalization.PathToNelvari11_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThankYou, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene11).Continue));
    yield return (object) nelvariCutscene11.WaitForContinue();
    nelvariCutscene11.salix.gameObject.SetActive(false);
    nelvariCutscene11.friend.gameObject.SetActive(false);
    Player.Instance.QuestList.CompleteQuest("PathToNelvari24Quest", new UnityAction(((Cutscene) nelvariCutscene11).Continue));
    yield return (object) nelvariCutscene11.WaitForContinue();
    nelvariCutscene11.Complete();
  }
}
