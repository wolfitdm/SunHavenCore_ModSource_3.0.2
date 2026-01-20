// Decompiled with JetBrains decompiler
// Type: Wish.PotioncraftCutscene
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

public class PotioncraftCutscene : Cutscene
{
  [SerializeField]
  private GCPotionShopQuestManager questManager;
  [SerializeField]
  private Animator cauldronAnimator;
  [Header("Cams")]
  [SerializeField]
  private GameObject cinCam1;
  [SerializeField]
  private GameObject cinCam2;
  private NPCAI potionMaster;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("PotioncraftQuest");
    this.questManager.CancelMasterOfPotionsDialogueOverride();
  }

  protected override IEnumerator SceneRoutine()
  {
    PotioncraftCutscene potioncraftCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) potioncraftCutscene.DialogueSingleNoResponse(ScriptLocalization.Potioncraft_D01, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.potionMaster = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Master of Potions", new Vector3(133.3f, 291.2f, 0.0f));
      this.potionMaster.FacingDirection = Direction.South;
      Player.Instance.gameObject.transform.position = new Vector3(133.3f, 288f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.SetActive(true);
    }), new UnityAction(((Cutscene) potioncraftCutscene).Continue));
    yield return (object) potioncraftCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MasterOfPotions);
    yield return (object) potioncraftCutscene.DialogueSingleNoResponse(ScriptLocalization.Potioncraft_D02, true);
    potioncraftCutscene.cauldronAnimator.Play("Bubble");
    yield return (object) new WaitForSeconds(4f);
    yield return (object) potioncraftCutscene.DialogueSingleNoResponse(ScriptLocalization.Potioncraft_D03, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.potionMaster.transform.position = new Vector3(145.5833f, 283.0195f, 0.0f);
      this.potionMaster.FacingDirection = Direction.South;
      Player.Instance.transform.position = new Vector3(145.5833f, 280.4857f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.SetActive(false);
      this.cinCam2.SetActive(true);
    }), new UnityAction(((Cutscene) potioncraftCutscene).Continue));
    yield return (object) potioncraftCutscene.WaitForContinue();
    yield return (object) potioncraftCutscene.DialogueSingle(ScriptLocalization.Potioncraft_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O36A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Potioncraft_O04, (UnityAction) (() => response = 2))
    }, false);
    string opener = "";
    switch (response)
    {
      case 1:
        opener = ScriptLocalization.Potioncraft_D05;
        break;
      case 2:
        opener = ScriptLocalization.Potioncraft_D06;
        break;
    }
    yield return (object) potioncraftCutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Potioncraft_O06, (UnityAction) null)
    }, false);
    yield return (object) potioncraftCutscene.DialogueSingleNoResponse(ScriptLocalization.Potioncraft_D07, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.potionMaster);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedPotionShop", true);
      this.cinCam2.SetActive(false);
      this.questManager.Initialize();
      this.Continue();
    }));
    yield return (object) potioncraftCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) potioncraftCutscene.DialogueSingleNoResponse(ScriptLocalization.Potioncraft_D08, true);
    potioncraftCutscene.Complete();
  }
}
