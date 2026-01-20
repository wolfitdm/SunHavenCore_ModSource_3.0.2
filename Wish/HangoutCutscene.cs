// Decompiled with JetBrains decompiler
// Type: Wish.HangoutCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class HangoutCutscene : Cutscene
{
  [SerializeField]
  private string NPCname;
  [SerializeField]
  private PathDescription playerLocation;
  [SerializeField]
  private PathDescription npcLocation;
  [SerializeField]
  private Direction playerFacingDirection;
  [SerializeField]
  private Direction npcFacingDirection;
  [SerializeField]
  private List<Race> extraRaceDialogue;
  [SerializeField]
  private List<DialogueChain> dialogueChain = new List<DialogueChain>();
  [SerializeField]
  private List<DialogueChain> demonDialogueChain = new List<DialogueChain>();
  private List<DialogueChain> angelDialogueChain = new List<DialogueChain>();
  private List<DialogueChain> elfDialogueChain = new List<DialogueChain>();
  private List<DialogueChain> amariDialogueChain = new List<DialogueChain>();
  private List<DialogueChain> elementalDialogueChain = new List<DialogueChain>();
  private List<DialogueChain> nagaDialogueChain = new List<DialogueChain>();
  private NPCAI npc;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.npc);
  }

  protected override IEnumerator SceneRoutine()
  {
    HangoutCutscene hangoutCutscene1 = this;
    Vector2 playerOriginalLocation = (Vector2) Player.Instance.transform.position;
    string originalScene = ScenePortalManager.ActiveSceneName;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerLocation.location, hangoutCutscene1.playerLocation.sceneToLoadString, onLoad: new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__15_0));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisualsOptimized(hangoutCutscene1.NPCname);
    List<DialogueChain> currentDialogueChain = hangoutCutscene1.dialogueChain;
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 1:
        if (hangoutCutscene1.extraRaceDialogue != null && hangoutCutscene1.extraRaceDialogue.Contains(Race.Elf))
        {
          currentDialogueChain = hangoutCutscene1.elfDialogueChain;
          break;
        }
        break;
      case 2:
        if (hangoutCutscene1.extraRaceDialogue != null && hangoutCutscene1.extraRaceDialogue.Contains(Race.Amari))
        {
          currentDialogueChain = hangoutCutscene1.amariDialogueChain;
          break;
        }
        break;
      case 3:
        if (hangoutCutscene1.extraRaceDialogue != null && hangoutCutscene1.extraRaceDialogue.Contains(Race.Naga))
        {
          currentDialogueChain = hangoutCutscene1.nagaDialogueChain;
          break;
        }
        break;
      case 4:
        if (hangoutCutscene1.extraRaceDialogue != null && hangoutCutscene1.extraRaceDialogue.Contains(Race.Elemental))
        {
          currentDialogueChain = hangoutCutscene1.elementalDialogueChain;
          break;
        }
        break;
      case 5:
        if (hangoutCutscene1.extraRaceDialogue != null && hangoutCutscene1.extraRaceDialogue.Contains(Race.Angel))
        {
          currentDialogueChain = hangoutCutscene1.angelDialogueChain;
          break;
        }
        break;
      case 6:
        if (hangoutCutscene1.extraRaceDialogue != null && hangoutCutscene1.extraRaceDialogue.Contains(Race.Demon))
        {
          currentDialogueChain = hangoutCutscene1.demonDialogueChain;
          break;
        }
        break;
    }
    for (int i = 0; i < currentDialogueChain.Count; ++i)
    {
      HangoutCutscene hangoutCutscene = hangoutCutscene1;
      DialogueChain dialogue = currentDialogueChain[i];
      List<string> stringList1 = new List<string>();
      List<string> stringList2 = new List<string>();
      List<string> stringList3 = new List<string>();
      List<string> stringList4 = new List<string>();
      string opener1 = LocalizeText.TranslateText(dialogue.keyOpener, dialogue.opener);
      for (int index = 0; index < dialogue.options.Count; ++index)
        stringList1.Add(LocalizeText.TranslateText(dialogue.options[index].keyDialogue, dialogue.options[index].dialogue));
      for (int index = 0; index < dialogue.finalOptions.Count; ++index)
        stringList2.Add(LocalizeText.TranslateText(dialogue.finalOptions[index].keyDialogue, dialogue.finalOptions[index].dialogue));
      for (int index = 0; index < dialogue.responsesHangout.Count; ++index)
        stringList3.Add(LocalizeText.TranslateText(dialogue.responsesHangout[index].keyResponse, dialogue.responsesHangout[index].response));
      for (int index = 0; index < dialogue.finalResponsesHangout.Count; ++index)
        stringList4.Add(LocalizeText.TranslateText(dialogue.finalResponsesHangout[index].keyResponse, dialogue.finalResponsesHangout[index].response));
      switch (dialogue.dialogueType)
      {
        case DialogueTreeType.Single:
          if (dialogue.options.Count >= 2)
          {
            HangoutCutscene hangoutCutscene2 = hangoutCutscene1;
            string opener2 = opener1;
            List<(string, UnityAction)> options = new List<(string, UnityAction)>();
            options.Add((stringList1[0], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.options[0].relationshipIncrease);
              if (dialogue.options[0].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[0].emote);
            })));
            options.Add((stringList1[1], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.options[1].relationshipIncrease);
              if (dialogue.options[1].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[1].emote);
            })));
            int num = i == currentDialogueChain.Count - 1 ? 1 : 0;
            yield return (object) hangoutCutscene2.DialogueSingle(opener2, options, num != 0);
            break;
          }
          HangoutCutscene hangoutCutscene3 = hangoutCutscene1;
          string opener3 = opener1;
          List<(string, UnityAction)> options1 = new List<(string, UnityAction)>();
          options1.Add((stringList1[0], (UnityAction) (() =>
          {
            hangoutCutscene.npc.AddRelationship((float) dialogue.options[0].relationshipIncrease);
            if (dialogue.options[0].dateNPC)
              hangoutCutscene.npc.DatePlayer();
            DialogueController.Instance.Emote(dialogue.options[0].emote);
          })));
          int num1 = i == currentDialogueChain.Count - 1 ? 1 : 0;
          yield return (object) hangoutCutscene3.DialogueSingle(opener3, options1, num1 != 0);
          break;
        case DialogueTreeType.SingleWithResponse:
          if (dialogue.options.Count >= 2)
          {
            yield return (object) hangoutCutscene1.DialogueSingleWithResponse(opener1, new List<(string, UnityAction)>()
            {
              (stringList1[0], (UnityAction) (() =>
              {
                hangoutCutscene.npc.AddRelationship((float) dialogue.options[0].relationshipIncrease);
                if (dialogue.options[0].dateNPC)
                  hangoutCutscene.npc.DatePlayer();
                DialogueController.Instance.Emote(dialogue.options[0].emote);
              })),
              (stringList1[1], (UnityAction) (() =>
              {
                hangoutCutscene.npc.AddRelationship((float) dialogue.options[1].relationshipIncrease);
                if (dialogue.options[1].dateNPC)
                  hangoutCutscene.npc.DatePlayer();
                DialogueController.Instance.Emote(dialogue.options[1].emote);
              }))
            }, new List<string>()
            {
              stringList3[0],
              stringList3[1]
            }, false);
            break;
          }
          yield return (object) hangoutCutscene1.DialogueSingleWithResponse(opener1, new List<(string, UnityAction)>()
          {
            (stringList1[0], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.options[0].relationshipIncrease);
              if (dialogue.options[0].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[0].emote);
            }))
          }, new List<string>() { stringList3[0] }, false);
          break;
        case DialogueTreeType.DoubleTree:
          HangoutCutscene hangoutCutscene4 = hangoutCutscene1;
          string opener4 = opener1;
          List<(string, UnityAction)> options2 = new List<(string, UnityAction)>();
          options2.Add((stringList1[0], (UnityAction) (() =>
          {
            hangoutCutscene.npc.AddRelationship((float) dialogue.options[0].relationshipIncrease);
            if (dialogue.options[0].dateNPC)
              hangoutCutscene.npc.DatePlayer();
            DialogueController.Instance.Emote(dialogue.options[0].emote);
          })));
          options2.Add((dialogue.options[1].dialogue, (UnityAction) (() =>
          {
            hangoutCutscene.npc.AddRelationship((float) dialogue.options[1].relationshipIncrease);
            if (dialogue.options[1].dateNPC)
              hangoutCutscene.npc.DatePlayer();
            DialogueController.Instance.Emote(dialogue.options[1].emote);
          })));
          List<string> responses = new List<string>();
          responses.Add(stringList3[0]);
          responses.Add(stringList3[1]);
          List<List<(string, UnityAction)>> options1_1 = new List<List<(string, UnityAction)>>();
          options1_1.Add(new List<(string, UnityAction)>()
          {
            (stringList2[0], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.finalOptions[0].relationshipIncrease);
              if (dialogue.options[0].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[0].emote);
            })),
            (stringList2[1], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.finalOptions[1].relationshipIncrease);
              if (dialogue.options[1].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[1].emote);
            }))
          });
          options1_1.Add(new List<(string, UnityAction)>()
          {
            (stringList2[2], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.finalOptions[2].relationshipIncrease);
              if (dialogue.options[2].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[2].emote);
            })),
            (stringList2[3], (UnityAction) (() =>
            {
              hangoutCutscene.npc.AddRelationship((float) dialogue.finalOptions[3].relationshipIncrease);
              if (dialogue.options[3].dateNPC)
                hangoutCutscene.npc.DatePlayer();
              DialogueController.Instance.Emote(dialogue.options[3].emote);
            }))
          });
          List<List<string>> closingResponses1 = new List<List<string>>();
          closingResponses1.Add(new List<string>()
          {
            stringList4[0],
            stringList4[1]
          });
          closingResponses1.Add(new List<string>()
          {
            stringList4[2],
            stringList4[3]
          });
          int num2 = i == currentDialogueChain.Count - 1 ? 1 : 0;
          yield return (object) hangoutCutscene4.DialogueTreeChain(opener4, options2, responses, options1_1, closingResponses1, num2 != 0);
          break;
      }
      DialogueController.Instance.Emote(dialogue.emote);
    }
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(playerOriginalLocation, originalScene, onLoad: new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__15_1));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }

  private void HangoutMusic()
  {
    RecordData recordData = (RecordData) null;
    int itemId = 0;
    switch (this.NPCname)
    {
      case "Anne":
        itemId = 2226;
        break;
      case "Catherine":
        itemId = 2215;
        break;
      case "Claude":
        itemId = 2219;
        break;
      case "Darius":
        itemId = 2221;
        break;
      case "Donovan":
        itemId = 2222;
        break;
      case "Elyssia":
        itemId = 2239;
        break;
      case "Iris":
        itemId = 2224;
        break;
      case "Jun":
        itemId = 2218;
        break;
      case "Kai":
        itemId = 2231;
        break;
      case "Karish":
        itemId = 2236;
        break;
      case "Kitty":
        itemId = 2212;
        break;
      case "Liam":
        itemId = 2214;
        break;
      case "Lucia":
        itemId = 2213;
        break;
      case "Lucius":
        itemId = 2213;
        break;
      case "Lynn":
        itemId = 2216;
        break;
      case "Miyeon":
        itemId = 2233;
        break;
      case "Nathaniel":
        itemId = 2217;
        break;
      case "Shang":
        itemId = 2234;
        break;
      case "Thorian":
        itemId = 2240;
        break;
      case "Vaan":
        itemId = 2225;
        break;
      case "Vivi":
        itemId = 2232;
        break;
      case "Wesley":
        itemId = 2230;
        break;
      case "Wornhardt":
        itemId = 2220;
        break;
      case "Xyla":
        itemId = 2223;
        break;
      case "Zaria":
        itemId = 2237;
        break;
    }
    Database.GetData<RecordData>(itemId, (Action<RecordData>) (data =>
    {
      recordData = data;
      recordData.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, recordData.recordVolume)));
    }));
  }
}
