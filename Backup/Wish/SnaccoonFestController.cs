// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonFestController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SnaccoonFestController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static SnaccoonFestController Instance;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private NPCAI gorwin;
  [Header("GameObjects")]
  public GameObject HideDuringEvent;
  public GameObject UnhideDuringEvent;
  public CinematicCamera MiniGameCam;
  public GameObject PlayerBasket;
  [Header("Cutscenes")]
  [SerializeField]
  private Cutscene snaccoonFestInfoCutscene;
  [Header("NPC Dialogue")]
  [SerializeField]
  private DialogueDataType[] preEventOLs;
  [SerializeField]
  private DialogueDataType[] postEventOLs;

  public int Order => 1000;

  public void Initialize()
  {
    SnaccoonFestController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    this.SetPreEventOLs();
    this.GorwinStartGame();
  }

  public void SetUpMiniGame() => this.snaccoonFestInfoCutscene.Begin();

  public void StartMiniGame() => SnaccoonFestMiniGameController.Instance.StartGame();

  public void EndMiniGame()
  {
    this.HideDuringEvent.SetActive(true);
    this.UnhideDuringEvent.SetActive(false);
    this.GorwinLeaveEvent();
    this.SetPostEventOLs();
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

  private void GorwinStartGame()
  {
    this.gorwin.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SnaccoonFest_Event_Starting_D5
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SnaccoonFest_Event_Starting_R2),
            action = (UnityAction) (() =>
            {
              this.gorwin.EndInteract(0);
              this.SetUpMiniGame();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NotYet),
            action = (UnityAction) (() => this.ResponseDialogue(this.gorwin, ScriptLocalization.SnaccoonFest_Event_Starting_D3))
          }
        }
      }
    });
  }

  private void GorwinLeaveEvent()
  {
    this.gorwin.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SnaccoonFestival_LeaveEvent_D1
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
              this.gorwin.EndInteract(0);
              this.ReturnToPlayerFarm();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.IdLikeToStayALittleLonger),
            action = (UnityAction) (() => this.ResponseDialogue(this.gorwin, ScriptLocalization.ChangeYourMindLetMeKnow))
          }
        }
      }
    });
  }

  public void ReturnToPlayerFarm()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(51.5f, 54.97755f), "NelvariPlayerHouse", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("SnaccoonFestival3Quest")), (UnityAction) (() =>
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

  private void SetPreEventOLs()
  {
    foreach (NPCAI npc in this.npcs)
      this.SetNPCOLs(npc, this.preEventOLs);
  }

  public void SetPostEventOLs()
  {
    foreach (NPCAI npc in this.npcs)
      this.SetNPCOLs(npc, this.postEventOLs);
  }

  private void SetNPCOLs(NPCAI npc, DialogueDataType[] oneliners)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType oneliner in oneliners)
    {
      if (oneliner.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(oneliner.keyOpening, oneliner.opening);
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
}
