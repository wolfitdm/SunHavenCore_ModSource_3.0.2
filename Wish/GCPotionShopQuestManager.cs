// Decompiled with JetBrains decompiler
// Type: Wish.GCPotionShopQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GCPotionShopQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  private NPCAI robert;
  private NPCAI masterOfPotions;
  [SerializeField]
  private GameObject potioncraftTome;
  [Header("Potioncraft Mini Game")]
  [SerializeField]
  private PotioncraftCutscene potioncraftCutscene;
  private int phase;
  private string prompt;
  private string keyPrompt;
  [SerializeField]
  private Animator cauldronAnimator;
  [Header("Cauldron Phases")]
  [SerializeField]
  private CauldronPhase[] cauldronPhases;
  [Header("Dialogue")]
  [SerializeField]
  private string correctIngredientDialogue = ScriptLocalization.Potioncraft_Examinable06;
  [SerializeField]
  private string keyCorrectIngredientDialogue;
  [SerializeField]
  private string incorrectIngredientDialogue = ScriptLocalization.Potioncraft_Examinable07;
  [SerializeField]
  private string keyIncorrectIngredientDialogue;

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PotioncraftCutscene"))
      this.cauldronAnimator.Play("Idle");
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedPotionShop"))
    {
      this.UpdateRobertDialogue();
      this.UpdateMasterOfPotionsDialogue();
    }
    this.potioncraftTome.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("RequiredReadingCutscene"));
  }

  public int Order => 1000;

  private void UpdateRobertDialogue()
  {
    this.robert = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(ScriptLocalization.NPCName_Robert);
    this.robert.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Robert_OL2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NoProblem),
            action = (UnityAction) (() => this.robert.EndInteract(0))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.robert.EndInteract(0))
          }
        }
      }
    });
  }

  private void UpdateMasterOfPotionsDialogue()
  {
    this.masterOfPotions = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(ScriptLocalization.NPCName_MasterOfPotions);
    int num = Player.Instance.QuestList.HasQuest("CatherinesKnowledgeQuest") ? 1 : (Player.Instance.QuestList.HasQuest("WritingTheBookQuest") ? 1 : 0);
    bool flag = Player.Instance.QuestList.HasQuest("PotioncraftQuest");
    if (num != 0)
      this.masterOfPotions.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_MasterOfPotions_OL2
        },
        responses = new Dictionary<int, Response>()
        {
          {
            0,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NoProblem),
              action = (UnityAction) (() => this.masterOfPotions.EndInteract(0))
            }
          },
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => this.masterOfPotions.EndInteract(0))
            }
          }
        }
      });
    else if (flag)
      this.masterOfPotions.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_MasterOfPotions_OL3
        }
      });
    else
      this.masterOfPotions.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_MasterOfPotions_OL1
        },
        responses = new Dictionary<int, Response>()
        {
          {
            0,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NoProblem),
              action = (UnityAction) (() => this.masterOfPotions.EndInteract(0))
            }
          },
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => this.masterOfPotions.EndInteract(0))
            }
          }
        }
      });
  }

  public void CancelMasterOfPotionsDialogueOverride()
  {
    this.masterOfPotions.CancelDialogueOverride();
    this.robert.CancelDialogueOverride();
  }

  public static string[] GetPossibleIngredients()
  {
    return new string[6]
    {
      "Corn",
      "Frog",
      "Egg",
      "Starfish",
      "Watermelon",
      "Wheat"
    };
  }

  public void AddIngredient(string ingredientName)
  {
    PlayerInput.DisableInput("potioncraftcauldron");
    Debug.Log((object) ("Adding ingredient: " + ingredientName));
    string outcome;
    if (this.phase < this.cauldronPhases.Length && this.cauldronPhases[this.phase] != null && string.Equals(ingredientName, this.cauldronPhases[this.phase].RequiredIngredient, StringComparison.OrdinalIgnoreCase))
    {
      outcome = LocalizeText.TranslateText(this.keyCorrectIngredientDialogue, this.correctIngredientDialogue);
      this.StartCoroutine(this.UpdatePhase(outcome));
    }
    else
    {
      outcome = LocalizeText.TranslateText(this.keyIncorrectIngredientDialogue, this.incorrectIngredientDialogue);
      DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.OutcomeDialogue(outcome, (UnityAction) (() =>
      {
        PlayerInput.EnableInput("potioncraftcauldron");
        UIHandler.Instance.ShowAllUI();
      }))));
    }
  }

  private void OutcomeDialogue(string outcome, UnityAction onDialogueClose = null)
  {
    DialogueController.Instance.SetDefaultBox();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>() { outcome };
    UnityAction onComplete = onDialogueClose;
    instance.PushDialogue(dialogue, onComplete);
  }

  public IEnumerator UpdatePhase(string outcome)
  {
    switch (this.phase)
    {
      case 0:
        this.cauldronAnimator.Play("Fade_To_Green");
        break;
      case 1:
        this.cauldronAnimator.Play("Fade_To_Orange");
        break;
      case 2:
        this.cauldronAnimator.Play("Fade_To_Red");
        break;
      case 3:
        this.cauldronAnimator.Play("Fade_To_Purple");
        break;
    }
    PlayerInput.EnableInput("potioncraftcauldron");
    yield return (object) new WaitForSeconds(1.5f);
    if (this.phase != 3)
    {
      this.OutcomeDialogue(outcome, (UnityAction) (() => UIHandler.Instance.ShowAllUI()));
      ++this.phase;
    }
    else
      this.potioncraftCutscene.Begin();
  }

  public (string, string) GetPrompt()
  {
    if (this.phase < this.cauldronPhases.Length && this.cauldronPhases[this.phase] != null)
    {
      this.prompt = this.cauldronPhases[this.phase].Prompt;
      this.keyPrompt = this.cauldronPhases[this.phase].KeyPrompt;
    }
    return (this.prompt, this.keyPrompt);
  }
}
