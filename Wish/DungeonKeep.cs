// Decompiled with JetBrains decompiler
// Type: Wish.DungeonKeep
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DungeonKeep : NPCInteractable
{
  [SerializeField]
  private CombatDungeon dungeon;
  [SerializeField]
  private GameObject floor1Portal;
  [SerializeField]
  private GameObject floor11Portal;
  [SerializeField]
  private GameObject floor21Portal;

  protected override DialogueNode GetDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D9
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Ryder_O2),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetEnterDialogue());
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WhatIsThisPlace),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetWhatIsThisPlaceDialogue());
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Ryder_O1),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetTreasureChestsDialogue());
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Ryder_O6),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetItsNothingDialogue());
            })
          }
        }
      }
    };
  }

  protected DialogueNode GetEnterDialogue()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CompletedDungeonForTheDay"))
      return new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Ryder_D4
        }
      };
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D5
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Ryder_O5),
            action = (UnityAction) (() =>
            {
              this.dungeon.OpenGate();
              this.floor1Portal.SetActive(true);
              this.floor11Portal.SetActive(false);
              this.floor21Portal.SetActive(false);
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetStartDialogue());
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Ryder_O3),
            action = (UnityAction) (() =>
            {
              this.dungeon.OpenGate();
              this.floor1Portal.SetActive(false);
              this.floor11Portal.SetActive(true);
              this.floor21Portal.SetActive(false);
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetStartDialogue());
            }),
            enabled = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor10")
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Ryder_O4),
            action = (UnityAction) (() =>
            {
              this.dungeon.OpenGate();
              this.floor1Portal.SetActive(false);
              this.floor11Portal.SetActive(false);
              this.floor21Portal.SetActive(true);
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetStartDialogue());
            }),
            enabled = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor20")
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ChangedMyMind),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetChangedMindDialogue());
            })
          }
        }
      }
    };
  }

  protected DialogueNode GetWhatIsThisPlaceDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D12
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetWhoAreYouDialogue());
            })
          }
        }
      }
    };
  }

  protected DialogueNode GetWhoAreYouDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D7
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks)
          }
        }
      }
    };
  }

  protected DialogueNode GetTreasureChestsDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D13
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks)
          }
        }
      }
    };
  }

  protected DialogueNode GetItsNothingDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D8
      }
    };
  }

  protected DialogueNode GetStartDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D2
      }
    };
  }

  protected DialogueNode GetChangedMindDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Ryder_D6
      }
    };
  }
}
