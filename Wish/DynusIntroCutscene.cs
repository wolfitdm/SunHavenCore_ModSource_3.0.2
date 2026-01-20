// Decompiled with JetBrains decompiler
// Type: Wish.DynusIntroCutscene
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

public class DynusIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  public NPCAI dynus;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("ConfrontingDynus5Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DynusIntroCutscene), false);
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (Player.Instance.QuestList.HasQuest("ConfrontingDynus5Quest"))
      Player.Instance.QuestList.CompleteQuest("ConfrontingDynus5Quest");
    Player.Instance.QuestList.StartQuest("ConfrontingDynus6Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DynusIntroCutscene dynusIntroCutscene = this;
    Player.Instance.SetFullPath(dynusIntroCutscene.playerPath, 2.75f, new UnityAction(((Cutscene) dynusIntroCutscene).Continue));
    yield return (object) null;
    Object.FindObjectOfType<CameraZone>()?.SetZoomLevel(Player.Instance);
    yield return (object) dynusIntroCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.DynusIntro_D01
    };
    UnityAction onComplete = new UnityAction(((Cutscene) dynusIntroCutscene).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) dynusIntroCutscene.WaitForContinue();
    int response = 0;
    dynusIntroCutscene.dynus.SetLayer(1, true);
    dynusIntroCutscene.dynus.animator.SetBool("Grunt", true);
    yield return (object) new WaitForSeconds(2f);
    dynusIntroCutscene.dynus.animator.SetBool("Grunt", false);
    dynusIntroCutscene.dynus.SetLayer(0, true);
    string str1 = "";
    string str2 = " <sprite=\"race_dialogue_human_icon\" index=0>";
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        str2 = " <sprite=\"race_dialogue_human_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Human}";
        break;
      case 1:
        str2 = " <sprite=\"race_dialogue_elf_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Elf}";
        break;
      case 2:
        str2 = " <sprite=\"race_dialogue_amari_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Amari}";
        break;
      case 3:
        str2 = " <sprite=\"race_dialogue_naga_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Naga}";
        break;
      case 4:
        str2 = " <sprite=\"race_dialogue_elemental_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Elemental}";
        break;
      case 5:
        str2 = " <sprite=\"race_dialogue_angel_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Angel}";
        break;
      case 6:
        str2 = " <sprite=\"race_dialogue_demon_icon\" index=0>";
        str1 = $"{ScriptLocalization.DynusIntro_D03A}{str2}   {ScriptLocalization.DynusIntro_D03B_Demon}";
        break;
    }
    yield return (object) dynusIntroCutscene.DialogueTreeNormal($"{str2} {str1}", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DynusIntro_O03A, (UnityAction) null),
      (ScriptLocalization.DynusIntro_O03B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.DynusIntro_D04,
      ScriptLocalization.DynusIntro_D05
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DynusIntro_O04A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.DynusIntro_O04B, (UnityAction) (() => response = 0))
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DynusIntro_O05A, (UnityAction) (() => response = 1)),
        (ScriptLocalization.DynusIntro_O05B, (UnityAction) (() => response = 1))
      }
    }, false);
    if (response == 0)
      yield return (object) dynusIntroCutscene.DialogueSingle(ScriptLocalization.DynusIntro_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DynusIntro_O04, (UnityAction) null)
      }, false);
    else
      yield return (object) dynusIntroCutscene.DialogueSingle(ScriptLocalization.DynusIntro_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DynusIntro_O04, (UnityAction) null)
      }, false);
    int temp = 0;
    yield return (object) dynusIntroCutscene.DialogueSingle(ScriptLocalization.DynusIntro_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DynusIntro_O08A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.DynusIntro_O08B, (UnityAction) (() => temp = 1))
    }, false);
    if (temp == 0)
    {
      yield return (object) dynusIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.DynusIntro_D09, true);
    }
    else
    {
      dynusIntroCutscene.dynus.SetLayer(2, true);
      dynusIntroCutscene.dynus.animator.SetBool("Laugh", true);
      yield return (object) new WaitForSeconds(2f);
      dynusIntroCutscene.dynus.animator.SetBool("Laugh", false);
      dynusIntroCutscene.dynus.SetLayer(0, true);
      yield return (object) dynusIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.DynusIntro_D10, true);
    }
    dynusIntroCutscene.Complete();
  }
}
