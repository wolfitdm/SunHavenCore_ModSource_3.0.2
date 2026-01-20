// Decompiled with JetBrains decompiler
// Type: Wish.BossRockEndCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BossRockEndCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private Camera shakeCam;
  public GameObject RockBoss;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KrustyRecruitLynn", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KrustyRecruitNathaniel", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyDefeated", true);
    Player.Instance.QuestList.AbandonQuest("PickaxePartner1Quest");
    Player.Instance.QuestList.AbandonQuest("BladeBuddy1Quest");
    Player.Instance.QuestList.AbandonQuest("PickaxePartner2Quest");
    Player.Instance.QuestList.AbandonQuest("BladeBuddy2Quest");
    Player.Instance.QuestList.AbandonQuest("PickaxePartner3Quest");
    Player.Instance.QuestList.AbandonQuest("BladeBuddy3Quest");
    BossRockController.Instance.OnDisable();
    this.RockBoss.SetActive(false);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Lynn");
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Nathaniel");
  }

  protected override IEnumerator SceneRoutine()
  {
    BossRockEndCutscene bossRockEndCutscene = this;
    UIHandler.Instance.HideAllUI();
    bossRockEndCutscene.RockBoss.SetActive(true);
    yield return (object) new WaitForSeconds(1f);
    if ((double) BossRockController.Instance.Distance > 20.0)
    {
      bossRockEndCutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
      bossRockEndCutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
      bossRockEndCutscene.cinCamera.gameObject.SetActive(true);
      bossRockEndCutscene.cinCamera.CameraRoutine();
      yield return (object) new WaitForSeconds(5f);
    }
    bossRockEndCutscene.StartCoroutine(bossRockEndCutscene.Shake(1.5f));
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Krusty);
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Krusty_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_Krusty_O1, (UnityAction) (() => { }))
    }, false);
    BossRockController.Instance.Transform();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Krusty_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_Krusty_O2, (UnityAction) (() => { }))
    }, false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitLynn") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitNathaniel"))
      bossRockEndCutscene.StartCoroutine(bossRockEndCutscene.SoloDefeat());
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitLynn") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitNathaniel"))
      bossRockEndCutscene.StartCoroutine(bossRockEndCutscene.LynnDefeat());
    else if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitLynn") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitNathaniel"))
      bossRockEndCutscene.StartCoroutine(bossRockEndCutscene.NathanielDefeat());
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitLynn") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitNathaniel"))
      bossRockEndCutscene.StartCoroutine(bossRockEndCutscene.GroupDefeat());
  }

  private IEnumerator SoloDefeat()
  {
    BossRockEndCutscene bossRockEndCutscene = this;
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_Krusty_O3, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_KrustyLeaves, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) bossRockEndCutscene).Continue));
    yield return (object) bossRockEndCutscene.WaitForContinue();
    bossRockEndCutscene.cinCamera.gameObject.SetActive(false);
    Utilities.UnlockAcheivement(5);
    bossRockEndCutscene.Complete();
  }

  private IEnumerator LynnDefeat()
  {
    BossRockEndCutscene bossRockEndCutscene = this;
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockIntro_D3, false);
    bossRockEndCutscene.LynnSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Lynn_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_DidWeDoIt, (UnityAction) (() => { }))
    }, false);
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Lynn_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_Lynn_O2, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_KrustyLeaves, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) bossRockEndCutscene).Continue));
    yield return (object) bossRockEndCutscene.WaitForContinue();
    bossRockEndCutscene.cinCamera.gameObject.SetActive(false);
    Utilities.UnlockAcheivement(6);
    bossRockEndCutscene.Complete();
  }

  private IEnumerator NathanielDefeat()
  {
    BossRockEndCutscene bossRockEndCutscene = this;
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockIntro_D3, false);
    bossRockEndCutscene.NathanielSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Nathaniel_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_DidWeDoIt, (UnityAction) (() => { }))
    }, false);
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Nathaniel_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_Nathaniel_O2, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_KrustyLeaves, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) bossRockEndCutscene).Continue));
    yield return (object) bossRockEndCutscene.WaitForContinue();
    bossRockEndCutscene.cinCamera.gameObject.SetActive(false);
    Utilities.UnlockAcheivement(6);
    bossRockEndCutscene.Complete();
  }

  private IEnumerator GroupDefeat()
  {
    BossRockEndCutscene bossRockEndCutscene = this;
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockIntro_D3, false);
    bossRockEndCutscene.NathanielSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_Nathaniel_D1, false);
    bossRockEndCutscene.LynnSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Lynn_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_DidWeDoIt, (UnityAction) (() => { }))
    }, false);
    bossRockEndCutscene.NathanielSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_Nathaniel_D3, false);
    bossRockEndCutscene.LynnSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_Lynn_D3, false);
    bossRockEndCutscene.NathanielSpeaks();
    yield return (object) bossRockEndCutscene.DialogueSingle(ScriptLocalization.BossRockEnd_Nathaniel_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossRockEnd_Nathaniel_O4, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    yield return (object) bossRockEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossRockEnd_KrustyLeaves, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) bossRockEndCutscene).Continue));
    yield return (object) bossRockEndCutscene.WaitForContinue();
    bossRockEndCutscene.cinCamera.gameObject.SetActive(false);
    Utilities.UnlockAcheivement(6);
    bossRockEndCutscene.Complete();
  }

  private void LynnSpeaks()
  {
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(BossRockController.Instance.lynnAi.LocalizedActualNPCName);
    DialogueController.Instance.SetDialogueBustVisuals(BossRockController.Instance.lynnAi.Bust, BossRockController.Instance.lynnAi._bustOffset, BossRockController.Instance.lynnAi.NPCName);
  }

  private void NathanielSpeaks()
  {
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(BossRockController.Instance.nathanielAi.LocalizedActualNPCName);
    DialogueController.Instance.SetDialogueBustVisuals(BossRockController.Instance.nathanielAi.Bust, BossRockController.Instance.nathanielAi._bustOffset, BossRockController.Instance.nathanielAi.NPCName);
  }

  private IEnumerator Shake(float duration)
  {
    this.shakeCam.orthographicSize = Player.Instance.Camera.orthographicSize;
    this.shakeCam.transform.position = this.cinCamera.transform.position;
    this.shakeCam.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.1f);
    Vector3 originalPos = this.shakeCam.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.shakeCam.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    this.shakeCam.transform.position = originalPos;
    this.shakeCam.gameObject.SetActive(false);
  }
}
