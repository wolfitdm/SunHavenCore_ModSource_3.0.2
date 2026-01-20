// Decompiled with JetBrains decompiler
// Type: Wish.CatherineAndKittyAmariCutscene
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

public class CatherineAndKittyAmariCutscene : Cutscene
{
  [SerializeField]
  private GameObject birdFeathers;
  [SerializeField]
  private GameObject birdFeatherSparkles;
  [SerializeField]
  private GameObject cinCam1;
  [SerializeField]
  private GameObject cinCam2;
  [SerializeField]
  private GameObject tnpcs;
  [Header("Catherine")]
  private NPCAI catherine;
  [SerializeField]
  private List<PathDescription> catherinePath;
  [Header("Kitty")]
  private NPCAI kitty;
  [SerializeField]
  private List<PathDescription> kittyPath;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 19 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (CatherineAndKittyAmariCutscene)))
      this.birdFeathers.SetActive(true);
    else
      this.birdFeathers.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    CatherineAndKittyAmariCutscene kittyAmariCutscene = this;
    UIHandler.Instance.HideAllUI();
    kittyAmariCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kittyAmariCutscene.\u003CSceneRoutine\u003Eb__12_0), new UnityAction(((Cutscene) kittyAmariCutscene).Continue));
    yield return (object) kittyAmariCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.catherine.Bust, kittyAmariCutscene.catherine.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.catherine.Bust, kittyAmariCutscene.catherine.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.catherine.Bust, kittyAmariCutscene.catherine.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.catherine.Bust, kittyAmariCutscene.catherine.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D9, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.catherine.Bust, kittyAmariCutscene.catherine.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse($"{ScriptLocalization.CatherineAndKittyAmari_D11}[]{ScriptLocalization.CatherineAndKittyAmari_D12}", true);
    DialogueController.Instance.ResetDialogue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.None, false);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.catherine.Bust, kittyAmariCutscene.catherine.NPCName);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D15, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(kittyAmariCutscene.\u003CSceneRoutine\u003Eb__12_1));
    yield return (object) kittyAmariCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(kittyAmariCutscene.kitty.Bust, kittyAmariCutscene.kitty.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D16, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(kittyAmariCutscene.\u003CSceneRoutine\u003Eb__12_2));
    yield return (object) kittyAmariCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kittyAmariCutscene.DialogueSingleNoResponse(ScriptLocalization.CatherineAndKittyAmari_D17, true);
    kittyAmariCutscene.Complete();
  }
}
