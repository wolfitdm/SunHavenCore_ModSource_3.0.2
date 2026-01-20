// Decompiled with JetBrains decompiler
// Type: Wish.LuciaAndBernardTeaCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LuciaAndBernardTeaCutscene : Cutscene
{
  [SerializeField]
  private GameObject teaCupTrigger;
  [SerializeField]
  private GameObject teaCup;
  [SerializeField]
  private GameObject cinCam;
  [Header("Lucia")]
  private NPCAI lucia;
  [SerializeField]
  private List<PathDescription> luciaPath;
  [Header("Bernard")]
  private NPCAI bernard;
  [SerializeField]
  private List<PathDescription> bernardPath;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 21 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (LuciaAndBernardTeaCutscene)))
    {
      this.teaCupTrigger.SetActive(true);
      this.teaCup.SetActive(false);
    }
    else
    {
      this.teaCupTrigger.SetActive(false);
      this.teaCup.SetActive(true);
    }
  }

  protected override IEnumerator SceneRoutine()
  {
    LuciaAndBernardTeaCutscene bernardTeaCutscene = this;
    UIHandler.Instance.HideAllUI();
    bernardTeaCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(bernardTeaCutscene.\u003CSceneRoutine\u003Eb__10_0), new UnityAction(((Cutscene) bernardTeaCutscene).Continue));
    yield return (object) bernardTeaCutscene.WaitForContinue();
    yield return (object) bernardTeaCutscene.WaitForContinue();
    bernardTeaCutscene.bernard.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D2, false);
    bernardTeaCutscene.teaCup.SetActive(true);
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Happy, false);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D3, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D5, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D7, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D9, false);
    bernardTeaCutscene.bernard.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D11, false);
    bernardTeaCutscene.bernard.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(bernardTeaCutscene.lucia.Bust, bernardTeaCutscene.lucia.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Happy, false);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D16, false);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(bernardTeaCutscene.\u003CSceneRoutine\u003Eb__10_1));
    yield return (object) bernardTeaCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) bernardTeaCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciaAndBernardTea_D17, true);
    bernardTeaCutscene.Complete();
  }

  private void InitializeNPCs()
  {
    this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this.luciaPath[0].location);
    this.lucia.FacingDirection = Direction.South;
    this.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", (Vector3) this.bernardPath[0].location);
    this.bernard.FacingDirection = Direction.South;
  }

  private void DestroyNPCs()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.bernard);
  }
}
