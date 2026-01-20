// Decompiled with JetBrains decompiler
// Type: Wish.MushroomFestivalController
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

public class MushroomFestivalController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static MushroomFestivalController Instance;
  [SerializeField]
  private Cutscene startingCutscene;
  [SerializeField]
  private Cutscene resultsCutscene;
  public bool IsMiniGameWon;
  public bool EndGameEarly;
  public GameObject cameraZoom;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI bernardPlushie;
  [SerializeField]
  private NPCAI cordiStartEvent;
  [SerializeField]
  private NPCAI cordiLeaveEvent;
  [SerializeField]
  private NPCAI[] npcsScatteredPreEvent;
  [SerializeField]
  private NPCAI[] npcsScatteredEvent;
  [SerializeField]
  private NPCAI[] npcsScatteredPostEvent;
  [Header("Dialogue")]
  [SerializeField]
  private DialogueDataType[] preEventOLs;
  [SerializeField]
  private DialogueDataType[] eventOLs;
  [SerializeField]
  private DialogueDataType[] postEventOLs;
  [Header("NPCs GameObjects")]
  public GameObject npcsScatteredPreEventGO;
  public GameObject npcsGroupedGO;
  public GameObject npcsScatteredEventGO;
  public GameObject npcsScatteredPostEventGO;
  [Header("Merchants")]
  public NPCAI[] merchants;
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
    MushroomFestivalController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCs));
    this.CordiStartGame();
    foreach (NPCAI npc in this.npcsScatteredPreEvent)
      this.SetNPCPreEventOLs(npc);
  }

  public void FinishMiniGame(bool isGameWon)
  {
    this.IsMiniGameWon = isGameWon;
    this.SetCordiLeaveEventOL();
    foreach (NPCAI npc in this.npcsScatteredPostEvent)
      this.SetNPCPostEventOLs(npc);
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.resultsCutscene.Begin()));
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

  private void SetCordiLeaveEventOL()
  {
    this.cordiLeaveEvent.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MushroomFest_PostEvent_Cordi_D1 + ScriptLocalization.FurnitureFest_Leave
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_PostEvent_Cordi_O1),
            action = (UnityAction) (() => this.ResponseDialogue(this.cordiLeaveEvent, ScriptLocalization.MushroomFest_PostEvent_Cordi_R1))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_PostEvent_Cordi_O2),
            action = (UnityAction) (() => this.ResponseDialogue(this.cordiLeaveEvent, ScriptLocalization.MushroomFest_PostEvent_Cordi_R2))
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ReadyToLeave),
            action = (UnityAction) (() =>
            {
              this.cordiLeaveEvent.EndInteract(0);
              this.ReturnToPlayerFarm();
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.IdLikeToStayALittleLonger),
            action = (UnityAction) (() => this.ResponseDialogue(this.cordiLeaveEvent, ScriptLocalization.ChangeYourMindLetMeKnow))
          }
        }
      }
    });
  }

  private void ReturnToPlayerFarm()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("MushroomFestival3Quest")), (UnityAction) (() =>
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

  public void RemoveMushrooms() => Player.Instance.Inventory.RemoveAll(4393);

  private void CordiStartGame()
  {
    this.cordiStartEvent.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MushroomFest_PreEvent_Cordi_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_PreEvent_Cordi_O1),
            action = (UnityAction) (() =>
            {
              this.cordiStartEvent.EndInteract(0);
              this.SetNPCEventOLs();
              this.BernardPlushie();
              this.startingCutscene.Begin();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_PreEvent_Cordi_O2),
            action = (UnityAction) (() => this.cordiStartEvent.EndInteract(0))
          }
        }
      }
    });
  }

  private void BernardPlushie()
  {
    this.bernardPlushie.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MushroomFest_Event_Bernard_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThanksExcited),
            action = (UnityAction) (() =>
            {
              Player.Instance.Inventory.AddItem(4394, 1, true);
              this.BernardAfterPlushie();
            })
          }
        }
      }
    });
  }

  private void BernardAfterPlushie()
  {
    this.bernardPlushie.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MushroomFest_EndGameEarly_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_EndGameEarly_O1A),
            action = (UnityAction) (() => this.BernardEndGameEarly())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MushroomFest_EndGameEarly_O1B),
            action = (UnityAction) (() => this.ResponseDialogue(this.bernardPlushie, ScriptLocalization.MushroomFest_EndGameEarly_D3))
          }
        }
      }
    });
  }

  public void BernardEndGameEarly()
  {
    this.bernardPlushie.localizedDialogueTree.ResetTree();
    this.bernardPlushie.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.MushroomFest_EndGameEarly_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ThanksExcited),
            action = (UnityAction) (() =>
            {
              this.EndGameEarly = true;
              MushroomFestivalMiniGame.Instance.StopGame();
              this.bernardPlushie.EndInteract(0);
            })
          }
        }
      }
    });
    this.bernardPlushie.localizedDialogueTree.Talk("Answer");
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

  public void SetNPCEventOLs()
  {
    foreach (NPCAI npc in this.npcsScatteredEvent)
      this.SetNPCEventOLs(npc);
  }

  private void SetNPCEventOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType eventOl in this.eventOLs)
    {
      if (eventOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(eventOl.keyOpening, eventOl.opening);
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

  private void SetNPCPostEventOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType postEventOl in this.postEventOLs)
    {
      if (postEventOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(postEventOl.keyOpening, postEventOl.opening);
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
