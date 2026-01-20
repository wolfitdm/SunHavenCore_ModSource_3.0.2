// Decompiled with JetBrains decompiler
// Type: Wish.LocalizedDialogueTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using PSS;
using Sirenix.Utilities;
using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LocalizedDialogueTree
{
  public bool readyToTurnInQuest;
  public string questToTurnIn;
  public UnityAction<DialogueBlock> TextFunction;
  public UnityAction OnEnd;
  private string santaQuest;
  private Dictionary<string, DialogueNode> tree = new Dictionary<string, DialogueNode>();
  private string localOpening;
  private string block1LocalOption;
  private string block1LocalResponse;
  private string block2LocalOption;
  private string block2LocalResponse;
  private string block1aLocalOption;
  private string block1aLocalResponse;
  private string block1bLocalOption;
  private string block1bLocalResponse;
  private string block2aLocalOption;
  private string block2aLocalResponse;
  private string block2bLocalOption;
  private string block2bLocalResponse;
  private bool block1Remove;
  private bool block2Remove;
  private bool block1aRemove;
  private bool block1bRemove;
  private bool block2aRemove;
  private bool block2bRemove;
  private bool block1End;
  private bool block2End;
  private bool block1aEnd;
  private bool block1bEnd;
  private bool block2aEnd;
  private bool block2bEnd;
  private static readonly List<string> giftOptions = new List<string>()
  {
    "No problem.",
    "No sweat.",
    "Anytime!",
    "My pleasure.",
    "You bet!",
    "It's the least I could do.",
    "Don't mention it!",
    "You're welcome."
  };
  private static readonly List<string> giftOptionsKeys = new List<string>()
  {
    "NoProblem",
    "NoSweat",
    "Anytime",
    "MyPleasure",
    "YouBet",
    "ItsTheLeastICouldDo",
    "DontMentionIt",
    "YoureWelcome"
  };
  public UnityAction onQuestTurnIn;
  public UnityAction onQuestComplete;

  public string CurrentQuest { get; private set; }

  public NPCAI npc { get; set; }

  public NPCQuestIcons QuestIcons { get; set; }

  public void AddNode(string name, DialogueNode dialogueNode) => this.tree.Add(name, dialogueNode);

  public void ResetTree()
  {
    this.CurrentQuest = "";
    this.tree.Clear();
  }

  public bool ContainsKey(string key) => this.tree.ContainsKey(key);

  public DialogueNode this[string i]
  {
    get => this.tree[i];
    set => this.tree[i] = value;
  }

  private Dictionary<int, Response> SeeyaNode
  {
    get
    {
      return new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() =>
            {
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          }
        }
      };
    }
  }

  public void ParseTextAsset(DialogueDataType dialogueDataType)
  {
    this.ResetTree();
    this.GetDialogueTranslations(dialogueDataType);
    Dictionary<int, Response> playerResponseList = new Dictionary<int, Response>();
    Dictionary<int, Response> playerResponseListA = new Dictionary<int, Response>();
    Dictionary<int, Response> playerResponseListB = new Dictionary<int, Response>();
    if (!string.IsNullOrEmpty(this.block1LocalOption))
      playerResponseList.Add(0, new Response()
      {
        responseText = (StringFunction) (() => this.block1LocalOption),
        action = (UnityAction) (() =>
        {
          this.SaveDialogueProgress(dialogueDataType);
          this.PlayerResponseAction(dialogueDataType.block1, playerResponseList, "01", 0, this.block1Remove);
        })
      });
    if (!string.IsNullOrEmpty(this.block2LocalOption))
      playerResponseList.Add(1, new Response()
      {
        responseText = (StringFunction) (() => this.block2LocalOption),
        action = (UnityAction) (() =>
        {
          this.SaveDialogueProgress(dialogueDataType);
          this.PlayerResponseAction(dialogueDataType.block2, playerResponseList, "04", 1, this.block2Remove);
        })
      });
    if (!string.IsNullOrEmpty(this.block1aLocalOption))
      playerResponseListA.Add(0, new Response()
      {
        responseText = (StringFunction) (() => this.block1aLocalOption),
        action = (UnityAction) (() => this.PlayerResponseAction(dialogueDataType.block1a, playerResponseListA, "02", 0, this.block1aRemove))
      });
    if (!string.IsNullOrEmpty(this.block1bLocalOption))
      playerResponseListA.Add(1, new Response()
      {
        responseText = (StringFunction) (() => this.block1bLocalOption),
        action = (UnityAction) (() => this.PlayerResponseAction(dialogueDataType.block1b, playerResponseListA, "03", 1, this.block1bRemove))
      });
    if (!string.IsNullOrEmpty(this.block2aLocalOption))
      playerResponseListB.Add(0, new Response()
      {
        responseText = (StringFunction) (() => this.block2aLocalOption),
        action = (UnityAction) (() => this.PlayerResponseAction(dialogueDataType.block2a, playerResponseListB, "05", 0, this.block2aRemove))
      });
    if (!string.IsNullOrEmpty(this.block2bLocalOption))
      playerResponseListB.Add(1, new Response()
      {
        responseText = (StringFunction) (() => this.block2bLocalOption),
        action = (UnityAction) (() => this.PlayerResponseAction(dialogueDataType.block2b, playerResponseListB, "06", 1, this.block2bRemove))
      });
    this.HandleUniqueDialogue(playerResponseList);
    this.AddNode("00", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.localOpening
      },
      responses = playerResponseList
    });
    if (!string.IsNullOrEmpty(this.block1LocalResponse))
      this.AddNode("01", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          this.block1LocalResponse
        },
        responses = this.block1End ? this.SeeyaNode : (playerResponseListA.Count >= 1 ? playerResponseListA : playerResponseList)
      });
    if (!string.IsNullOrEmpty(this.block1aLocalResponse))
      this.AddNode("02", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          this.block1aLocalResponse
        },
        responses = this.block1aEnd ? this.SeeyaNode : playerResponseList
      });
    if (!string.IsNullOrEmpty(this.block1bLocalResponse))
      this.AddNode("03", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          this.block1bLocalResponse
        },
        responses = this.block1bEnd ? this.SeeyaNode : playerResponseList
      });
    if (!string.IsNullOrEmpty(this.block2LocalResponse))
      this.AddNode("04", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          this.block2LocalResponse
        },
        responses = this.block2End ? this.SeeyaNode : (playerResponseListB.Count >= 1 ? playerResponseListB : playerResponseList)
      });
    if (!string.IsNullOrEmpty(this.block2aLocalResponse))
      this.AddNode("05", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          this.block2aLocalResponse
        },
        responses = this.block2aEnd ? this.SeeyaNode : playerResponseList
      });
    if (string.IsNullOrEmpty(this.block2bLocalResponse))
      return;
    this.AddNode("06", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.block2bLocalResponse
      },
      responses = this.block2bEnd ? this.SeeyaNode : playerResponseList
    });
  }

  private void GetDialogueTranslations(DialogueDataType dialogueDataType)
  {
    this.localOpening = LocalizeText.TranslateText(dialogueDataType.keyOpening, dialogueDataType.opening);
    this.GetDialogueTranslationsOptions(dialogueDataType);
    this.GetDialogueTranslationsResponses(dialogueDataType);
  }

  private void GetDialogueTranslationsOptions(DialogueDataType dialogueDataType)
  {
    this.GetDialogueTranslationsAndCheckForQuests(ref this.block1LocalOption, ref this.block1Remove, dialogueDataType.block1);
    this.GetDialogueTranslationsAndCheckForQuests(ref this.block1aLocalOption, ref this.block1aRemove, dialogueDataType.block1a);
    this.GetDialogueTranslationsAndCheckForQuests(ref this.block1bLocalOption, ref this.block1bRemove, dialogueDataType.block1b);
    this.GetDialogueTranslationsAndCheckForQuests(ref this.block2LocalOption, ref this.block2Remove, dialogueDataType.block2);
    this.GetDialogueTranslationsAndCheckForQuests(ref this.block2aLocalOption, ref this.block2aRemove, dialogueDataType.block2a);
    this.GetDialogueTranslationsAndCheckForQuests(ref this.block2bLocalOption, ref this.block2bRemove, dialogueDataType.block2b);
  }

  private void GetDialogueTranslationsAndCheckForQuests(
    ref string option,
    ref bool remove,
    DialogueBlock block)
  {
    string str = "";
    if ((UnityEngine.Object) block.optionQuest != (UnityEngine.Object) null)
    {
      QuestAsset quest = SingletonBehaviour<QuestManager>.Instance.GetQuest(this.CurrentQuest = block.optionQuest.name);
      this.CurrentQuest = !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(block.optionQuest.name) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(block.optionQuest.name) && quest.repeatable ? block.optionQuest.name : "";
      Debug.Log((object) ("Current Quest: " + this.CurrentQuest));
      if (this.CurrentQuest != "")
        str = "<sprite=\"quest_assets\" index=0>";
    }
    remove = !block.permanent;
    option = str + LocalizeText.TranslateText(block.keyOption, block.option);
  }

  private void GetDialogueTranslationsResponsesAndCheckForQuests(
    ref string option,
    ref bool end,
    DialogueBlock block)
  {
    option = LocalizeText.TranslateText(block.keyResponse, block.response);
    end = block.end;
  }

  private void GetDialogueTranslationsResponses(DialogueDataType dialogueDataType)
  {
    this.GetDialogueTranslationsResponsesAndCheckForQuests(ref this.block1LocalResponse, ref this.block1End, dialogueDataType.block1);
    this.GetDialogueTranslationsResponsesAndCheckForQuests(ref this.block1aLocalResponse, ref this.block1aEnd, dialogueDataType.block1a);
    this.GetDialogueTranslationsResponsesAndCheckForQuests(ref this.block1bLocalResponse, ref this.block1bEnd, dialogueDataType.block1b);
    this.GetDialogueTranslationsResponsesAndCheckForQuests(ref this.block2LocalResponse, ref this.block2End, dialogueDataType.block2);
    this.GetDialogueTranslationsResponsesAndCheckForQuests(ref this.block2aLocalResponse, ref this.block2aEnd, dialogueDataType.block2a);
    this.GetDialogueTranslationsResponsesAndCheckForQuests(ref this.block2bLocalResponse, ref this.block2bEnd, dialogueDataType.block2b);
  }

  private void SaveDialogueProgress(DialogueDataType dialogueDataType)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(dialogueDataType.nameDialogue, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("UsedDialogueCycle" + this.npc.OriginalName, DayCycle.Day);
  }

  private void PlayerResponseAction(
    DialogueBlock dialogueBlock,
    Dictionary<int, Response> playerResponseList,
    string talkIndex,
    int removeIndex,
    bool remove)
  {
    this.HandleTextFunction(dialogueBlock);
    if (remove)
      playerResponseList.Remove(removeIndex);
    this.Talk(talkIndex);
  }

  private void HandleUniqueDialogue(Dictionary<int, Response> playerResponseList)
  {
    if ((bool) (UnityEngine.Object) this.npc && this.npc.Romanceable && !this.npc.gaveGiftForDay && !this.npc.overrideText)
      this.HandleRNPCDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Kid") && !this.npc.gaveGiftForDay && !this.npc.overrideText)
      this.HandleKidDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.ShopKeeper)
    {
      if (this.npc.OriginalName.Equals("Bernard"))
        this.HandleBernardDialogue(playerResponseList);
      else if (this.npc.OriginalName.Equals("Paulie"))
        this.HandlePaulieDialogue(playerResponseList);
      else if (this.npc.OriginalName.Equals("Viktor"))
        this.HandleViktorDialogue(playerResponseList);
      else if (this.npc.OriginalName.Equals("Eyan"))
        this.HandleEyanDialogue(playerResponseList);
      else if (this.npc.OriginalName.Equals("Caspurr"))
        this.HandleCaspurrDialogue(playerResponseList);
      else if (this.npc.OriginalName.Equals("Willie"))
        this.HandleWillieDialogue(playerResponseList);
      else if (this.npc.OriginalName.Equals("Toa"))
        this.HandleToaDialogue(playerResponseList);
      else if (!this.npc.IsBrinestoneDeepNPC)
        playerResponseList.Add(-5, new Response()
        {
          responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.WhatAreYouSelling),
          action = (UnityAction) (() => this.npc.OpenShopUI())
        });
      else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsSaved"))
        playerResponseList.Add(-5, new Response()
        {
          responseText = (StringFunction) (() => " <sprite=\"doubloon_icon\" index=0> " + ScriptLocalization.WhatAreYouSelling),
          action = (UnityAction) (() => this.npc.OpenShopUI())
        });
      if (playerResponseList.Count > 3)
        return;
      playerResponseList.Add(15, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Billie"))
      this.HandleBillieDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Conductor"))
      this.HandleConductorDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Weedil"))
      this.HandleWeedilDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Hungry Slime"))
      this.HandleHungrySlimeDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Ticket Monster"))
      this.HandleTicketMonsterDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Rupert"))
      this.HandleRupertDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Covington"))
      this.HandleCovingtonDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("PeterBoat"))
      this.HandlePeterBoatDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Blossom"))
      this.HandleBlossomDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Charon"))
      this.HandleCharonDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Dynus"))
      this.HandleDynusDialogue(playerResponseList);
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Chauncey"))
    {
      string carnivalPlayAgame = ScriptLocalization.Carnival_PlayAGame;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<JBController>()?.InteractWithGameBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalPlayAgame, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Dugan"))
    {
      string carnivalPlayAgame = ScriptLocalization.Carnival_PlayAGame;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<TSController>()?.InteractWithGameBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalPlayAgame, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Benny"))
    {
      string carnivalPlayAgame = ScriptLocalization.Carnival_PlayAGame;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<MGController>()?.InteractWithGameBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalPlayAgame, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Jet"))
    {
      string carnivalPlayAgame = ScriptLocalization.Carnival_PlayAGame;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<FBController>()?.InteractWithGameBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalPlayAgame, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("P.A.M."))
    {
      string carnivalPlayAgame = ScriptLocalization.Carnival_PlayAGame;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<SMController>()?.InteractWithGameBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalPlayAgame, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Chester"))
    {
      string carnivalPlayAgame = ScriptLocalization.Carnival_PlayAGame;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<SWController>()?.InteractWithGameBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalPlayAgame, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Sombasu"))
    {
      string carnivalFortune = ScriptLocalization.Carnival_Fortune;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<FTController>()?.InteractWithBooth());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalFortune, playGame);
    }
    else if ((bool) (UnityEngine.Object) this.npc && this.npc.OriginalName.Equals("Zuri"))
    {
      string carnivalFerrisWheel = ScriptLocalization.Carnival_FerrisWheel;
      UnityAction playGame = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<FerrisWheel>()?.InteractWithFerrisWheel());
      this.HandleCarnivalNPCDialogue(playerResponseList, carnivalFerrisWheel, playGame);
    }
    else
      playerResponseList.Add(15, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
  }

  private void HandleRNPCDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (this.npc.OriginalName.Equals("Thorian") && Player.Instance.QuestList.HasQuest("MoreAnomaliesQuest"))
    {
      playerResponseList.Add(9, new Response()
      {
        responseText = (StringFunction) (() => "I'd better get back to work."),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
    else
    {
      playerResponseList.Add(9, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.GiveGift),
        action = (UnityAction) (() => this.HandleRNPCGift())
      });
      if (playerResponseList.Count > 3)
        return;
      playerResponseList.Add(15, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
  }

  private void HandleRNPCGift()
  {
    Debug.Log((object) "Give RNPC Gift");
    Player.Instance.AddPauseObject("gifting");
    UIHandler.Instance.OpenInventory();
    Player.Instance.PlayerInventory.SetGiftingMode(true, (UnityAction<Wish.Item>) (x =>
    {
      if (!Database.ValidID(x.ID()))
        Player.Instance.RemovePauseObject("gifting");
      else
        Database.GetData<ItemData>(x.ID(), (Action<ItemData>) (giftItemData =>
        {
          this.npc.Gift(x);
          bool response2;
          string dialogue = this.npc.GiftResponse(giftItemData, out response2);
          int index = UnityEngine.Random.Range(0, LocalizedDialogueTree.giftOptions.Count);
          string response = LocalizeText.TranslateText(LocalizedDialogueTree.giftOptionsKeys[index], LocalizedDialogueTree.giftOptions[index]);
          Debug.Log((object) $"Gift Repsonse 1: {LocalizedDialogueTree.giftOptionsKeys[index]} {LocalizedDialogueTree.giftOptions[index]}");
          if (x.ID() == 6107)
            response = !response2 ? ScriptLocalization.OkayMaybeNextTime : ScriptLocalization.Quest_PodsNecklace_R2a;
          if (x.ID() == 502)
            response = !response2 ? ScriptLocalization.AwwwShucks : ScriptLocalization.Sweet;
          if (x.ID() == 503)
            response = ScriptLocalization.ExcitedToStartAnew;
          if (this.npc.OriginalName.Equals("Wesley") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
            response = ScriptLocalization.JeezFine;
          DOVirtual.DelayedCall(0.35f, (TweenCallback) (() =>
          {
            DialogueController.Instance.SetDialogueBustVisuals(this.npc);
            DialogueController.Instance.PushDialogue(new DialogueNode()
            {
              dialogueText = new List<string>() { dialogue },
              responses = new Dictionary<int, Response>()
              {
                {
                  1,
                  new Response()
                  {
                    responseText = (StringFunction) (() => response),
                    action = (UnityAction) (() =>
                    {
                      Player.Instance.RemovePauseObject("gifting");
                      UnityAction onEnd = this.OnEnd;
                      if (onEnd == null)
                        return;
                      onEnd();
                    })
                  }
                },
                {
                  2,
                  new Response()
                  {
                    responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
                    action = (UnityAction) (() =>
                    {
                      Player.Instance.RemovePauseObject("gifting");
                      UnityAction onEnd = this.OnEnd;
                      if (onEnd == null)
                        return;
                      onEnd();
                    })
                  }
                }
              }
            }, ignoreDialogueOnGoing: true);
          }));
        }));
    }));
  }

  private void HandleKidDialogue(Dictionary<int, Response> playerResponseList)
  {
    playerResponseList.Add(9, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.GiveGift),
      action = (UnityAction) (() => this.HandleKidGift())
    });
    if (playerResponseList.Count > 3)
      return;
    playerResponseList.Add(15, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  private void HandleKidGift()
  {
    Player.Instance.AddPauseObject("gifting");
    UIHandler.Instance.OpenInventory();
    Player.Instance.PlayerInventory.SetGiftingMode(true, (UnityAction<Wish.Item>) (x =>
    {
      if (!Database.ValidID(x.ID()))
        Player.Instance.RemovePauseObject("gifting");
      else
        Database.GetData<ItemData>(x.ID(), (Action<ItemData>) (giftItemData =>
        {
          this.npc.Gift(x);
          string dialogue = this.npc.GiftResponse(giftItemData, out bool _);
          int index = UnityEngine.Random.Range(0, LocalizedDialogueTree.giftOptions.Count);
          string response = LocalizeText.TranslateText(LocalizedDialogueTree.giftOptionsKeys[index], LocalizedDialogueTree.giftOptions[index]);
          Debug.Log((object) $"Gift Repsonse 2: {LocalizedDialogueTree.giftOptionsKeys[index]} {LocalizedDialogueTree.giftOptions[index]}");
          DOVirtual.DelayedCall(0.35f, (TweenCallback) (() => DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>() { dialogue },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => response),
                  action = (UnityAction) (() =>
                  {
                    Player.Instance.RemovePauseObject("gifting");
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd == null)
                      return;
                    onEnd();
                  })
                }
              },
              {
                2,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
                  action = (UnityAction) (() =>
                  {
                    Player.Instance.RemovePauseObject("gifting");
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd == null)
                      return;
                    onEnd();
                  })
                }
              }
            }
          }, ignoreDialogueOnGoing: true)));
        }));
    }));
  }

  private void HandleBernardDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PlayerBirthdayChangeOnce"))
      this.AddNode("Services", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Bernard_ConfirmServices
        },
        responses = new Dictionary<int, Response>()
        {
          {
            0,
            new Response()
            {
              responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.WhatAreYouSelling),
              action = (UnityAction) (() => this.npc.OpenShopUI())
            }
          },
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_Divorce),
              action = (UnityAction) (() => this.Talk("ConfirmDivorce"))
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_ChangeBDay_01),
              action = (UnityAction) (() => this.Talk("ChangeBirthday"))
            }
          },
          {
            3,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
    else
      this.AddNode("Services", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Bernard_ConfirmServices
        },
        responses = new Dictionary<int, Response>()
        {
          {
            0,
            new Response()
            {
              responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.WhatAreYouSelling),
              action = (UnityAction) (() => this.npc.OpenShopUI())
            }
          },
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_Divorce),
              action = (UnityAction) (() => this.Talk("ConfirmDivorce"))
            }
          },
          {
            3,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
    this.AddNode("ConfirmDivorce", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Bernard_ConfirmDivorce
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ChildrenWishing_O1A),
            action = (UnityAction) (() => this.BernardHandleDivorce())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ActuallyNevermind00),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("ChangeBirthday", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Bernard_ChangeBDay_04
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_ChangeBDay_02),
            action = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<PlayerBirthdayUI>()?.OpenPlayerBirthdayUI())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_ChangeBDay_03),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("GiftCeremony", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.WinterFest_ExplainSecertSanta_D8
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WinterFest_ExplainSecertSanta_O7B),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("WinterFest", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Bernard_WinterFest_09
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_WinterFest_07),
            action = (UnityAction) (() => this.BernardHandleWinterFestGift())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_WinterFest_05),
            action = (UnityAction) (() => this.Talk("GiftCeremony"))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ActuallyNevermind00),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playerResponseList.Add(-5, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.NPC_Bernard_Services),
      action = (UnityAction) (() => this.Talk("Services"))
    });
    List<string> stringList = new List<string>();
    foreach (QuestBundle questBundle in Player.Instance.QuestList.questLog.Values)
    {
      if (questBundle.quest.questAsset.name.Contains("SecretSanta"))
        stringList.Add(questBundle.quest.name);
    }
    foreach (string quest in stringList)
    {
      if (Player.Instance.QuestList.HasQuest(quest))
      {
        this.santaQuest = quest;
        playerResponseList.Add(-6, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_WinterFest_02),
          action = (UnityAction) (() => this.Talk("WinterFest"))
        });
      }
    }
  }

  private void BernardHandleDivorce()
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    if (progressStringCharacter.IsNullOrWhitespace())
      return;
    Wish.Utilities.UnlockAcheivement(131);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("MarriedWith", "");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Married", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + progressStringCharacter, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(progressStringCharacter + "MarriedWalkPath", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasKids"))
      SingletonBehaviour<WorldController>.Instance.ResetKids();
    NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(progressStringCharacter);
    realNpc.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
    GameSave.CurrentCharacter.Relationships[progressStringCharacter] = 40f;
    SingletonBehaviour<NPCManager>.Instance.GetRealNPC(progressStringCharacter).GenerateCycle();
  }

  private void BernardHandleWinterFestGift()
  {
    Player.Instance.AddPauseObject("gifting");
    UIHandler.Instance.OpenInventory();
    Player.Instance.PlayerInventory.SetGiftingMode(true, (UnityAction<Wish.Item>) (x =>
    {
      if (!Database.ValidID(x.ID()))
      {
        Player.Instance.RemovePauseObject("gifting");
        DOVirtual.DelayedCall(0.35f, (TweenCallback) (() => DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.NPC_Bernard_WinterFest_03
          },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
                action = (UnityAction) (() =>
                {
                  Player.Instance.RemovePauseObject("gifting");
                  UnityAction onEnd = this.OnEnd;
                  if (onEnd == null)
                    return;
                  onEnd();
                })
              }
            }
          }
        }, ignoreDialogueOnGoing: true)));
      }
      else
        Database.GetData<ItemData>(x.ID(), (Action<ItemData>) (giftItemData =>
        {
          Player.Instance.QuestList.CompleteQuest(this.santaQuest);
          string npcName = this.santaQuest.Replace("SecretSanta", "");
          Debug.Log((object) ("Giftee " + npcName));
          NPCAI npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(npcName);
          npc.SantaGift(x);
          SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("SecretSantaGiftTo", npc.name);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SecretSantaGaveGift", true);
          DOVirtual.DelayedCall(0.35f, (TweenCallback) (() => DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.NPC_Bernard_WinterFest_04
            },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_WinterFest_06),
                  action = (UnityAction) (() =>
                  {
                    Player.Instance.RemovePauseObject("gifting");
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd == null)
                      return;
                    onEnd();
                  })
                }
              },
              {
                2,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_WinterFest_08),
                  action = (UnityAction) (() =>
                  {
                    Player.Instance.RemovePauseObject("gifting");
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd == null)
                      return;
                    onEnd();
                  })
                }
              }
            }
          }, ignoreDialogueOnGoing: true)));
        }));
    }));
  }

  private void HandlePaulieDialogue(Dictionary<int, Response> playerResponseList)
  {
    this.AddNode("SellItem", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Paulie_D17
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Okay),
            action = (UnityAction) (() => this.HandlePaulieBuying())
          }
        }
      }
    });
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Paulie_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("Trouble", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Paulie_D16
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Okay),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playerResponseList.Add(-8, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0>" + ScriptLocalization.WhatAreYouSelling),
      action = (UnityAction) (() => this.npc.OpenShopUI())
    });
    playerResponseList.Add(-7, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"black_bottle_cap_icon\" index=0>" + ScriptLocalization.NPC_Paulie_O1),
      action = (UnityAction) (() => this.Talk("SellItem"))
    });
    playerResponseList.Add(-6, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
      action = (UnityAction) (() => this.Talk("About"))
    });
    playerResponseList.Add(-5, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.DontWantTrouble),
      action = (UnityAction) (() => this.Talk("Trouble"))
    });
  }

  private void HandlePaulieBuying()
  {
    Player.Instance.AddPauseObject("gifting");
    UIHandler.Instance.OpenInventory();
    Player.Instance.PlayerInventory.SetSellingMode(true, (UnityAction<Wish.Item>) (x =>
    {
      if (!Database.ValidID(x.ID()))
        this.PaulieBuyingFailed();
      else
        Database.GetData<ItemData>(x.ID(), (Action<ItemData>) (giftItemData => this.PaulieBuyingSucceeded(x)));
    }));
  }

  private void PaulieBuyingFailed()
  {
    DOVirtual.DelayedCall(0.35f, (TweenCallback) (() => DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Paulie_D15
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() =>
            {
              Player.Instance.RemovePauseObject("gifting");
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          }
        }
      }
    }, ignoreDialogueOnGoing: true)));
  }

  private void PaulieBuyingSucceeded(Wish.Item item)
  {
    string response = "";
    NPCAI getNPC = (NPCAI) null;
    switch (item.ID())
    {
      case 21000:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Rex");
        Player.Instance.QuestList.AbandonQuest("RexCapQuest");
        response = ScriptLocalization.NPC_Paulie_D19 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21001:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Topi");
        Player.Instance.QuestList.AbandonQuest("TopisStudiesQuest");
        response = ScriptLocalization.NPC_Paulie_D18 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21037:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Kitty");
        Player.Instance.QuestList.AbandonQuest("BagOfKittenNipQuest");
        response = ScriptLocalization.NPC_Paulie_D3 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21038:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Wornhardt");
        Player.Instance.QuestList.AbandonQuest("MedicalGloveQuest");
        response = ScriptLocalization.NPC_Paulie_D4 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21039:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Tonya");
        Player.Instance.QuestList.AbandonQuest("LostLetterQuest");
        response = ScriptLocalization.NPC_Paulie_D2 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21040:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Amanda");
        Player.Instance.QuestList.AbandonQuest("ReadingGlassesQuest");
        response = ScriptLocalization.NPC_Paulie_D5 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21041:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Amanda");
        Player.Instance.QuestList.AbandonQuest("SunHavenLibraryBookQuest");
        response = ScriptLocalization.NPC_Paulie_D6 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21042:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Lynn");
        Player.Instance.QuestList.AbandonQuest("EasternBangleQuest");
        response = ScriptLocalization.NPC_Paulie_D7 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21043:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Emma");
        Player.Instance.QuestList.AbandonQuest("EmmasLostToyQuest");
        response = ScriptLocalization.NPC_Paulie_D8 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21044:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Catherine");
        Player.Instance.QuestList.AbandonQuest("GrimeCoveredMagicCharmQuest");
        response = ScriptLocalization.NPC_Paulie_D9 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21045:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Pinto");
        Player.Instance.QuestList.AbandonQuest("WaterloggedHelmetQuest");
        response = ScriptLocalization.NPC_Paulie_D10 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21046:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Edwin");
        Player.Instance.QuestList.AbandonQuest("CaskOfElvenGrapeJuiceQuest");
        response = ScriptLocalization.NPC_Paulie_D11 + ScriptLocalization.NPC_Paulie_D13;
        break;
      case 21047:
        Player.Instance.Inventory.AddItem(60013, 10, 0, true);
        getNPC = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Rupert");
        Player.Instance.QuestList.AbandonQuest("DiscoloredFishingLureQuest");
        response = ScriptLocalization.NPC_Paulie_D12 + ScriptLocalization.NPC_Paulie_D13;
        break;
      default:
        Player.Instance.Inventory.AddItem(item.ID(), 1, 0, true);
        response = ScriptLocalization.NPC_Paulie_D14;
        break;
    }
    DOVirtual.DelayedCall(0.35f, (TweenCallback) (() => DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() =>
            {
              Player.Instance.RemovePauseObject("gifting");
              UnityAction onEnd = this.OnEnd;
              if (onEnd != null)
                onEnd();
              if (!((UnityEngine.Object) getNPC != (UnityEngine.Object) null))
                return;
              getNPC.AddRelationship(-1f);
            })
          }
        }
      }
    }, ignoreDialogueOnGoing: true)));
  }

  private void HandleViktorDialogue(Dictionary<int, Response> playerResponseList)
  {
    this.AddNode("Selling", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Viktor_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Okay),
            action = (UnityAction) (() => this.npc.OpenShopUI())
          }
        }
      }
    });
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Viktor_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("Trouble", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.LuciusConfrontation_D08
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playerResponseList.Add(-7, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"black_bottle_cap_icon\" index=0>" + ScriptLocalization.WhatAreYouSelling),
      action = (UnityAction) (() => this.Talk("Selling"))
    });
    playerResponseList.Add(-6, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
      action = (UnityAction) (() => this.Talk("About"))
    });
    playerResponseList.Add(-5, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.DontWantTrouble),
      action = (UnityAction) (() => this.Talk("Trouble"))
    });
  }

  private void HandleEyanDialogue(Dictionary<int, Response> playerResponseList)
  {
    this.AddNode("Selling", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Eyan_Cycle01_R1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Okay),
            action = (UnityAction) (() => this.npc.OpenShopUI())
          }
        }
      }
    });
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Eyan_Cycle01_R2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("Trouble", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Eyan_Cycle01_R3
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playerResponseList.Add(-7, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"black_bottle_cap_icon\" index=0>" + ScriptLocalization.WhatAreYouSelling),
      action = (UnityAction) (() => this.Talk("Selling"))
    });
    playerResponseList.Add(-6, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
      action = (UnityAction) (() => this.Talk("About"))
    });
    playerResponseList.Add(-5, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.DontWantTrouble),
      action = (UnityAction) (() => this.Talk("Trouble"))
    });
  }

  private void HandleCaspurrDialogue(Dictionary<int, Response> playerResponseList)
  {
    this.AddNode("Selling", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Caspurr_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Okay),
            action = (UnityAction) (() => this.npc.OpenShopUI())
          }
        }
      }
    });
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Caspurr_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("Trouble", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Caspurr_D3
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playerResponseList.Add(-7, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"black_bottle_cap_icon\" index=0>" + ScriptLocalization.NPC_Caspurr_O1),
      action = (UnityAction) (() => this.Talk("Selling"))
    });
    playerResponseList.Add(-6, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
      action = (UnityAction) (() => this.Talk("About"))
    });
    playerResponseList.Add(-5, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_Caspurr_O2),
      action = (UnityAction) (() => this.Talk("Trouble"))
    });
  }

  private void HandleWillieDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsSaved"))
    {
      this.AddNode("Selling", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Willie_Cycle01_R1
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.ThisIsWhatIGot),
              action = (UnityAction) (() => this.npc.OpenShopUI())
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
      this.AddNode("About", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Willie_Cycle01_R2
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.NPC_Willie_Cycle01_O2a),
              action = (UnityAction) (() => this.Talk("GotRidOfThem"))
            }
          }
        }
      });
      this.AddNode("GotRidOfThem", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Willie_Cycle01_R2a
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
      playerResponseList.Add(-7, new Response()
      {
        responseText = (StringFunction) (() => " <sprite=\"doubloon_icon\" index=0> " + ScriptLocalization.NPC_Willie_Cycle01_O1),
        action = (UnityAction) (() => this.Talk("Selling"))
      });
      playerResponseList.Add(-6, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Willie_Cycle01_O2),
        action = (UnityAction) (() => this.Talk("About"))
      });
    }
    else
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsGNQSlug"))
        return;
      this.AddNode("Selling", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Willie_Cycle01_R1
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.ThisIsWhatIGot),
              action = (UnityAction) (() => this.npc.OpenShopUI())
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
      this.AddNode("Happening", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Willie_PreSlugged_R1
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
      playerResponseList.Add(-7, new Response()
      {
        responseText = (StringFunction) (() => " <sprite=\"doubloon_icon\" index=0> " + ScriptLocalization.NPC_Willie_Cycle01_O1),
        action = (UnityAction) (() => this.Talk("Selling"))
      });
      playerResponseList.Add(-6, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Willie_PreSlugged_O1),
        action = (UnityAction) (() => this.Talk("Happening"))
      });
    }
  }

  private void HandleToaDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneDeepsSaved"))
      return;
    this.AddNode("Selling", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Toa_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThisIsWhatIGot),
            action = (UnityAction) (() => this.npc.OpenShopUI())
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Toa_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Alright),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("NotRightNow", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Toa_D3
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playerResponseList.Add(-7, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.NPC_Toa_O1),
      action = (UnityAction) (() => this.Talk("Selling"))
    });
    playerResponseList.Add(-6, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
      action = (UnityAction) (() => this.Talk("About"))
    });
    playerResponseList.Add(-5, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.Quest_NotRightNow),
      action = (UnityAction) (() => this.Talk("NotRightNow"))
    });
  }

  private void HandleConductorDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedShiningSunite"))
    {
      switch (ScenePortalManager.ActiveSceneName)
      {
        case "GCMainTrainStation":
          this.localOpening = ScriptLocalization.NPC_Conductor_Cycle02_D2;
          playerResponseList.Add(1, new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O1),
            action = (UnityAction) (() => this.Talk("ConductorPost01"))
          });
          playerResponseList.Add(2, new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O2),
            action = (UnityAction) (() =>
            {
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          });
          this.AddNode("ConductorPost01", new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.NPC_Conductor_Cycle02_R1
            },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O1b),
                  action = (UnityAction) (() =>
                  {
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd != null)
                      onEnd();
                    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(111.3235f, 128.0175f, 0.0f), "Town10NorthEntrance", (UnityAction) (() => { }), onLoad: (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
                  })
                }
              },
              {
                2,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O1c),
                  action = (UnityAction) (() =>
                  {
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd == null)
                      return;
                    onEnd();
                  })
                }
              }
            }
          });
          break;
        case "Town10NorthEntrance":
          this.localOpening = ScriptLocalization.NPC_Conductor_Cycle02_D1;
          playerResponseList.Add(1, new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O1),
            action = (UnityAction) (() => this.Talk("ConductorPost01"))
          });
          playerResponseList.Add(2, new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O2),
            action = (UnityAction) (() =>
            {
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          });
          this.AddNode("ConductorPost01", new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.NPC_Conductor_Cycle02_R1
            },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O1a),
                  action = (UnityAction) (() =>
                  {
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd != null)
                      onEnd();
                    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(427.0478f, 216.3524f, 0.0f), "GCMainTrainStation", (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
                    {
                      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedGreatCity", true);
                      Player.Instance.facingDirection = Direction.North;
                    }));
                  })
                }
              },
              {
                2,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O1c),
                  action = (UnityAction) (() =>
                  {
                    UnityAction onEnd = this.OnEnd;
                    if (onEnd == null)
                      return;
                    onEnd();
                  })
                }
              }
            }
          });
          break;
      }
    }
    else
    {
      this.localOpening = ScriptLocalization.NPC_Conductor_Cycle01_D;
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorCutscene10"))
      {
        playerResponseList.Add(1, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WhatsWrong),
          action = (UnityAction) (() => this.Talk("ConductorPre01a"))
        });
        this.AddNode("ConductorPre01a", new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.NPC_Conductor_Cycle01_R1
          },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle01_O2),
                action = (UnityAction) (() => this.Talk("ConductorPre02a"))
              }
            }
          }
        });
        this.AddNode("ConductorPre02a", new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            $"{ScriptLocalization.NPC_Conductor_Cycle01_R2a}[]{ScriptLocalization.NPC_Conductor_Cycle01_R2b}"
          },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle01_O3),
                action = (UnityAction) (() => this.Talk("ConductorPre03"))
              }
            },
            {
              2,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle01_O4),
                action = (UnityAction) (() => this.Talk("ConductorPre04"))
              }
            }
          }
        });
      }
      else
      {
        playerResponseList.Add(1, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WhatsWrong),
          action = (UnityAction) (() => this.Talk("ConductorPre01b"))
        });
        this.AddNode("ConductorPre01b", new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.NPC_Conductor_Cycle01_R1
          },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle02_O5),
                action = (UnityAction) (() => this.Talk("ConductorPre02b"))
              }
            }
          }
        });
        this.AddNode("ConductorPre02b", new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.NPC_Conductor_Cycle02_D03
          },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle01_O3),
                action = (UnityAction) (() => this.Talk("ConductorPre03"))
              }
            },
            {
              2,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.NPC_Conductor_Cycle01_O4),
                action = (UnityAction) (() => this.Talk("ConductorPre04"))
              }
            }
          }
        });
      }
      this.AddNode("ConductorPre03", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Conductor_Cycle01_R3
        }
      });
      this.AddNode("ConductorPre04", new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NPC_Conductor_Cycle01_R4
        }
      });
    }
  }

  private void HandleBillieDialogue(Dictionary<int, Response> playerResponseList)
  {
    playerResponseList.Add(-2, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.NPC_Billie_O1),
      action = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<SalonCutscene>()?.Begin())
    });
    playerResponseList.Add(10, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  private void HandleWeedilDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (ScenePortalManager.ActiveSceneName.Equals("WeedBoss"))
    {
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Weedil_O3),
        action = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<JumpRopeGameController>()?.RestartJumpGame())
      });
      playerResponseList.Add(-1, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.RNPC_Catherine_Cycle09_O1b),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
    else
    {
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Weedil_O4),
        action = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<BossWeedController>()?.AskToPlayAlone())
      });
      playerResponseList.Add(-1, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.BossWeedIntro_O07B),
        action = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<BossWeedController>()?.AskToRecruitHelp())
      });
      playerResponseList.Add(10, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.BossWeedIntro_O07C),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
  }

  private void HandleHungrySlimeDialogue(Dictionary<int, Response> playerResponseList)
  {
    playerResponseList.Add(-2, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_HungrySlime_O1),
      action = (UnityAction) (() =>
      {
        UnityEngine.Object.FindObjectOfType<BossCraftingController>()?.OpenBundle();
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
    playerResponseList.Add(10, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  private void HandleTicketMonsterDialogue(Dictionary<int, Response> playerResponseList)
  {
    playerResponseList.Add(-2, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_TicketMonster_O1),
      action = (UnityAction) (() => this.npc.OpenShopUI())
    });
    playerResponseList.Add(10, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NoThanks),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  private void HandleRupertDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (!Player.Instance.QuestList.HasQuest("RiddleMeThisQuest"))
      return;
    playerResponseList.Add(-2, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_Rupert_Riddle_O1),
      action = (UnityAction) (() => UnityEngine.Object.FindObjectOfType<TreeRiddleCutscene>()?.Begin())
    });
  }

  private void HandleCovingtonDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MuseumTalkToCuratorCutscene"))
    {
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.WhatIsThisPlace),
        action = (UnityAction) (() =>
        {
          UnityEngine.Object.FindObjectOfType<MuseumTalkToCuratorCutscene>()?.Begin();
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
      playerResponseList.Add(-3, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O5),
        action = (UnityAction) (() =>
        {
          UnityEngine.Object.FindObjectOfType<MuseumTalkToCuratorCutscene>()?.Begin();
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
    else
    {
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.WhatIsThisPlace),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
      playerResponseList.Add(-3, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O2),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
      playerResponseList.Add(-4, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O3),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
      playerResponseList.Add(-5, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Covington_O4),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
  }

  private void HandlePeterBoatDialogue(Dictionary<int, Response> playerResponseList)
  {
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Peter_Boat_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() =>
            {
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          }
        }
      }
    });
    this.AddNode("RepeatPlan", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Peter_Boat_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Alright),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("GiveBombFish", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Peter_Boat_D3
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Peter_Boat_O4),
            action = (UnityAction) (() =>
            {
              UnityEngine.Object.FindObjectOfType<BossFishGameController>()?.OpenFishBundle();
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          }
        }
      }
    });
    this.AddNode("GoHome", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Peter_Boat_D4
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_CatherinesPlan_FarewellText_00),
            action = (UnityAction) (() =>
            {
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(350.8f, 66.99837f), "2playerfarm");
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BossFishingIntro_O5B),
            action = (UnityAction) (() =>
            {
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          }
        }
      }
    });
    if (ScenePortalManager.ActiveSceneName.Equals("2playerfarm"))
    {
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.BossFishingIntro_O5A),
        action = (UnityAction) (() =>
        {
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(108f, 124.98f), "Herman");
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
      playerResponseList.Add(8, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.BossFishingIntro_O2),
        action = (UnityAction) (() => this.Talk("About"))
      });
      playerResponseList.Add(10, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.BossFishingIntro_O5B),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
    else
    {
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Peter_Boat_O1),
        action = (UnityAction) (() => this.Talk("RepeatPlan"))
      });
      playerResponseList.Add(8, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Peter_Boat_O2),
        action = (UnityAction) (() => this.Talk("GiveBombFish"))
      });
      playerResponseList.Add(10, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Peter_Boat_O3),
        action = (UnityAction) (() => this.Talk("GoHome"))
      });
      playerResponseList.Add(11, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
  }

  private void HandleBlossomDialogue(Dictionary<int, Response> playResponseList)
  {
    this.AddNode("About", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Blossom_Cycle00_R1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Alright),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("SeasonalTokens", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Blossom_Cycle00_R2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Alright),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    playResponseList.Add(-2, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0>" + ScriptLocalization.WhatAreYouSelling),
      action = (UnityAction) (() => this.npc.OpenShopUI())
    });
    playResponseList.Add(8, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
      action = (UnityAction) (() => this.Talk("About"))
    });
    playResponseList.Add(9, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_Blossom_Cycle00_O2),
      action = (UnityAction) (() => this.Talk("SeasonalTokens"))
    });
    playResponseList.Add(10, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  private void HandleCharonDialogue(Dictionary<int, Response> playerResponseList)
  {
    if (!ScenePortalManager.ActiveSceneName.Equals("AltarFishingReward"))
    {
      bool flag = (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DynusAltarFishing") || Player.Instance.Inventory.HasEnough(1258, 1)) && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FishingRoom");
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeDefeated"))
        playerResponseList.Add(3, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NPC_Charon_O5),
          action = (UnityAction) (() =>
          {
            SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(108.6667f, 143.7784f), "AltarFishingReward");
            UnityAction onEnd = this.OnEnd;
            if (onEnd == null)
              return;
            onEnd();
          }),
          enabled = flag
        });
      playerResponseList.Add(10, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_04),
        action = (UnityAction) (() =>
        {
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    }
    else
      playerResponseList.Add(5, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.NPC_Charon_O6),
        action = (UnityAction) (() =>
        {
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(134.5833f, 129.813f), "Sewer");
          UnityAction onEnd = this.OnEnd;
          if (onEnd == null)
            return;
          onEnd();
        })
      });
    foreach (KeyValuePair<int, Response> playerResponse in playerResponseList)
    {
      if (playerResponse.Value.responseText().Contains("apart") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Apartment"))
        playerResponse.Value.enabled = false;
    }
  }

  private void HandleDynusDialogue(Dictionary<int, Response> playerResponseList)
  {
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_03),
          action = (UnityAction) (() => this.Talk("CheckFight"))
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_04),
          action = (UnityAction) (() => { })
        }
      }
    };
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AppeasedDynus") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BeatDynus"))
      dictionary.Add(0, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_02),
        action = (UnityAction) (() =>
        {
          if (DynusAltarStatus.GetNumAltars() >= 7)
            this.Talk("CompleteOffering", onComplete: new UnityAction(this.CompleteDynusOffering));
          else
            this.Talk("IncompleteOffering");
        })
      });
    this.AddNode("Confront", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight05
      },
      responses = dictionary
    });
    this.AddNode("CheckFight", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight06
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_05),
            action = (UnityAction) (() => this.Talk("Fight", onComplete: new UnityAction(this.FightDynus)))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_01),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.AddNode("CompleteOffering", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight07
      }
    });
    this.AddNode("IncompleteOffering", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight08
      }
    });
    this.AddNode("Fight", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight09
      }
    });
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FoughtDynus"))
      playerResponseList.Add(-2, new Response()
      {
        responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.Quest_ConfrontingDynus_Option_00),
        action = (UnityAction) (() => this.Talk("Confront"))
      });
    playerResponseList.Add(15, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  private void FightDynus() => UnityEngine.Object.FindObjectOfType<DynusCutscene>()?.Fight();

  private void CompleteDynusOffering()
  {
    UnityEngine.Object.FindObjectOfType<DynusCutscene>()?.CompleteOffering();
  }

  private void HandleCarnivalNPCDialogue(
    Dictionary<int, Response> playerResponseList,
    string response,
    UnityAction playGame)
  {
    playerResponseList.Add(-2, new Response()
    {
      responseText = (StringFunction) (() => " <sprite=\"ticket_icon\" index=0>" + response),
      action = playGame
    });
    playerResponseList.Add(10, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
      action = (UnityAction) (() =>
      {
        UnityAction onEnd = this.OnEnd;
        if (onEnd == null)
          return;
        onEnd();
      })
    });
  }

  public void Talk(string key, bool cancelDialogue = true, UnityAction onComplete = null)
  {
    if (!this.questToTurnIn.IsNullOrWhitespace() && Player.Instance.QuestList.HasQuest(this.questToTurnIn) && (this.QuestIcons.QuestIsComplete || Player.Instance.QuestList.GetQuest(this.questToTurnIn).CheckForCompletion((QuestPanel) null)) && key == "00" && this.readyToTurnInQuest)
    {
      QuestAsset quest = SingletonBehaviour<QuestManager>.Instance.GetQuest(this.questToTurnIn);
      if (!quest.endTex.IsNullOrWhitespace())
      {
        Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
        for (int index = 0; index < quest.farewellMessages.Count; ++index)
        {
          string s = LocalizeText.TranslateText(quest.farewellMessages[index].keyFarewellText, quest.farewellMessages[index].farewellText);
          dictionary.Add(index + 1, new Response()
          {
            responseText = (StringFunction) (() => s),
            action = (UnityAction) (() =>
            {
              this.CompleteQuest();
              UnityAction onEnd = this.OnEnd;
              if (onEnd == null)
                return;
              onEnd();
            })
          });
        }
        string str = LocalizeText.TranslateText(quest.keyEndTex, quest.endTex);
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>() { str };
        dialogue.responses = dictionary;
        UnityAction onComplete1 = onComplete;
        instance.PushDialogue(dialogue, onComplete1);
      }
      else
        this.CompleteQuest();
    }
    else if (this.tree.ContainsKey(key))
    {
      if (cancelDialogue)
        DialogueController.Instance.CancelDialogue(false);
      DialogueController.Instance.PushDialogue(this.tree[key], onComplete);
    }
    else
    {
      UnityAction onEnd = this.OnEnd;
      if (onEnd != null)
        onEnd();
      this.npc.EndInteract(0);
      DialogueController.Instance.CancelDialogue();
    }
  }

  public void CompleteQuest(UnityAction onComplete = null)
  {
    if (this.questToTurnIn.IsNullOrWhitespace())
      return;
    Player.Instance.QuestList.CompleteQuest(this.questToTurnIn, (UnityAction) (() => this.CleanUpFinishedQuest(onComplete)));
  }

  public void CleanUpFinishedQuest(UnityAction onComplete = null)
  {
    if (onComplete != null)
      onComplete();
    UnityAction onQuestComplete = this.onQuestComplete;
    if (onQuestComplete != null)
      onQuestComplete();
    this.npc.Emote(false, 0.0f);
    UnityAction onQuestTurnIn = this.onQuestTurnIn;
    if (onQuestTurnIn != null)
      onQuestTurnIn();
    this.onQuestTurnIn = (UnityAction) null;
    this.HandleQuestComplete(this.questToTurnIn);
    this.questToTurnIn = "";
    if ((UnityEngine.Object) this.npc != (UnityEngine.Object) null)
    {
      if (this.npc.OriginalName.Equals("Wesley") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
        return;
      this.npc.AddRelationship(2f);
    }
    this.QuestNotReadyToTurnIn();
  }

  private void HandleQuestComplete(string turnedInQuest)
  {
    if (!(turnedInQuest == "JourneyToWithergate6Quest"))
      return;
    Player.Instance.QuestList.StartQuest("ConfrontingDynus1Quest");
  }

  public void QuestReadyToTurnIn(string quest, UnityAction onQuestTurnIn = null)
  {
    this.QuestIcons?.QuestComplete();
    this.questToTurnIn = quest;
    this.onQuestTurnIn = onQuestTurnIn;
  }

  public void QuestNotReadyToTurnIn()
  {
    this.QuestIcons?.NoQuest();
    this.questToTurnIn = (string) null;
  }

  private void HandleTextFunction(DialogueBlock dialogueBlock)
  {
    UnityAction<DialogueBlock> textFunction = this.TextFunction;
    if (textFunction == null)
      return;
    textFunction(dialogueBlock);
  }
}
