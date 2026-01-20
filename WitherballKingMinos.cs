// Decompiled with JetBrains decompiler
// Type: WitherballKingMinos
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class WitherballKingMinos : MonoBehaviour
{
  public static WitherballKingMinos Instance;
  [SerializeField]
  private NPCAI minos;

  private void Awake() => WitherballKingMinos.Instance = this;

  public void SetMinosPreEventDialogue(bool isMarriedToDarius)
  {
    if (isMarriedToDarius)
      this.KingMinosPreEventMarriedToDariusD1();
    else
      this.KingMinosPreEventD1();
  }

  public void SetMinosPostEventDialogue(bool isMarriedToDarius, bool hasStolenCrown)
  {
    if (hasStolenCrown)
      this.KingMinosPostEventStolenCrownD1();
    else
      this.KingMinosPostEventD1(isMarriedToDarius);
  }

  private void KingMinosPreEventD1()
  {
    this.minos.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_R1A),
            action = (UnityAction) (() => this.KingMinosPreEventD2(ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D2))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_R1B),
            action = (UnityAction) (() => this.KingMinosPreEventD2(ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D3))
          }
        }
      }
    });
  }

  public void KingMinosPreEventD2(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueTwo", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_R2_R3),
            action = (UnityAction) (() => this.KingMinosPreEventD3(ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D4))
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueTwo");
  }

  public void KingMinosPreEventD3(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueThree", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_R4A),
            action = (UnityAction) (() => this.KingMinosPreEventD4(ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D5))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_R4B),
            action = (UnityAction) (() => this.KingMinosPreEventD4(ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D6))
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueThree");
  }

  public void KingMinosPreEventD4(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueFour", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_YesMyKing),
            action = (UnityAction) (() =>
            {
              this.minos.EndInteract(0);
              this.KingMinosPreEventD5();
            })
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueFour");
  }

  private void KingMinosPreEventD5()
  {
    this.minos.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Minos_PreEvt_Unmarried_To_Prince_D7
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_YesMyKing),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_WhateverYouSay),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        }
      }
    });
  }

  private void KingMinosPreEventMarriedToDariusD1()
  {
    this.minos.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_R1A),
            action = (UnityAction) (() => this.KingMinosPreEventMarriedToDariusD2(ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_D2))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_R1B),
            action = (UnityAction) (() => this.KingMinosPreEventMarriedToDariusD3(ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_D4))
          }
        }
      }
    });
  }

  public void KingMinosPreEventMarriedToDariusD2(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueTwo", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_R2),
            action = (UnityAction) (() => this.KingMinosPreEventMarriedToDariusD4(ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_D3))
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueTwo");
  }

  public void KingMinosPreEventMarriedToDariusD3(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueThree", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_R4),
            action = (UnityAction) (() => this.KingMinosPreEventMarriedToDariusD4(ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_D5))
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueThree");
  }

  public void KingMinosPreEventMarriedToDariusD4(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueFour", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_YesMyKing),
            action = (UnityAction) (() =>
            {
              this.minos.EndInteract(0);
              this.KingMinosPreEventMarriedToDariusD5();
            })
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueFour");
  }

  private void KingMinosPreEventMarriedToDariusD5()
  {
    this.minos.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Minos_PreEvt_Married_To_Prince_D6
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_YesMyKing),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_WhateverYouSay),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        }
      }
    });
  }

  private void KingMinosPostEventStolenCrownD1()
  {
    this.minos.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Minos_PostEvt_Stolen_Crown_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PostEvt_Stolen_Crown_R1),
            action = (UnityAction) (() => this.KingMinosPostEventStolenCrownD2("Oh, do not be mistaken. I am angry in a way that a lowborn such as you could never understand. But still, my son has a few things to learn.[]...Such as how to hide seething rage. I will find out who stole the crown, and they <i>will pay terribly</i>."))
          }
        }
      }
    });
  }

  public void KingMinosPostEventStolenCrownD2(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueTwo", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_YesMyKing),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueTwo");
  }

  private void KingMinosPostEventD1(bool isMarriedToDarius)
  {
    string str = !isMarriedToDarius ? ScriptLocalization.Witherball_Minos_PostEvt_Unmarried_To_Prince_D1 : ScriptLocalization.Witherball_Minos_PostEvt_Married_To_Prince_D1;
    this.minos.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_PostEvt_R1),
            action = (UnityAction) (() => this.KingMinosPostEventD2(ScriptLocalization.Witherball_Minos_PostEvt_D2))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_Minos_YesMyKing),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        }
      }
    });
  }

  public void KingMinosPostEventD2(string response)
  {
    this.minos.localizedDialogueTree.ResetTree();
    this.minos.localizedDialogueTree.AddNode("PreEventDialogueTwo", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ISee),
            action = (UnityAction) (() => this.minos.EndInteract(0))
          }
        }
      }
    });
    this.minos.localizedDialogueTree.Talk("PreEventDialogueTwo");
  }
}
