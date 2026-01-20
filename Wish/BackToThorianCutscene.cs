// Decompiled with JetBrains decompiler
// Type: Wish.BackToThorianCutscene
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

public class BackToThorianCutscene : Cutscene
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
    Player.Instance.QuestList.CompleteQuest("BackToThorianQuest");
    this.questManager.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    BackToThorianCutscene toThorianCutscene = this;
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
    }), new UnityAction(((Cutscene) toThorianCutscene).Continue));
    yield return (object) toThorianCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(toThorianCutscene.thorian.Bust, toThorianCutscene.thorian.NPCName);
    yield return (object) toThorianCutscene.DialogueSingle(ScriptLocalization.BackToThorian_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToThorian_O01, (UnityAction) null)
    }, false);
    yield return (object) toThorianCutscene.DialogueSingle(ScriptLocalization.BackToThorian_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToThorian_O02, (UnityAction) null)
    }, false);
    yield return (object) toThorianCutscene.DialogueSingle(ScriptLocalization.BackToThorian_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToThorian_O03, (UnityAction) null)
    }, false);
    yield return (object) toThorianCutscene.DialogueSingle(ScriptLocalization.BackToThorian_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToThorian_O04, (UnityAction) null)
    }, false);
    yield return (object) toThorianCutscene.DialogueSingle(ScriptLocalization.BackToThorian_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToThorian_O05a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.BackToThorian_O05b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) toThorianCutscene.DialogueSingleNoResponse(ScriptLocalization.BackToThorian_D06, true);
    else if (response == 2)
      yield return (object) toThorianCutscene.DialogueSingleNoResponse(ScriptLocalization.BackToThorian_D07, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) toThorianCutscene.WaitForContinue();
    toThorianCutscene.Complete();
  }
}
