// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalController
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

public class GardenFestivalController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static GardenFestivalController Instance;
  [SerializeField]
  private Cutscene StartingCutscene;
  public Cutscene GardenFestMiniGameInfoCutscene;
  [SerializeField]
  private Cutscene GardenFestivalMiniGameEndCutscene;
  public bool IsPestGameWon;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI raimi;
  [SerializeField]
  private NPCAI catherine;
  [SerializeField]
  private NPCAI[] npcsScattered;
  [Header("Dialogue")]
  [SerializeField]
  private DialogueDataType[] gameWonOLs;
  [SerializeField]
  private DialogueDataType[] gameLostOLs;
  [Header("NPCs GameObjects")]
  public GameObject npcsStartingGO;
  [SerializeField]
  private GameObject npcsScatteredGO;
  [SerializeField]
  private GameObject tnpcsWonGO;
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
    GardenFestivalController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCs));
    this.RaimiStartGame();
    this.SetBernardLeaveEventOL();
    this.StartingCutscene.Begin();
  }

  public void FinishPestMiniGame(bool isGameWon)
  {
    this.IsPestGameWon = isGameWon;
    foreach (NPCAI npc in this.npcsScattered)
      this.SetNPCOLs(npc);
    if (this.IsPestGameWon)
      this.CatherineFlowers();
    this.SetBernardLeaveEventOL();
    this.GardenFestivalMiniGameEndCutscene.Begin();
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
    string str = $"{(this.IsPestGameWon ? ScriptLocalization.GardenFest_Won_Bernard_OL : ScriptLocalization.GardenFest_Lost_Bernard_OL)}[]{ScriptLocalization.FurnitureFest_Leave}";
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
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
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("GardenFestival3Quest")), (UnityAction) (() =>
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

  private void RaimiStartGame()
  {
    this.raimi.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.GardenFest_Event_Starting_D9
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GardenFest_Event_Starting_O8A),
            action = (UnityAction) (() =>
            {
              this.raimi.EndInteract(0);
              this.GardenFestMiniGameInfoCutscene.Begin();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GardenFest_Event_Starting_O8B),
            action = (UnityAction) (() => this.ResponseDialogue(this.raimi, ScriptLocalization.GardenFest_Event_Starting_D10))
          }
        }
      }
    });
  }

  private void CatherineFlowers()
  {
    this.catherine.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.GardenFest_CatherineGiveFlowers_OL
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
              Player.Instance.Inventory.AddItem(4396);
              this.CatherineAfterFlowers();
              this.catherine.EndInteract(0);
            })
          }
        }
      }
    });
  }

  private void CatherineAfterFlowers()
  {
    this.catherine.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.GardenFest_Won_Catherine_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.YoureWelcome),
            action = (UnityAction) (() => this.catherine.EndInteract(0))
          }
        }
      }
    });
  }

  private void SetNPCOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType dialogueDataType in this.IsPestGameWon ? this.gameWonOLs : this.gameLostOLs)
    {
      if (dialogueDataType.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(dialogueDataType.keyOpening, dialogueDataType.opening);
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

  public void ToggleNPCVisibility(bool showScattered)
  {
    this.npcsStartingGO.SetActive(!showScattered);
    this.npcsScatteredGO.SetActive(showScattered);
    if (!this.IsPestGameWon)
      return;
    this.tnpcsWonGO.SetActive(true);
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
