// Decompiled with JetBrains decompiler
// Type: Wish.CombatDungeon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class CombatDungeon : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private bool dungeonEntrance;
  [SerializeField]
  private bool setFloor = true;
  [SerializeField]
  private int floor;
  [SerializeField]
  private Animator gate;
  [SerializeField]
  private EnemyAI[] enemies;

  public static int CurrentFloor { get; set; }

  public static int CompletedFloor { get; set; }

  private void Awake()
  {
    this.CloseGate();
    if (!this.setFloor)
      return;
    CombatDungeon.CurrentFloor = this.floor;
  }

  private void LateUpdate()
  {
    if (this.enemies == null || this.enemies.Length == 0)
      return;
    foreach (Object enemy in this.enemies)
    {
      if (enemy != (Object) null)
        return;
    }
    this.OpenGate();
  }

  public void OpenGate()
  {
    CombatDungeon.CompletedFloor = Mathf.Max(CombatDungeon.CompletedFloor, CombatDungeon.CurrentFloor);
    this.gate.Play("arch_gate_open");
  }

  public void CloseGate() => this.gate.Play("arch_gate_closed");

  private void OnDisable() => Player.Instance?.RemovePauseObject("combatdungeon");

  public void Initialize()
  {
    foreach (AI enemy in this.enemies)
      enemy.Scene = ScenePortalManager.ActiveSceneName;
    if (!this.dungeonEntrance || CombatDungeon.CurrentFloor != 0 || CombatDungeon.CompletedFloor <= 0)
      return;
    Player.Instance.AddPauseObject("combatdungeon");
    DialogueController.Instance.CancelDialogue(false);
    DOVirtual.DelayedCall(1.25f, (TweenCallback) (() =>
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          $"You reached floor {CombatDungeon.CompletedFloor.ToString()}. Here is your reward."
        }
      }, (UnityAction) (() =>
      {
        List<SerializedItemDataAmount> questGuaranteedRewards = new List<SerializedItemDataAmount>()
        {
          new SerializedItemDataAmount()
          {
            amount = 10 * CombatDungeon.CompletedFloor,
            id = 60000
          },
          new SerializedItemDataAmount()
          {
            amount = 10 * CombatDungeon.CompletedFloor,
            id = 60003
          }
        };
        List<SerializedItemDataAmount> questChoiceRewards = new List<SerializedItemDataAmount>()
        {
          new SerializedItemDataAmount()
          {
            amount = 10 * CombatDungeon.CompletedFloor,
            id = 60000
          },
          new SerializedItemDataAmount()
          {
            amount = 10 * CombatDungeon.CompletedFloor,
            id = 60003
          }
        };
        if (CombatDungeon.CompletedFloor >= 30 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor30"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor30", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor25", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor20", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor15", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor10", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor5", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25013,
            amount = 1
          });
        }
        if (CombatDungeon.CompletedFloor >= 25 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor25"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor25", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor20", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor15", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor10", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor5", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25012,
            amount = 1
          });
        }
        if (CombatDungeon.CompletedFloor >= 20 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor20"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor20", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor15", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor10", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor5", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25011,
            amount = 1
          });
        }
        else if (CombatDungeon.CompletedFloor >= 15 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor15"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor15", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor10", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor5", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25010,
            amount = 1
          });
        }
        else if (CombatDungeon.CompletedFloor >= 10 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor10"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor10", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor5", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25009,
            amount = 1
          });
        }
        else if (CombatDungeon.CompletedFloor >= 5 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor5"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor5", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25008,
            amount = 1
          });
        }
        else if (CombatDungeon.CompletedFloor >= 1 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatDungeonFloor1"))
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatDungeonFloor1", true);
          List<SerializedItemDataAmount> serializedItemDataAmountList = questGuaranteedRewards;
          serializedItemDataAmountList.Add(new SerializedItemDataAmount()
          {
            id = 25007,
            amount = 1
          });
        }
        SingletonBehaviour<QuestRewards>.Instance.SetRewards(questChoiceRewards, questGuaranteedRewards, (UnityAction) null);
        SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
        CombatDungeon.CompletedFloor = 0;
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompletedDungeonForTheDay", true);
        if (CombatDungeon.CompletedFloor >= 30)
          Utilities.UnlockMultipleAcheivements(new List<int>()
          {
            19,
            20,
            21
          });
        else if (CombatDungeon.CompletedFloor >= 15)
          Utilities.UnlockMultipleAcheivements(new List<int>()
          {
            19,
            20
          });
        else if (CombatDungeon.CompletedFloor >= 5)
          Utilities.UnlockMultipleAcheivements(new List<int>()
          {
            19
          });
        Player.Instance.RemovePauseObject("combatdungeon");
      }));
    }));
  }

  public int Order => 500;

  private void GetEnemies() => this.enemies = Object.FindObjectsOfType<EnemyAI>();
}
