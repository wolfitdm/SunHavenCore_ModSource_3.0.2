// Decompiled with JetBrains decompiler
// Type: Wish.AuctionCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class AuctionCutscene : Cutscene
{
  public GameObject CinCam;
  [Header("Auction Items")]
  public AuctionedItem[] AuctionedItems;
  private int round;
  private bool isFirstRound;
  private bool isRoundCompleted;
  private bool hasEnoughMoney;
  [Header("NPCs")]
  public GameObject AuctionMaster;
  public NPCAI Anne;
  public NPCAI Darius;
  public NPCAI Lucia;
  public NPCAI Xyla;
  public NPCAI Catherine;
  public NPCAI Claude;

  public override void Initialize()
  {
    base.Initialize();
    this.AuctionMaster.SetActive(false);
    FurnitureFestivalController.Instance.ToggleNPCVisibility(true);
    this.CinCam.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    FurnitureFestivalController.Instance.UpdateNPCPostAuctionOLs();
  }

  protected override IEnumerator SceneRoutine()
  {
    AuctionCutscene auctionCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox("Bernard");
    yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.FurnitureFest_Auction_Event_Start3, true);
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(auctionCutscene.\u003CSceneRoutine\u003Eb__15_0), new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Intro_Furniture_Fest_Auction_Cutscene, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isFirstRound = true;
    auctionCutscene.isRoundCompleted = true;
    auctionCutscene.UpdateRound();
  }

  private IEnumerator AuctionRugOfLuxury()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isRoundCompleted = false;
    bool isBidding = false;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingle($"{ScriptLocalization.Furniture_Fest_Auction_Rug_01}[]{auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Starting_Bid_01, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0])}", new List<(string, UnityAction)>()
    {
      (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), (UnityAction) (() => isBidding = true)),
      (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
    }, false);
    if (auctionCutscene.IsPlayerStillBidding(isBidding))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Hear_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]) + "[]...[]2...", false);
      DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName);
      yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0].ToString()}!!", false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0]), new List<(string, UnityAction)>()
      {
        (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), (UnityAction) (() => isBidding = true)),
        (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
      }, false);
      if (auctionCutscene.IsPlayerStillBidding(isBidding))
      {
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName, isRefreshBust: false);
        yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1].ToString()}.", false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Rug_02, new List<(string, UnityAction)>()
        {
          (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), (UnityAction) (() => isBidding = true)),
          (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
        }, false);
        if (auctionCutscene.IsPlayerStillBidding(isBidding))
        {
          DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName, isRefreshBust: false);
          yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Rug_03, false);
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
          yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Sold, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), false);
          auctionCutscene.StartCoroutine(auctionCutscene.GiveWonItem(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]));
        }
      }
    }
  }

  private IEnumerator AuctionTableOfLuxury()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isRoundCompleted = false;
    bool isBidding = false;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingle($"{ScriptLocalization.Furniture_Fest_Auction_Table_01}[]{auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Starting_Bid_02, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0])}", new List<(string, UnityAction)>()
    {
      (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), (UnityAction) (() => isBidding = true)),
      (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
    }, false);
    if (auctionCutscene.IsPlayerStillBidding(isBidding))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Hear_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]) + "[]...[]2...", false);
      DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName);
      yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0].ToString()}!!", false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0]), new List<(string, UnityAction)>()
      {
        (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), (UnityAction) (() => isBidding = true)),
        (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
      }, false);
      if (auctionCutscene.IsPlayerStillBidding(isBidding))
      {
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName);
        yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Table_02, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1]), false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Table_03, new List<(string, UnityAction)>()
        {
          (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), (UnityAction) (() => isBidding = true)),
          (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
        }, false);
        if (auctionCutscene.IsPlayerStillBidding(isBidding))
        {
          DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName);
          yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Table_04, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[2]), false);
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
          yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Table_05, new List<(string, UnityAction)>()
          {
            (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), (UnityAction) (() => isBidding = true)),
            (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
          }, false);
          if (auctionCutscene.IsPlayerStillBidding(isBidding))
          {
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName, isRefreshBust: false);
            yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Table_06, false);
            DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
            yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Sold, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), false);
            auctionCutscene.StartCoroutine(auctionCutscene.GiveWonItem(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]));
          }
        }
      }
    }
  }

  private IEnumerator AuctionEndTableOfLuxury()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isRoundCompleted = false;
    bool isBidding = false;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingle($"{ScriptLocalization.Furniture_Fest_Auction_End_Table_01}[]{auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0])}", new List<(string, UnityAction)>()
    {
      (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), (UnityAction) (() => isBidding = true)),
      (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
    }, false);
    if (auctionCutscene.IsPlayerStillBidding(isBidding))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Hear_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]) + "[]...[]2...", false);
      DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Lucia.Bust, auctionCutscene.Lucia.NPCName);
      yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0].ToString()}!!", false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0]), new List<(string, UnityAction)>()
      {
        (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), (UnityAction) (() => isBidding = true)),
        (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
      }, false);
      if (auctionCutscene.IsPlayerStillBidding(isBidding))
      {
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Lucia.Bust, auctionCutscene.Lucia.NPCName, isRefreshBust: false);
        yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_End_Table_02, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1]), false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_End_Table_03, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1]), new List<(string, UnityAction)>()
        {
          (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), (UnityAction) (() => isBidding = true)),
          (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
        }, false);
        if (auctionCutscene.IsPlayerStillBidding(isBidding))
        {
          DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Lucia.Bust, auctionCutscene.Lucia.NPCName, isRefreshBust: false);
          yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[2].ToString() + " <sprite=\"gold_icon\" index=0>!", false);
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
          yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_End_Table_04, new List<(string, UnityAction)>()
          {
            (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), (UnityAction) (() => isBidding = true)),
            (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
          }, false);
          if (auctionCutscene.IsPlayerStillBidding(isBidding))
          {
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Lucia.Bust, auctionCutscene.Lucia.NPCName, isRefreshBust: false);
            yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[3].ToString()}...", false);
            DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
            yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_End_Table_05, new List<(string, UnityAction)>()
            {
              (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]), (UnityAction) (() => isBidding = true)),
              (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
            }, false);
            if (auctionCutscene.IsPlayerStillBidding(isBidding))
            {
              DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Lucia.Bust, auctionCutscene.Lucia.NPCName, isRefreshBust: false);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_End_Table_06, false);
              DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Sold, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]), false);
              auctionCutscene.StartCoroutine(auctionCutscene.GiveWonItem(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]));
            }
          }
        }
      }
    }
  }

  private IEnumerator AuctionThroneOfLuxury()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isRoundCompleted = false;
    bool isBidding = false;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingle($"{ScriptLocalization.Furniture_Fest_Auction_Throne_01}[]{auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Starting_Bid_02, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0])}", new List<(string, UnityAction)>()
    {
      (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), (UnityAction) (() => isBidding = true)),
      (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
    }, false);
    if (auctionCutscene.IsPlayerStillBidding(isBidding))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Hear_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]) + "[]...[]2...", false);
      DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName);
      yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0].ToString()}!!", false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0]), new List<(string, UnityAction)>()
      {
        (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), (UnityAction) (() => isBidding = true)),
        (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
      }, false);
      if (auctionCutscene.IsPlayerStillBidding(isBidding))
      {
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName, isRefreshBust: false);
        yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Throne_02, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1]), false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Higher_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1]), new List<(string, UnityAction)>()
        {
          (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), (UnityAction) (() => isBidding = true)),
          (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
        }, false);
        if (auctionCutscene.IsPlayerStillBidding(isBidding))
        {
          DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName, isRefreshBust: false);
          yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[2].ToString()}.", false);
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
          yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Throne_03, new List<(string, UnityAction)>()
          {
            (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), (UnityAction) (() => isBidding = true)),
            (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
          }, false);
          if (auctionCutscene.IsPlayerStillBidding(isBidding))
          {
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName);
            yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Throne_04, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[3]), false);
            DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
            yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Throne_05, false);
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName);
            yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[4].ToString()}.", false);
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName);
            yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[5].ToString()}!", false);
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName);
            yield return (object) auctionCutscene.DialogueSingleNoResponse($"<i> <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[6].ToString()}.</i>", false);
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName);
            yield return (object) auctionCutscene.DialogueSingle($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[7].ToString()}!", new List<(string, UnityAction)>()
            {
              (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]), (UnityAction) (() => isBidding = true)),
              (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
            }, false);
            if (auctionCutscene.IsPlayerStillBidding(isBidding))
            {
              DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Throne_06, false);
              DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Anne.Bust, auctionCutscene.Anne.NPCName, isRefreshBust: false);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Throne_07, false);
              DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Darius.Bust, auctionCutscene.Darius.NPCName);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Throne_08, false);
              DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Sold, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]), false);
              auctionCutscene.StartCoroutine(auctionCutscene.GiveWonItem(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]));
            }
          }
        }
      }
    }
  }

  private IEnumerator AuctionFannedFernOfLuxury()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isRoundCompleted = false;
    bool isBidding = false;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingle($"{ScriptLocalization.Furniture_Fest_Auction_Fern_01}[]{auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Starting_Bid_02, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0])}", new List<(string, UnityAction)>()
    {
      (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), (UnityAction) (() => isBidding = true)),
      (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
    }, false);
    if (auctionCutscene.IsPlayerStillBidding(isBidding))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Hear_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]) + "[]...[]2...", false);
      DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Xyla.Bust, auctionCutscene.Xyla.NPCName);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Fern_02, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0]), false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Fern_03, new List<(string, UnityAction)>()
      {
        (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), (UnityAction) (() => isBidding = true)),
        (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
      }, false);
      if (auctionCutscene.IsPlayerStillBidding(isBidding))
      {
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Xyla.Bust, auctionCutscene.Xyla.NPCName, isRefreshBust: false);
        yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Fern_04, false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Higher_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), false);
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Catherine.Bust, auctionCutscene.Catherine.NPCName);
        yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1].ToString()}.", false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Fern_05, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1]), new List<(string, UnityAction)>()
        {
          (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), (UnityAction) (() => isBidding = true)),
          (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
        }, false);
        if (auctionCutscene.IsPlayerStillBidding(isBidding))
        {
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
          yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Fern_06, true);
          DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Catherine.Bust, auctionCutscene.Catherine.NPCName, isRefreshBust: false);
          yield return (object) auctionCutscene.DialogueSingle(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Fern_07, auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[2]), new List<(string, UnityAction)>()
          {
            (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), (UnityAction) (() => isBidding = true)),
            (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
          }, false);
          if (auctionCutscene.IsPlayerStillBidding(isBidding))
          {
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Catherine.Bust, auctionCutscene.Catherine.NPCName, isRefreshBust: false);
            yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Fern_08, false);
            DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
            yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Sold, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), false);
            auctionCutscene.StartCoroutine(auctionCutscene.GiveWonItem(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]));
          }
        }
      }
    }
  }

  private IEnumerator AuctionBedOfLuxury()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isRoundCompleted = false;
    bool isBidding = false;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Bed_01 + auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Starting_Bid_02, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), new List<(string, UnityAction)>()
    {
      (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]), (UnityAction) (() => isBidding = true)),
      (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
    }, false);
    if (auctionCutscene.IsPlayerStillBidding(isBidding))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Hear_Bid, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[0]) + "[]...[]2...", false);
      DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Claude.Bust, auctionCutscene.Claude.NPCName);
      yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[0].ToString()}.", false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
      yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Bed_02, new List<(string, UnityAction)>()
      {
        (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[1]), (UnityAction) (() => isBidding = true)),
        (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
      }, false);
      if (auctionCutscene.IsPlayerStillBidding(isBidding))
      {
        DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Claude.Bust, auctionCutscene.Claude.NPCName, isRefreshBust: false);
        yield return (object) auctionCutscene.DialogueSingleNoResponse($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[1].ToString()}.", false);
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
        yield return (object) auctionCutscene.DialogueSingle(ScriptLocalization.Furniture_Fest_Auction_Bed_03, new List<(string, UnityAction)>()
        {
          (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[2]), (UnityAction) (() => isBidding = true)),
          (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
        }, false);
        if (auctionCutscene.IsPlayerStillBidding(isBidding))
        {
          DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Claude.Bust, auctionCutscene.Claude.NPCName, isRefreshBust: false);
          yield return (object) auctionCutscene.DialogueSingle($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[2].ToString()}.", new List<(string, UnityAction)>()
          {
            (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[3]), (UnityAction) (() => isBidding = true)),
            (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
          }, false);
          if (auctionCutscene.IsPlayerStillBidding(isBidding))
          {
            DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Claude.Bust, auctionCutscene.Claude.NPCName, isRefreshBust: false);
            yield return (object) auctionCutscene.DialogueSingle($" <sprite=\"gold_icon\" index=0>{auctionCutscene.AuctionedItems[auctionCutscene.round].NPCBids[3].ToString()}.", new List<(string, UnityAction)>()
            {
              (auctionCutscene.CheckPrice(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]), (UnityAction) (() => isBidding = true)),
              (ScriptLocalization.Furniture_Fest_Auction_Pass, (UnityAction) (() => isBidding = false))
            }, false);
            if (auctionCutscene.IsPlayerStillBidding(isBidding))
            {
              DialogueController.Instance.SetDialogueBustVisuals(auctionCutscene.Claude.Bust, auctionCutscene.Claude.NPCName, isRefreshBust: false);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Bed_04, false);
              DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
              yield return (object) auctionCutscene.DialogueSingleNoResponse(auctionCutscene.UpdateBid(ScriptLocalization.Furniture_Fest_Auction_Have_Sold, auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]), false);
              auctionCutscene.StartCoroutine(auctionCutscene.GiveWonItem(auctionCutscene.AuctionedItems[auctionCutscene.round].PlayerBids[4]));
            }
          }
        }
      }
    }
  }

  private IEnumerator AuctionEnd()
  {
    AuctionCutscene auctionCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_End, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(auctionCutscene.\u003CAuctionEnd\u003Eb__22_0), new UnityAction(((Cutscene) auctionCutscene).Continue));
  }

  private string UpdateBid(string bid, int amt)
  {
    return Regex.Replace(Regex.Replace(Regex.Replace(bid, "1111", amt.ToString()) ?? "", "Item.GOLD_ICON", "<sprite=\"gold_icon\" index=0>") ?? "", "Item.TICKET_ICON", "<sprite=\"ticket_icon\" index=0>") ?? "";
  }

  private bool IsPlayerStillBidding(bool bidding)
  {
    if (bidding)
    {
      if (this.hasEnoughMoney)
        return true;
      this.StartCoroutine(this.NotEnoughMoney());
      return false;
    }
    this.StartCoroutine(this.PassOnItem());
    return false;
  }

  private void UpdateRound()
  {
    if (!this.isRoundCompleted || this.round > this.AuctionedItems.Length - 1)
      return;
    if (!this.isFirstRound)
      ++this.round;
    if (this.round <= this.AuctionedItems.Length - 1)
    {
      this.GetItemAuctioned();
    }
    else
    {
      for (int index = 0; index < this.AuctionedItems.Length; ++index)
        this.AuctionedItems[index].ItemForSellGO.SetActive(false);
      this.StartCoroutine(this.AuctionEnd());
    }
  }

  private void GetItemAuctioned()
  {
    for (int index = 0; index < this.AuctionedItems.Length; ++index)
      this.AuctionedItems[index].ItemForSellGO.SetActive(false);
    switch (this.AuctionedItems[this.round].ItemForSell.id)
    {
      case 4488:
        this.StartCoroutine(this.AuctionRugOfLuxury());
        break;
      case 4489:
        this.StartCoroutine(this.AuctionTableOfLuxury());
        break;
      case 4490:
        this.StartCoroutine(this.AuctionEndTableOfLuxury());
        break;
      case 4491:
        this.StartCoroutine(this.AuctionThroneOfLuxury());
        break;
      case 4492:
        this.StartCoroutine(this.AuctionFannedFernOfLuxury());
        break;
      case 4493:
        this.StartCoroutine(this.AuctionBedOfLuxury());
        break;
    }
    this.AuctionedItems[this.round].ItemForSellGO.SetActive(true);
  }

  private IEnumerator PassOnItem()
  {
    AuctionCutscene auctionCutscene = this;
    DialogueController.Instance.SetDefaultBox();
    yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Pass_Msg, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
    auctionCutscene.isFirstRound = false;
    auctionCutscene.isRoundCompleted = true;
    auctionCutscene.UpdateRound();
  }

  private string CheckPrice(int cost)
  {
    string str;
    if (GameSave.Coins < cost)
    {
      str = $"<color=\"red\">(-{cost.ToString()} <sprite=\"gold_icon\" index=0> {ScriptLocalization.Furniture_Fest_Auction_Bid})";
      this.hasEnoughMoney = false;
    }
    else
    {
      str = $"(-{cost.ToString()} <sprite=\"gold_icon\" index=0> {ScriptLocalization.Furniture_Fest_Auction_Bid})";
      this.hasEnoughMoney = true;
    }
    return str;
  }

  private IEnumerator NotEnoughMoney()
  {
    AuctionCutscene auctionCutscene = this;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Furniture_Fest_Auction_Master);
    yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Broke, true);
    auctionCutscene.isFirstRound = false;
    auctionCutscene.isRoundCompleted = true;
    auctionCutscene.UpdateRound();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
  }

  private IEnumerator GiveWonItem(int cost)
  {
    AuctionCutscene auctionCutscene = this;
    auctionCutscene.AuctionToolTip();
    yield return (object) auctionCutscene.DialogueSingleNoResponse(ScriptLocalization.Furniture_Fest_Auction_Win, true);
    Player.Instance.AddMoneyAndRegisterSource(-cost, 60000, 1, MoneySource.Exploration, showNotification: true);
    Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail(auctionCutscene.AuctionedItems[auctionCutscene.round].MailItemToPlayer.name), true);
    auctionCutscene.isFirstRound = false;
    auctionCutscene.isRoundCompleted = true;
    auctionCutscene.UpdateRound();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(((Cutscene) auctionCutscene).Continue));
    yield return (object) auctionCutscene.WaitForContinue();
  }

  private void AuctionToolTip()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (AuctionToolTip)))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Auction_Title, ScriptLocalization.Tooltips_Auction, new List<(Transform, Vector3, Direction)>(), 71, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (AuctionToolTip), true)));
  }
}
