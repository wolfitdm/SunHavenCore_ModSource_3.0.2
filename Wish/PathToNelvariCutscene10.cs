// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene10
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

public class PathToNelvariCutscene10 : Cutscene
{
  [SerializeField]
  protected GameObject barrier;
  [SerializeField]
  protected GameObject plant;
  [SerializeField]
  protected NPCAI salix;

  private void OnEnable()
  {
    this.barrier.SetActive(false);
    this.plant.SetActive(false);
  }

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari23Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene10 nelvariCutscene10 = this;
    nelvariCutscene10.barrier.SetActive(true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene10).Continue));
    yield return (object) nelvariCutscene10.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(292.9583f, 202.8807f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    nelvariCutscene10.plant.SetActive(true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Salix);
    nelvariCutscene10.salix.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.PathToNelvari10_D01
      }
    });
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O02, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O03, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O04, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene10.DialogueTreeNormal(ScriptLocalization.PathToNelvari10_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O05A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari10_O05B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.PathToNelvari10_D06,
      ScriptLocalization.PathToNelvari10_D07
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PathToNelvari10_O07, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PathToNelvari10_O07, (UnityAction) null)
      }
    }, false);
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O08, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O09, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O10, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene10.DialogueSingle(ScriptLocalization.PathToNelvari10_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari10_O11, (UnityAction) null)
    }, true);
    nelvariCutscene10.Complete();
  }
}
