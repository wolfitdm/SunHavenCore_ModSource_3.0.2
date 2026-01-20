// Decompiled with JetBrains decompiler
// Type: Wish.TheCaseContinuesCutscene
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

public class TheCaseContinuesCutscene : Cutscene
{
  [SerializeField]
  private GCInnLobbyQuestManager questManager;
  [SerializeField]
  private NPCAI thorian;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheCaseContinuesQuest");
    this.questManager.SetThorianDialogue();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheCaseContinuesCutscene continuesCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.thorian = this.questManager.Thorian;
      this.thorian.QuestNotReadyToTurnIn();
      Player.Instance.Transform.position = new Vector3(403.9f, 212.0142f, 0.0f);
      Player.Instance.facingDirection = Direction.East;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) continuesCutscene).Continue));
    yield return (object) continuesCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(continuesCutscene.thorian.Bust, continuesCutscene.thorian.NPCName);
    yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCaseContinues_O01a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheCaseContinues_O01b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheCaseContinues_O0203, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheCaseContinues_O0203, (UnityAction) null)
      }, false);
    yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCaseContinues_O04, (UnityAction) null)
    }, false);
    yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCaseContinues_O05a, (UnityAction) null),
      (ScriptLocalization.TheCaseContinues_O05b, (UnityAction) null)
    }, false);
    yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCaseContinues_O06, (UnityAction) null)
    }, false);
    yield return (object) continuesCutscene.DialogueSingle(ScriptLocalization.TheCaseContinues_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCaseContinues_O07a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheCaseContinues_O07b, (UnityAction) (() => response = 2)),
      (ScriptLocalization.TheCaseContinues_O07c, (UnityAction) (() => response = 3))
    }, false);
    string opener = "";
    switch (response)
    {
      case 1:
        opener = ScriptLocalization.TheCaseContinues_D08;
        break;
      case 2:
        opener = ScriptLocalization.TheCaseContinues_D09;
        break;
      case 3:
        opener = ScriptLocalization.TheCaseContinues_D10;
        break;
    }
    yield return (object) continuesCutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossCraftingBundleReward_O08, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) continuesCutscene.WaitForContinue();
    continuesCutscene.Complete();
  }
}
