// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters2Cutscene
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

public class DarkWaters2Cutscene : Cutscene
{
  private NPCAI karish;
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
  private List<PathDescription> playerPathToThrone;
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [Header("Guard01 Walk Paths")]
  [SerializeField]
  private List<PathDescription> guard01PathToPlayer;
  [Header("Guard02 Walk Paths")]
  [SerializeField]
  private List<PathDescription> guard02PathToPlayer;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters2Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters2Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters2Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestonePalaceUnlocked", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters2Cutscene darkWaters2Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      Player.Instance.transform.position = (Vector3) this.playerPathToThrone[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.guard01 = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("BrinestoneGuard01", new Vector3(0.0f, 0.0f, 0.0f));
      this.guard01.FacingDirection = Direction.South;
      this.guard02 = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("BrinestoneGuard02", new Vector3(0.0f, 0.0f, 0.0f));
      this.guard02.FacingDirection = Direction.South;
    }), new UnityAction(((Cutscene) darkWaters2Cutscene).Continue));
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(darkWaters2Cutscene.playerPathToThrone, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters2Cutscene.DialogueSingle(ScriptLocalization.DarkWaters02_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters02_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters02_O01B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.DarkWaters02_O01C, (UnityAction) (() => response = 2)),
      (ScriptLocalization.DarkWaters02_O01D, (UnityAction) (() => response = 3))
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    string opener = "";
    switch (response)
    {
      case 0:
        opener = $"{ScriptLocalization.DarkWaters02_D02} {ScriptLocalization.DarkWaters02_D02A}";
        break;
      case 1:
        opener = $"{ScriptLocalization.DarkWaters02_D02} {ScriptLocalization.DarkWaters02_D02B}";
        break;
      case 2:
        opener = $"{ScriptLocalization.DarkWaters02_D02} {ScriptLocalization.DarkWaters02_D02C}";
        break;
      case 3:
        opener = $"{ScriptLocalization.DarkWaters02_D02} {ScriptLocalization.DarkWaters02_D02D}";
        break;
    }
    yield return (object) darkWaters2Cutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters02_O02, (UnityAction) null)
    }, false);
    yield return (object) darkWaters2Cutscene.DialogueSingle(ScriptLocalization.DarkWaters02_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ImPlayer, (UnityAction) null),
      (ScriptLocalization.DarkWaters02_O03B, (UnityAction) null)
    }, false);
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        opener = $" <sprite=\"race_dialogue_human_icon\" index=0> {ScriptLocalization.DarkWaters02_D04B}";
        break;
      case 1:
        opener = $" <sprite=\"race_dialogue_elf_icon\" index=0> {ScriptLocalization.DarkWaters02_D04B}";
        break;
      case 2:
        opener = $" <sprite=\"race_dialogue_amari_icon\" index=0> {ScriptLocalization.DarkWaters02_D04B}";
        break;
      case 3:
        opener = $" <sprite=\"race_dialogue_naga_icon\" index=0> {ScriptLocalization.DarkWaters02_D04B}";
        break;
      case 4:
        opener = $" <sprite=\"race_dialogue_elemental_icon\" index=0>  {ScriptLocalization.DarkWaters02_D04D}";
        break;
      case 5:
        opener = $" <sprite=\"race_dialogue_angel_icon\" index=0>  {ScriptLocalization.DarkWaters02_D04A}";
        break;
      case 6:
        opener = $" <sprite=\"race_dialogue_demon_icon\" index=0>  {ScriptLocalization.DarkWaters02_D04C}";
        break;
    }
    yield return (object) darkWaters2Cutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters02_O04A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters02_O04B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        opener = ScriptLocalization.DarkWaters02_D05A;
        break;
      case 1:
        opener = ScriptLocalization.DarkWaters02_D05B;
        break;
    }
    yield return (object) darkWaters2Cutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O54, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Jabbu);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D09, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Jabbu);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D13, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D14, true);
    darkWaters2Cutscene.guard01.SetFullPath(darkWaters2Cutscene.guard01PathToPlayer, (UnityAction) (() =>
    {
      this.guard01.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) new WaitForSeconds(0.75f);
    darkWaters2Cutscene.guard02.SetFullPath(darkWaters2Cutscene.guard02PathToPlayer, (UnityAction) (() =>
    {
      this.guard02.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D15, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) darkWaters2Cutscene).Continue));
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D16, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darkWaters2Cutscene.playerPathToKarish[0].location, "UnderwaterCity", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard01);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard02);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.South;
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    darkWaters2Cutscene.karish.SetFullPath(darkWaters2Cutscene.karishPathToPlayer, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters2Cutscene.karish.Bust, darkWaters2Cutscene.karish._bustOffset, darkWaters2Cutscene.karish.NPCName);
    yield return (object) darkWaters2Cutscene.DialogueSingle(ScriptLocalization.DarkWaters02_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters02_O17A, (UnityAction) null),
      (ScriptLocalization.DarkWaters02_O17B, (UnityAction) null)
    }, false);
    yield return (object) darkWaters2Cutscene.DialogueSingle(ScriptLocalization.DarkWaters02_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters02_D18A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters02_D18B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        opener = ScriptLocalization.DarkWaters02_D19A;
        break;
      case 1:
        opener = ScriptLocalization.DarkWaters02_D19B;
        break;
    }
    yield return (object) darkWaters2Cutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters02_O19, (UnityAction) null)
    }, false);
    yield return (object) darkWaters2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D20, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.cinCamera03.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) darkWaters2Cutscene).Continue));
    yield return (object) darkWaters2Cutscene.WaitForContinue();
    darkWaters2Cutscene.Complete();
  }
}
