// Decompiled with JetBrains decompiler
// Type: Wish.ThoriansVaultStatue
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ThoriansVaultStatue : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private string keyInteractionText;
  [Header("Graphics")]
  [SerializeField]
  private MeshGenerator mGen;
  [SerializeField]
  private Sprite[] statueSprites;
  [Header("Direction")]
  [SerializeField]
  private Direction directionNeeded;
  private Direction directionSet;
  private int action;
  [Header("Quest Progress")]
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private string progressTrigger;
  [SerializeField]
  private string progressIncrement;
  [Header("Progress Completion")]
  [SerializeField]
  private string overallProgressTrigger;

  public static event Action<string, string> OnOverallProgressComplete;

  public int Order => 100;

  public void Initialize()
  {
    this.mGen = this.GetComponentInChildren<MeshGenerator>();
    bool flag = false;
    if ((UnityEngine.Object) this.quest != (UnityEngine.Object) null && !string.IsNullOrEmpty(this.progressTrigger))
    {
      Quest quest = Player.Instance.QuestList.GetQuest(this.quest.name);
      byte[] numArray;
      if (quest != null && quest.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null)
      {
        if (numArray.Length >= 4)
          flag = (double) BitConverter.ToSingle(numArray, 0) >= 1.0;
        else if (numArray.Length == 1)
          flag = numArray[0] > (byte) 0;
      }
    }
    if (flag)
    {
      this.SetSpriteByDirection(this.directionNeeded);
      this.directionSet = this.directionNeeded;
    }
    else
    {
      List<Direction> directionList = new List<Direction>()
      {
        Direction.North,
        Direction.South,
        Direction.East,
        Direction.West
      };
      directionList.Remove(this.directionNeeded);
      Direction direction = directionList[UnityEngine.Random.Range(0, directionList.Count)];
      this.SetSpriteByDirection(direction);
      this.directionSet = direction;
    }
    this.mGen.GenerateMesh();
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (this.AreAllStatuesAligned())
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.ThoriansVault_Examinable02
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      Direction directionSet = this.directionSet;
      if (directionSet == this.directionNeeded)
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          ScriptLocalization.ThoriansVault_Examinable03
        };
        UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
        instance.PushDialogue(dialogue, onComplete);
      }
      else
      {
        string vaultExaminable01 = ScriptLocalization.ThoriansVault_Examinable01;
        Dictionary<int, Response> dictionary = this.BuildDialogueResponses(directionSet);
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          vaultExaminable01
        };
        dialogue.responses = dictionary;
        UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
        instance.PushDialogue(dialogue, onComplete);
      }
    }
  }

  public virtual void InteractionAction()
  {
    Direction direction;
    switch (this.action)
    {
      case 1:
        direction = Direction.North;
        break;
      case 2:
        direction = Direction.South;
        break;
      case 3:
        direction = Direction.East;
        break;
      case 4:
        direction = Direction.West;
        break;
      default:
        return;
    }
    if (this.directionSet == this.directionNeeded && direction == this.directionNeeded)
      return;
    this.directionSet = direction;
    this.SetSpriteByDirection(direction);
    this.mGen.GenerateMesh();
    if (this.directionNeeded == this.directionSet)
    {
      if ((UnityEngine.Object) this.quest != (UnityEngine.Object) null && !string.IsNullOrEmpty(this.progressTrigger))
      {
        Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
        if (!string.IsNullOrEmpty(this.progressIncrement))
          Player.Instance.QuestList.GetQuest(this.quest.name).SetProgress(this.progressIncrement, Player.Instance.QuestList.GetQuest(this.quest.name).GetProgress(this.progressIncrement) + 1f);
      }
      this.CheckAndSetOverallProgressComplete();
    }
    else
    {
      if (!((UnityEngine.Object) this.quest != (UnityEngine.Object) null) || string.IsNullOrEmpty(this.progressTrigger))
        return;
      Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(0.0f);
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(0.0f);
    }
  }

  private void SetSpriteByDirection(Direction direction)
  {
    switch (direction)
    {
      case Direction.North:
        this.mGen.sprite = this.statueSprites[0];
        break;
      case Direction.South:
        this.mGen.sprite = this.statueSprites[1];
        break;
      case Direction.East:
        this.mGen.sprite = this.statueSprites[2];
        break;
      case Direction.West:
        this.mGen.sprite = this.statueSprites[3];
        break;
    }
  }

  private bool AreAllStatuesAligned()
  {
    if ((UnityEngine.Object) this.quest == (UnityEngine.Object) null || string.IsNullOrEmpty(this.overallProgressTrigger))
      return false;
    Quest quest = Player.Instance.QuestList.GetQuest(this.quest.name);
    return quest != null && this.IsProgressComplete(quest, this.overallProgressTrigger);
  }

  private Dictionary<int, Response> BuildDialogueResponses(Direction currentDirection)
  {
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    int key = 1;
    if (currentDirection != Direction.North)
    {
      dictionary[key] = new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_R1),
        action = (UnityAction) (() =>
        {
          this.action = 1;
          this.InteractionAction();
        })
      };
      ++key;
    }
    if (currentDirection != Direction.South)
    {
      dictionary[key] = new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_D4),
        action = (UnityAction) (() =>
        {
          this.action = 2;
          this.InteractionAction();
        })
      };
      ++key;
    }
    if (currentDirection != Direction.East)
    {
      dictionary[key] = new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_R2),
        action = (UnityAction) (() =>
        {
          this.action = 3;
          this.InteractionAction();
        })
      };
      ++key;
    }
    if (currentDirection != Direction.West)
    {
      dictionary[key] = new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_R3),
        action = (UnityAction) (() =>
        {
          this.action = 4;
          this.InteractionAction();
        })
      };
      ++key;
    }
    dictionary[key] = new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_04),
      action = (UnityAction) (() => { })
    };
    return dictionary;
  }

  private void CheckAndSetOverallProgressComplete()
  {
    if (string.IsNullOrEmpty(this.overallProgressTrigger))
      return;
    Quest quest = Player.Instance.QuestList.GetQuest(this.quest.name);
    if (quest == null || this.IsProgressComplete(quest, this.overallProgressTrigger) || !this.IsQuestReadyToTurnIn(quest))
      return;
    this.SetOverallProgressComplete(quest);
  }

  private bool IsQuestReadyToTurnIn(Quest currentQuest)
  {
    if (currentQuest == null || (UnityEngine.Object) this.quest == (UnityEngine.Object) null)
      return false;
    if (this.quest.questProgressRequirements != null && this.quest.questProgressRequirements.Count > 0)
    {
      foreach (QuestRequirement progressRequirement in this.quest.questProgressRequirements)
      {
        if (!progressRequirement.CheckForCompletion(currentQuest, (TextMeshProUGUI) null))
          return false;
      }
      return true;
    }
    List<string> stringList = new List<string>();
    foreach (string key in currentQuest.progress.Keys)
    {
      if (key != this.overallProgressTrigger)
        stringList.Add(key);
    }
    if (stringList.Count == 0)
      return false;
    foreach (string trigger in stringList)
    {
      if (!this.IsProgressComplete(currentQuest, trigger))
        return false;
    }
    return true;
  }

  private bool IsProgressComplete(Quest currentQuest, string trigger)
  {
    byte[] numArray;
    if (currentQuest == null || string.IsNullOrEmpty(trigger) || !currentQuest.progress.TryGetValue(trigger, out numArray) || numArray == null)
      return false;
    if (numArray.Length >= 4)
      return (double) BitConverter.ToSingle(numArray, 0) >= 1.0;
    return numArray.Length == 1 && numArray[0] > (byte) 0;
  }

  private void SetOverallProgressComplete(Quest currentQuest)
  {
    currentQuest.progress[this.overallProgressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.overallProgressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.overallProgressTrigger, true);
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox((string) null);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.ThoriansVault_Examinable02
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => "Seeya."),
              action = (UnityAction) (() => { })
            }
          }
        }
      }, (UnityAction) (() => { }));
    }));
    Player.Instance.QuestList.CompleteQuest(this.quest.name);
    Action<string, string> progressComplete = ThoriansVaultStatue.OnOverallProgressComplete;
    if (progressComplete == null)
      return;
    progressComplete(this.quest.name, this.overallProgressTrigger);
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.graphics.position + new Vector3(1.25f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          LocalizationManager.GetTranslation(this.keyInteractionText)
        },
        canInteract = true
      };
    }
  }
}
