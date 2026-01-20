// Decompiled with JetBrains decompiler
// Type: Wish.PetFestController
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

public class PetFestController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static PetFestController Instance;
  public Cutscene PetFestPickEggCutscene;
  public Cutscene PetFestRaceStartCutscene;
  [SerializeField]
  private Cutscene PetFestRaceFinishedCutscene;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI[] npcsScattered;
  [Header("Dialogue")]
  [SerializeField]
  private DialogueDataType[] preRaceOLs;
  [SerializeField]
  private DialogueDataType[] postRaceOLs;
  [Header("NPCs GameObjects")]
  public GameObject NPCsScatteredGO;
  public GameObject NPCsGroupedEggGO;
  public GameObject NPCsGroupedStandsGO;
  [Header("Race Results")]
  public bool IsPlayerGameWon;
  public bool AnneCompletedRace;
  public bool AnneIsWinner;
  public DialogueDataType AnneWonOL;
  public bool JunCompletedRace;
  public bool JunIsWinner;
  public DialogueDataType JunWonOL;
  public bool LuciaCompletedRace;
  public bool LuciaIsWinner;
  public DialogueDataType LuciaWonOL;
  private bool isRaceComplete;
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
    PetFestController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCs));
    foreach (NPCAI npc in this.npcsScattered)
      this.SetNPCPreRaceOLs(npc);
    this.BernardStartGame();
  }

  public void Update()
  {
    if (!((UnityEngine.Object) PetFestPlayerPet.Instance != (UnityEngine.Object) null) || !PetFestPlayerPet.Instance.PlayerPetReachedFinishLine || !this.AnneCompletedRace || !this.LuciaCompletedRace || !this.JunCompletedRace || this.isRaceComplete)
      return;
    this.FinishPetRace();
  }

  public void FinishPetRace()
  {
    Cutscene.Active = false;
    PetFestPetRace.Instance.DetermineRaceWinner();
    foreach (NPCAI npc in this.npcsScattered)
      this.SetNPCPostRaceOLs(npc);
    this.SetBernardLeaveEventOL();
    this.PetFestRaceFinishedCutscene.Begin();
    this.isRaceComplete = true;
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

  private void BernardStartGame()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.PetFest_Event_Starting_D12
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
              this.bernard.EndInteract(0);
              this.PetFestPickEggCutscene.Begin();
            })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GardenFest_Event_Starting_O8B),
            action = (UnityAction) (() => this.ResponseDialogue(this.bernard, ScriptLocalization.PetFest_Event_Starting_O12))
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
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("PetFestival3Quest")), (UnityAction) (() =>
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

  private void SetNPCPreRaceOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType preRaceOl in this.preRaceOLs)
    {
      if (preRaceOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = LocalizeText.TranslateText(preRaceOl.keyOpening, preRaceOl.opening);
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

  private void SetNPCPostRaceOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    foreach (DialogueDataType postRaceOl in this.postRaceOLs)
    {
      if (postRaceOl.nameDialogue.Contains(npc.OriginalName))
      {
        str = !(npc.OriginalName == "Anne") || !this.AnneIsWinner ? (!(npc.OriginalName == "Jun") || !this.JunIsWinner ? (!(npc.OriginalName == "Lucia") || !this.LuciaIsWinner ? LocalizeText.TranslateText(postRaceOl.keyOpening, postRaceOl.opening) : LocalizeText.TranslateText(this.LuciaWonOL.keyOpening, this.LuciaWonOL.opening)) : LocalizeText.TranslateText(this.JunWonOL.keyOpening, this.JunWonOL.opening)) : LocalizeText.TranslateText(this.AnneWonOL.keyOpening, this.AnneWonOL.opening);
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
