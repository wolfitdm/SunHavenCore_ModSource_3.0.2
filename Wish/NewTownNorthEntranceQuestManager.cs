// Decompiled with JetBrains decompiler
// Type: Wish.NewTownNorthEntranceQuestManager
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

public class NewTownNorthEntranceQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject stopPlayer;
  [SerializeField]
  private List<PathDescription> resetPlayerSpot;
  private NPCAI roza;
  public NPCAI guard1;
  public NPCAI guard2;
  public GameObject fog;

  public void Initialize()
  {
    this.SpawnRozaForSunDragonsProtection4();
    this.SpawnRozaForSunDragonsProtection6();
    this.SpawnRozaForSunDragonsProtection8();
    this.SpawnRozaForNewJourneyToWithergate4();
    this.SpawnNorthGuards();
  }

  public int Order => 80 /*0x50*/;

  private void OnDisable()
  {
    if (!(bool) (Object) this.roza)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
  }

  public void SpawnRozaForSunDragonsProtection4()
  {
    if (!Player.Instance.QuestList.HasQuest("TheSunDragonsProtection4Quest") && !Player.Instance.QuestList.HasQuest("TheSunDragonsProtection5Quest"))
      return;
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(101f, 116.5548f, 0.0f));
    this.roza.QuestReadyToTurnIn("TheSunDragonsProtection4Quest");
    this.roza.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_TheSunDragonsProtection_D4
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.Quest_TheSunDragonsProtection_D8),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection4Quest");
              Player.Instance.QuestList.StartQuest("TheSunDragonsProtection5Quest");
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 87.85802f, 0.0f), "DragonsMeet", (UnityAction) (() =>
              {
                DialogueController.Instance.SetDefaultBox();
                DialogueController.Instance.PushDialogue(new DialogueNode()
                {
                  dialogueText = new List<string>()
                  {
                    ScriptLocalization.Quest_TheSunDragonsProtection_D3
                  }
                });
              }), onLoad: (UnityAction) (() =>
              {
                this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(116f, 87.85802f, 0.0f));
                this.roza.Scene = "DragonsMeet";
                Player.Instance.facingDirection = Direction.East;
                this.roza.FacingDirection = Direction.West;
                this.roza.watchingPlayer = true;
                (Object.FindObjectOfType(typeof (DragonsMeetQuestManager)) as DragonsMeetQuestManager).roza = this.roza;
              }));
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_DragonsMeet_TurnIn_O2),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
  }

  public void SpawnRozaForSunDragonsProtection6()
  {
    if (!Player.Instance.QuestList.HasQuestAndCompletedQuest("TheSunDragonsProtection6Quest") && !Player.Instance.QuestList.HasQuest("TheSunDragonsProtection7Quest"))
      return;
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(101f, 116.5548f, 0.0f));
    this.roza.QuestReadyToTurnIn("TheSunDragonsProtection6Quest");
    this.roza.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_TheSunDragonsProtection_D6
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.Quest_TheSunDragonsProtection_D9),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection6Quest");
              Player.Instance.QuestList.StartQuest("TheSunDragonsProtection7Quest");
              SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 87.85802f, 0.0f), "DragonsMeet", (UnityAction) (() =>
              {
                DialogueController.Instance.SetDefaultBox();
                DialogueController.Instance.PushDialogue(new DialogueNode()
                {
                  dialogueText = new List<string>()
                  {
                    ScriptLocalization.Quest_TheSunDragonsProtection_D5
                  }
                });
              }), onLoad: (UnityAction) (() =>
              {
                this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(116f, 87.85802f, 0.0f));
                this.roza.Scene = "DragonsMeet";
                Player.Instance.facingDirection = Direction.East;
                this.roza.FacingDirection = Direction.West;
                this.roza.watchingPlayer = true;
                (Object.FindObjectOfType(typeof (DragonsMeetQuestManager)) as DragonsMeetQuestManager).roza = this.roza;
              }));
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_DragonsMeet_TurnIn_O2),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
  }

  public void SpawnRozaForSunDragonsProtection8()
  {
    if (!Player.Instance.QuestList.HasQuestAndCompletedQuest("TheSunDragonsProtection8Quest") && !Player.Instance.QuestList.HasQuest("TheSunDragonsProtection9Quest"))
      return;
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(101f, 116.5548f, 0.0f));
    this.roza.QuestReadyToTurnIn("TheSunDragonsProtection8Quest");
    this.roza.FacingDirection = Direction.South;
    this.roza.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Quest_TheSunDragonsProtection_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "<sprite=\"quest_assets\" index=0> " + ScriptLocalization.Quest_TheSunDragonsProtection_D7),
            action = (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 87.85802f, 0.0f), "DragonsMeet", (UnityAction) (() =>
            {
              DialogueController.Instance.SetDefaultBox();
              DialogueController.Instance.PushDialogue(new DialogueNode()
              {
                dialogueText = new List<string>()
                {
                  ScriptLocalization.Quest_TheSunDragonsProtection_D1
                }
              });
            }), onLoad: (UnityAction) (() =>
            {
              this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(116f, 87.85802f, 0.0f));
              this.roza.Scene = "DragonsMeet";
              Player.Instance.facingDirection = Direction.East;
              this.roza.FacingDirection = Direction.West;
              this.roza.watchingPlayer = true;
              Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection8Quest");
              Player.Instance.QuestList.StartQuest("TheSunDragonsProtection9Quest");
              (Object.FindObjectOfType(typeof (DragonsMeetQuestManager)) as DragonsMeetQuestManager).roza = this.roza;
            })))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_DragonsMeet_TurnIn_O2),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
  }

  public void SpawnRozaForNewJourneyToWithergate4()
  {
    if (!Player.Instance.QuestList.HasQuestAndCompletedQuest("NewJourneyToWithergate3Quest") && !Player.Instance.QuestList.HasQuest("NewJourneyToWithergate4Quest"))
      return;
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(101f, 116.5548f, 0.0f));
    this.roza.QuestReadyToTurnIn("TheSunDragonsProtection8Quest");
    this.roza.FacingDirection = Direction.South;
    this.roza.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NewJourneyToWithergate4_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate4_O1),
            action = (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 87.85802f, 0.0f), "DragonsMeet", (UnityAction) (() =>
            {
              DialogueController.Instance.SetDefaultBox();
              DialogueController.Instance.PushDialogue(new DialogueNode()
              {
                dialogueText = new List<string>()
                {
                  ScriptLocalization.NewJourneyToWithergate4_D2
                }
              });
            }), onLoad: (UnityAction) (() =>
            {
              this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(116f, 87.85802f, 0.0f));
              this.roza.Scene = "DragonsMeet";
              Player.Instance.facingDirection = Direction.East;
              this.roza.FacingDirection = Direction.West;
              this.roza.watchingPlayer = true;
              Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate4Quest");
              Player.Instance.QuestList.StartQuest("NewJourneyToWithergate5Quest");
              (Object.FindObjectOfType(typeof (DragonsMeetQuestManager)) as DragonsMeetQuestManager).roza = this.roza;
            })))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_DragonsMeet_TurnIn_O2),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
  }

  public void SpawnNorthGuards()
  {
    this.stopPlayer.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NorthPassOpened"));
  }

  public void StopPlayer()
  {
    Player.Instance.AddPauseObject("town");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => Player.Instance.SetFullPath(this.resetPlayerSpot, 4f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.GuardRoadBlock01
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("town")), ignoreDialogueOnGoing: true);
    }))));
  }
}
