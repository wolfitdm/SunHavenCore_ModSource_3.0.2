// Decompiled with JetBrains decompiler
// Type: Wish.MuseumCurator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MuseumCurator : NPCInteractable
{
  private static readonly List<(int, int)> rewards = new List<(int, int)>()
  {
    (12007, 1),
    (60007, 5),
    (12000, 20),
    (60009, 8),
    (5616, 1),
    (60010, 5),
    (5419, 1),
    (18013, 25),
    (5821, 1),
    (3081, 3),
    (5215, 1),
    (3080, 3),
    (18013, 50),
    (4543, 40),
    (18000, 8),
    (11214, 2),
    (4511, 10),
    (3082, 5),
    (12036, 15),
    (3083, 5),
    (60009, 10),
    (18013, 100),
    (60011, 12),
    (18012, 300),
    (4544, 40),
    (5617, 1),
    (5422, 1),
    (5214, 1),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100),
    (18013, 100)
  };
  private int culturalMuseumComplete;
  private int culturalMuseumRequired;
  private int miningMuseumComplete;
  private int miningMuseumRequired;
  private int aquaticMuseumComplete;
  private int aquaticMuseumRequired;
  private int totalComplete;
  private float percentComplete;
  public static List<(string, int)> culturalMuseumProgress = new List<(string, int)>()
  {
    ("WinterCropsBundle", 15),
    ("FlowersBundle", 11),
    ("SpringCropsBundle", 13),
    ("FallCropsBundle", 9),
    ("NelvariTempleBooks", 15),
    ("SummerCropsBundle", 10),
    ("ForagingBundle", 12),
    ("CombatBundle", 14),
    ("AlchemyBundle", 11),
    ("ExplorationBundle", 10),
    ("WithergateFarmingBundle", 8),
    ("NelvariFarmingBundle", 11)
  };
  public static List<(string, int)> miningMuseumProgress = new List<(string, int)>()
  {
    ("GoldenBundle", 13),
    ("GemBundle", 7),
    ("MoneyBundle", 3),
    ("ManaBundle", 1),
    ("BarsBundle", 8),
    ("NelvariMinesBundle", 4),
    ("WithergateMinesBundle", 4)
  };
  public static List<(string, int)> aquaticMuseumProgress = new List<(string, int)>()
  {
    ("FishingBundle", 11),
    ("MuseumAquariumBigTank", 26),
    ("MuseumAquariumSpring", 9),
    ("MuseumAquariumSummer", 9),
    ("MuseumAquariumFall", 9),
    ("MuseumAquariumWinter", 9),
    ("MuseumAquariumNelvari", 14),
    ("MuseumAquariumWithergate", 22)
  };

  protected override DialogueNode GetDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Covington_D
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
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
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O2),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetRewardsDialogue(), (UnityAction) (() => this.StartQuestRewards()));
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O3),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetPercentCompleteDialogue());
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O4)
          }
        }
      }
    };
  }

  private void StartQuestRewards()
  {
    int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("MuseumProgress");
    int totalComplete = this.totalComplete;
    if (totalComplete - progressIntCharacter < 10)
    {
      DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
      {
        DialogueController.Instance.CancelDialogue(false);
        DialogueController.Instance.PushDialogue(this.GetNoRewardsLeftDialogue());
      }));
    }
    else
    {
      List<SerializedItemDataAmount> serializedItemDataAmountList1 = new List<SerializedItemDataAmount>();
      SerializedItemDataAmount serializedItemDataAmount1 = new SerializedItemDataAmount();
      serializedItemDataAmount1.id = MuseumCurator.rewards[progressIntCharacter / 10].Item1;
      serializedItemDataAmount1.amount = MuseumCurator.rewards[progressIntCharacter / 10].Item2;
      serializedItemDataAmountList1.Add(serializedItemDataAmount1);
      List<SerializedItemDataAmount> questGuaranteedRewards = serializedItemDataAmountList1;
      List<SerializedItemDataAmount> serializedItemDataAmountList2 = new List<SerializedItemDataAmount>();
      SerializedItemDataAmount serializedItemDataAmount2 = new SerializedItemDataAmount();
      serializedItemDataAmount2.id = 18013;
      serializedItemDataAmount2.amount = totalComplete >= 200 ? 20 : (totalComplete >= 100 ? 15 : 10);
      serializedItemDataAmountList2.Add(serializedItemDataAmount2);
      SerializedItemDataAmount serializedItemDataAmount3 = new SerializedItemDataAmount();
      serializedItemDataAmount3.id = 60000;
      serializedItemDataAmount3.amount = totalComplete >= 200 ? 400 : (totalComplete >= 100 ? 300 : 200);
      serializedItemDataAmountList2.Add(serializedItemDataAmount3);
      List<SerializedItemDataAmount> questChoiceRewards = serializedItemDataAmountList2;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("MuseumProgress", progressIntCharacter + 10);
      SingletonBehaviour<QuestRewards>.Instance.SetRewards(questChoiceRewards, questGuaranteedRewards, new UnityAction(this.StartQuestRewards));
      SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    }
  }

  protected DialogueNode GetWhatIsThisPlaceDialogue()
  {
    string str = !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("MuseumComplete") ? ScriptLocalization.NPC_Covington_R1c : ScriptLocalization.NPC_Covington_R1b;
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Covington_R1a + str
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ISee),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetDialogue());
            })
          }
        }
      }
    };
  }

  protected DialogueNode GetRewardsDialogue()
  {
    this.GetTotalMuseumProgress();
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Covington_R2a
      }
    };
  }

  protected DialogueNode GetPercentCompleteDialogue()
  {
    this.GetTotalMuseumProgress();
    string str = (double) this.percentComplete < 1.0 ? ((double) this.percentComplete < 0.66666668653488159 ? ((double) this.percentComplete < 0.3333333432674408 ? "[]" + ScriptLocalization.Museum_Completion_D4 : "[]" + ScriptLocalization.Museum_Completion_D3) : "[]" + ScriptLocalization.Museum_Completion_D2) : "[]" + ScriptLocalization.Museum_Completion_D1;
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        $"{ScriptLocalization.NPC_Covington_R3a} <color=#39CCFF>{this.miningMuseumComplete.ToString()} {ScriptLocalization.NPC_Covington_R3b} {this.miningMuseumRequired.ToString()} </color>{ScriptLocalization.NPC_Covington_R3c} <color=#39CCFF>{this.culturalMuseumComplete.ToString()} {ScriptLocalization.NPC_Covington_R3b} {this.culturalMuseumRequired.ToString()} </color>{ScriptLocalization.NPC_Covington_R3d} {ScriptLocalization.NPC_Covington_R3e} <color=#39CCFF>{this.aquaticMuseumComplete.ToString()} {ScriptLocalization.NPC_Covington_R3b} {this.aquaticMuseumRequired.ToString()} </color>{ScriptLocalization.NPC_Covington_R3f} <color=#39CCFF>{((int) ((double) this.percentComplete * 100.0)).ToString()}</color>{ScriptLocalization.NPC_Covington_R3g}{str}"
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetDialogue());
            })
          }
        }
      }
    };
  }

  protected DialogueNode GetNoRewardsLeftDialogue()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("MuseumComplete"))
      return new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Covington_R2b
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Thanks),
              action = (UnityAction) (() =>
              {
                DialogueController.Instance.CancelDialogue(false);
                DialogueController.Instance.PushDialogue(this.GetDialogue());
              })
            }
          }
        }
      };
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Covington_R2c
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Thanks),
            action = (UnityAction) (() =>
            {
              DialogueController.Instance.CancelDialogue(false);
              DialogueController.Instance.PushDialogue(this.GetDialogue());
            })
          }
        }
      }
    };
  }

  public void GetTotalMuseumProgress()
  {
    this.GetMuseumProgress(MuseumCurator.culturalMuseumProgress, ref this.culturalMuseumComplete, ref this.culturalMuseumRequired);
    this.GetMuseumProgress(MuseumCurator.miningMuseumProgress, ref this.miningMuseumComplete, ref this.miningMuseumRequired);
    this.GetMuseumProgress(MuseumCurator.aquaticMuseumProgress, ref this.aquaticMuseumComplete, ref this.aquaticMuseumRequired);
    this.totalComplete = this.culturalMuseumComplete + this.miningMuseumComplete + this.aquaticMuseumComplete;
    this.percentComplete = (float) this.totalComplete / (float) (this.culturalMuseumRequired + this.miningMuseumRequired + this.aquaticMuseumRequired);
    if ((double) this.percentComplete < 1.0)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("MuseumComplete", true);
    Debug.Log((object) "Museum Complete!");
  }

  public int GetNumBundlesComplete()
  {
    int numBundlesComplete = 0;
    foreach (string progressID in new List<string>()
    {
      "SpringCropsBundle"
    })
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(progressID))
        ++numBundlesComplete;
    }
    return numBundlesComplete;
  }

  public int GetMuseumProgress(
    List<(string, int)> progressList,
    ref int totalComplete,
    ref int totalRequired)
  {
    totalComplete = 0;
    totalRequired = 0;
    foreach ((string, int) progress in progressList)
    {
      int progressIntWorld = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(progress.Item1 + "complete");
      totalComplete += progressIntWorld;
      totalRequired += progress.Item2;
    }
    return totalComplete;
  }
}
