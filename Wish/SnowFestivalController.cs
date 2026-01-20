// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalController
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

public class SnowFestivalController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static SnowFestivalController Instance;
  [SerializeField]
  private Cutscene startingCutscene;
  [SerializeField]
  private Cutscene resultsCutscene;
  public bool IsOnDariusTeam;
  public bool IsOnLuciaTeam;
  public bool IsMiniGameWon;
  public bool IsDariusTeamWon;
  public bool IsLuciaTeamWon;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI[] npcsScattered;
  [Header("Dialogue")]
  [SerializeField]
  private DialogueDataType[] preEventOLs;
  [SerializeField]
  private DialogueDataType[] postEventLuciaWinOLs;
  [SerializeField]
  private DialogueDataType[] postEventLuciaPlayerWinOLs;
  [SerializeField]
  private DialogueDataType[] postEventDariusWinOLs;
  [SerializeField]
  private DialogueDataType[] postEventDariusPlayerWinOLs;
  [Header("NPCs GameObjects")]
  public GameObject npcsScatteredGO;
  public GameObject npcsGroupedGO;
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

  public int Order => 1000;

  public void Initialize()
  {
    SnowFestivalController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    DOVirtual.DelayedCall(0.1f, new TweenCallback(this.HideNPCs));
    this.BernardStartGame();
    foreach (NPCAI npc in this.npcsScattered)
      this.SetNPCPreEventOLs(npc);
  }

  public void FinishMiniGame(bool isGameWon)
  {
    this.IsMiniGameWon = isGameWon;
    if (isGameWon)
    {
      if (this.IsOnLuciaTeam)
      {
        this.IsLuciaTeamWon = true;
        foreach (NPCAI npc in this.npcsScattered)
          this.SetNPCLuciaPlayerWonOLs(npc);
      }
      else
      {
        this.IsDariusTeamWon = true;
        foreach (NPCAI npc in this.npcsScattered)
          this.SetNPCDariusPlayerWonOLs(npc);
      }
    }
    else if (this.IsOnLuciaTeam)
    {
      this.IsDariusTeamWon = true;
      foreach (NPCAI npc in this.npcsScattered)
        this.SetNPCDariusWonOLs(npc);
    }
    else
    {
      this.IsLuciaTeamWon = true;
      foreach (NPCAI npc in this.npcsScattered)
        this.SetNPCLuciaWonOLs(npc);
    }
    this.SetBernardLeaveEventOL();
    this.resultsCutscene.Begin();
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
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => npc.EndInteract(0))
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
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
          1,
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
          2,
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
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("SnowFest2Quest")), (UnityAction) (() =>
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

  private void BernardStartGame()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SnowFest_Event_Starting_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SnowFest_Event_Starting_O1),
            action = (UnityAction) (() =>
            {
              this.bernard.EndInteract(0);
              this.startingCutscene.Begin();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NotYet),
            action = (UnityAction) (() => this.bernard.EndInteract(0))
          }
        }
      }
    });
  }

  private void SetNPCPreEventOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType preEventOl in this.preEventOLs)
    {
      if (preEventOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(preEventOl.keyOpening, preEventOl.opening);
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

  private void SetNPCLuciaPlayerWonOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType luciaPlayerWinOl in this.postEventLuciaPlayerWinOLs)
    {
      if (luciaPlayerWinOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(luciaPlayerWinOl.keyOpening, luciaPlayerWinOl.opening);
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

  private void SetNPCLuciaWonOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType postEventLuciaWinOl in this.postEventLuciaWinOLs)
    {
      if (postEventLuciaWinOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(postEventLuciaWinOl.keyOpening, postEventLuciaWinOl.opening);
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

  private void SetNPCDariusPlayerWonOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType dariusPlayerWinOl in this.postEventDariusPlayerWinOLs)
    {
      if (dariusPlayerWinOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(dariusPlayerWinOl.keyOpening, dariusPlayerWinOl.opening);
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

  private void SetNPCDariusWonOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType eventDariusWinOl in this.postEventDariusWinOLs)
    {
      if (eventDariusWinOl.nameDialogue.Contains(npc.OriginalName))
      {
        LocalizeText.TranslateText(eventDariusWinOl.keyOpening, eventDariusWinOl.opening);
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

  private void HideNPCs()
  {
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
