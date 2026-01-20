// Decompiled with JetBrains decompiler
// Type: Wish.FurnitureFestivalController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FurnitureFestivalController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static FurnitureFestivalController Instance;
  private Season curSeason;
  [SerializeField]
  private Cutscene AuctionCutscene;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI[] npcsScattered;
  [SerializeField]
  private DialogueDataType[] preAuctionOLs;
  [SerializeField]
  private DialogueDataType[] postAuctionOLs;
  [Header("NPCs w/Unique Animations")]
  [Header("All Seasons")]
  [SerializeField]
  private NPCAI anne;
  [SerializeField]
  private MeshGenerator anneMesh;
  [Header("Spring")]
  [SerializeField]
  private NPCAI catherine;
  [SerializeField]
  private MeshGenerator catherineMesh;
  [Header("NPCs GameObjects")]
  [SerializeField]
  private GameObject npcsGroupedGO;
  [SerializeField]
  private GameObject npcsScatteredGO;
  [Header("Lockable NPCs")]
  [SerializeField]
  private GameObject[] wesley;
  [SerializeField]
  private GameObject[] kai;
  [SerializeField]
  private GameObject[] vivi;
  [SerializeField]
  private GameObject[] miyeon;
  [SerializeField]
  private GameObject[] shang;
  [SerializeField]
  private GameObject[] karish;
  [SerializeField]
  private GameObject[] zaria;
  [SerializeField]
  private GameObject[] elyssia;
  [SerializeField]
  private GameObject[] thorian;

  private void Awake() => FurnitureFestivalController.Instance = this;

  public int Order => 1000;

  public void Initialize()
  {
    FurnitureFestivalController.Instance = this;
    this.curSeason = SingletonBehaviour<DayCycle>.Instance.Season;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.InitializeUniqueNPCs));
    this.SetBernardAuctionEventOL();
    foreach (NPCAI npc in this.npcsScattered)
      this.SetNPCPreAuctionOLs(npc);
  }

  public void ToggleNPCVisibility(bool showScattered)
  {
    this.npcsScatteredGO.SetActive(showScattered);
    this.npcsGroupedGO.SetActive(!showScattered);
  }

  public void ResponseDialogue(NPCAI npc, string response)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => "See ya."),
            action = (UnityAction) (() => npc.EndInteract(0))
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  private void SetBernardAuctionEventOL()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Auction_Event_Start1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.FurnitureFest_Auction_Event_Start2),
            action = (UnityAction) (() =>
            {
              this.bernard.EndInteract(0);
              this.AuctionCutscene.Begin();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImNotReadyYet),
            action = (UnityAction) (() => this.ResponseDialogue(this.bernard, ScriptLocalization.FurnitureFest_Auction_Event_Start5))
          }
        }
      }
    });
  }

  private void SetBernardLeaveEventOL()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Leave
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ReadyToLeave),
            action = (UnityAction) (() =>
            {
              this.bernard.EndInteract(0);
              this.ReturnToPlayerFarm();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.IdLikeToStayALittleLonger),
            action = (UnityAction) (() => this.ResponseDialogue(this.bernard, ScriptLocalization.ChangeYourMindLetMeKnow))
          }
        }
      }
    });
  }

  private void ReturnToPlayerFarm()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() =>
    {
      switch (this.curSeason)
      {
        case Season.Spring:
          Player.Instance.QuestList.CompleteQuest("FurnFestSp3Quest");
          break;
        case Season.Summer:
          Player.Instance.QuestList.CompleteQuest("FurnFestSum3Quest");
          break;
        case Season.Fall:
          Player.Instance.QuestList.CompleteQuest("FurnFestFall3Quest");
          break;
        case Season.Winter:
          Player.Instance.QuestList.CompleteQuest("FurnFestWin3Quest");
          break;
      }
    }), (UnityAction) (() =>
    {
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
      int year = time.Year;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int month = time.Month;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int day = time.Day;
      int hour = Mathf.Clamp(23, 6, 23);
      DateTime dateTime = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc);
      instance.Time = dateTime;
      Player.Instance.facingDirection = Direction.South;
    }));
  }

  private void SetNPCPreAuctionOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType preAuctionOl in this.preAuctionOLs)
    {
      if (preAuctionOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(preAuctionOl.keyOpening, preAuctionOl.opening);
        break;
      }
    }
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
  }

  public void UpdateNPCPostAuctionOLs()
  {
    this.SetBernardLeaveEventOL();
    foreach (NPCAI npc in this.npcsScattered)
      this.SetNPCPostAuctionOLs(npc);
  }

  private void SetNPCPostAuctionOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType postAuctionOl in this.postAuctionOLs)
    {
      if (postAuctionOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(postAuctionOl.keyOpening, postAuctionOl.opening);
        break;
      }
    }
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
  }

  private void InitializeUniqueNPCs()
  {
    this.anne.SetAnimationState(8, Direction.South, (UnityEngine.AnimationClip) null);
    DOVirtual.DelayedCall(4f, (TweenCallback) (() => this.anneMesh.SetDefault()));
    if (this.curSeason == Season.Spring)
    {
      this.catherine.SetAnimationState(8, Direction.South, (UnityEngine.AnimationClip) null);
      DOVirtual.DelayedCall(4f, (TweenCallback) (() => this.catherineMesh.SetDefault()));
    }
    this.HidingNPCs(this.wesley, "UnlockedWesley");
    this.HidingNPCs(this.kai, "UnlockedKai");
    this.HidingNPCs(this.vivi, "UnlockedVivi");
    this.HidingNPCs(this.miyeon, "UnlockedMiyeon");
    this.HidingNPCs(this.shang, "UnlockedShang");
    this.HidingNPCs(this.karish, "UnlockedKarish");
    this.HidingNPCs(this.zaria, "CuredZaria");
    this.HidingNPCs(this.elyssia, "UnlockedElyssia");
    this.HidingNPCs(this.thorian, "UnlockedThorian");
  }

  private void HidingNPCs(GameObject[] npc, string progress)
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progress))
      return;
    foreach (GameObject gameObject in npc)
      gameObject.gameObject.SetActive(false);
  }
}
