// Decompiled with JetBrains decompiler
// Type: Wish.WhatAnAnomalyCutscene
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

public class WhatAnAnomalyCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private NPCAI cloaked_Thorian;
  [SerializeField]
  private List<PathDescription> cloaked_ThorianPath;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("WhatAnAnomalyQuest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedMageDistrict", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    WhatAnAnomalyCutscene anAnomalyCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Object.FindObjectOfType<GCTrainInteriorEntranceQuestManager>()?.TurnOffElyssiaQuestMaker();
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(0.0f, 0.0f, 0.0f));
      this.elyssia.FacingDirection = Direction.South;
      Player.Instance.Transform.position = new Vector3(448.0833f, 462.6246f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) anAnomalyCutscene).Continue));
    yield return (object) anAnomalyCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(anAnomalyCutscene.elyssia.Bust, anAnomalyCutscene.elyssia.NPCName);
    yield return (object) anAnomalyCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatAnAnomaly_O01A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.WhatAnAnomaly_O01B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) anAnomalyCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatAnAnomaly_O03, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) anAnomalyCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatAnAnomaly_O03, (UnityAction) null)
      }, false);
    yield return (object) anAnomalyCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D05, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(156.125f, 164f, 0.0f), "GCInteriorGrandMetro", onFade: (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      this.visionCam.SetActive(true);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      Player.Instance.HideGraphics();
    }), onLoad: new UnityAction(((Cutscene) anAnomalyCutscene).Continue), fadeType: SceneFadeType.Fade);
    yield return (object) anAnomalyCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    anAnomalyCutscene.cloaked_Thorian.SetFullPath(anAnomalyCutscene.cloaked_ThorianPath, new UnityAction(((Cutscene) anAnomalyCutscene).Continue), 0.0f, true);
    yield return (object) anAnomalyCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_MysteryFigure);
    yield return (object) anAnomalyCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, true);
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) anAnomalyCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D06, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(448.0833f, 462.6246f, 0.0f), "GCTrainInteriorEntrance", onFade: (UnityAction) (() =>
    {
      this.cinCam.SetActive(true);
      this.visionCam.SetActive(false);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
      Player.Instance.ShowGraphics();
    }), onLoad: new UnityAction(((Cutscene) anAnomalyCutscene).Continue), fadeType: SceneFadeType.Fade);
    yield return (object) anAnomalyCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.Emote(EmoteType.Happy);
    DialogueController.Instance.SetDialogueBustVisuals(anAnomalyCutscene.elyssia.Bust, anAnomalyCutscene.elyssia.NPCName);
    yield return (object) anAnomalyCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D07, false);
    yield return (object) anAnomalyCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatAnAnomaly_O08, (UnityAction) null)
    }, false);
    yield return (object) anAnomalyCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatAnAnomaly_O09, (UnityAction) null)
    }, false);
    yield return (object) anAnomalyCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Quest_CatherinesPlan_FarewellText_00, (UnityAction) null)
    }, false);
    yield return (object) anAnomalyCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D11, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      GCTrainInteriorEntranceQuestManager objectOfType = Object.FindObjectOfType<GCTrainInteriorEntranceQuestManager>();
      if ((Object) objectOfType != (Object) null)
        objectOfType.TurnOffAllTriggers();
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) anAnomalyCutscene.WaitForContinue();
    anAnomalyCutscene.Complete();
  }
}
