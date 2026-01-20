// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene2A
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TheKingsFavorCutscene2A : Cutscene
{
  [SerializeField]
  private List<Poacher> bandits;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;
  [SerializeField]
  private GameObject bridgeBarrier;

  private void OnDisable()
  {
    Cutscene.WithinMultipartCutscene = false;
    Cutscene.InInstancedCustcene = false;
  }

  public override void Initialize()
  {
    this.bossHealthBarGO.SetActive(false);
    if (Player.Instance.QuestList.QuestComplete("TheKingsFavor2Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewCollectedWithergateCrystals", true);
    if (!Player.Instance.Inventory.HasEnough(21006, 10) && Player.Instance.QuestList.HasQuest("TheKingsFavor2Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewCollectedWithergateCrystals", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NewCollectedWithergateCrystals"))
    {
      foreach (Component bandit in this.bandits)
      {
        bandit.gameObject.SetActive(false);
        this.bridgeBarrier.SetActive(false);
      }
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheKingsFavorCutscene2A), false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2B", false);
    }
    foreach (AI bandit in this.bandits)
      bandit.Scene = ScenePortalManager.ActiveSceneName;
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene2A kingsFavorCutscene2A = this;
    Cutscene.WithinMultipartCutscene = true;
    Cutscene.InInstancedCustcene = true;
    if (Player.Instance.QuestList.HasQuest("TheKingsFavor2Quest"))
      Player.Instance.QuestList.GetQuest("TheKingsFavor2Quest").SetProgress("investigate", 1f);
    yield return (object) new WaitForSeconds(0.2f);
    Player.Instance.SetFullPath(kingsFavorCutscene2A._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(0.8f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.TheKingsFavor2A_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheKingsFavor2A_O1A)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheKingsFavor2A_O1B)
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) kingsFavorCutscene2A).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) kingsFavorCutscene2A.WaitForContinue();
    int response = 0;
    bool fight = false;
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.TheKingsFavor2A_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheKingsFavor2A_O2A),
          action = (UnityAction) (() =>
          {
            response = 2;
            Player.Instance.AddMoneyAndRegisterSource(-10000, 60101, 1, MoneySource.Exploration, showNotification: true);
          }),
          enabled = GameSave.Coins >= 10000
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheKingsFavor2A_O2B),
          action = (UnityAction) (() => response = 3)
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) kingsFavorCutscene2A).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) kingsFavorCutscene2A.WaitForContinue();
    switch (response)
    {
      case 2:
        DialogueController instance3 = DialogueController.Instance;
        DialogueNode dialogue3 = new DialogueNode();
        dialogue3.dialogueText = new List<string>()
        {
          ScriptLocalization.TheKingsFavor2A_D3
        };
        UnityAction onComplete3 = new UnityAction(((Cutscene) kingsFavorCutscene2A).Continue);
        instance3.PushDialogue(dialogue3, onComplete3);
        yield return (object) kingsFavorCutscene2A.WaitForContinue();
        break;
      case 3:
        DialogueController instance4 = DialogueController.Instance;
        DialogueNode dialogue4 = new DialogueNode();
        dialogue4.dialogueText = new List<string>()
        {
          ScriptLocalization.TheKingsFavor2A_D4
        };
        UnityAction onComplete4 = new UnityAction(((Cutscene) kingsFavorCutscene2A).Continue);
        instance4.PushDialogue(dialogue4, onComplete4);
        fight = true;
        yield return (object) kingsFavorCutscene2A.WaitForContinue();
        break;
    }
    if (fight)
    {
      foreach (Poacher bandit in kingsFavorCutscene2A.bandits)
      {
        if (!bandit.IsArcher)
          bandit.CanMove = true;
        else
          bandit.SetLayer(2, true);
        kingsFavorCutscene2A.bossHealthBarGO.SetActive(true);
        kingsFavorCutscene2A.bossHealthBar.FadeInHealthBar();
        bandit.SetChaseTarget(Player.Instance.transform);
        bandit.SetAIState(AIState.Chase);
      }
    }
    else
    {
      for (int index = 0; index < 10; ++index)
        Pickup.SpawnInternal(kingsFavorCutscene2A.bandits[0].transform.position.x, kingsFavorCutscene2A.bandits[0].transform.position.y, kingsFavorCutscene2A.bandits[0].transform.position.z, 21006, localOnly: true, onPickupSpawned: (Action<Pickup>) (pickup => pickup.OnReachedPlayer += (UnityAction) (() =>
        {
          if (!Player.Instance.Inventory.HasEnough(21006, 10))
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewCollectedWithergateCrystals", true);
        })));
      foreach (Poacher bandit in kingsFavorCutscene2A.bandits)
      {
        bandit.CanMove = true;
        bandit.SetFullPath(new List<PathDescription>()
        {
          new PathDescription()
          {
            location = (Vector2) bandit.transform.position
          },
          new PathDescription()
          {
            location = new Vector2(186.5833f, 178.0731f)
          },
          new PathDescription()
          {
            location = new Vector2(186.5833f, 218.0731f)
          }
        });
        bandit.transform.Find("Damage").gameObject.SetActive(false);
        foreach (Behaviour component in bandit.GetComponents<Collider2D>())
          component.enabled = false;
      }
    }
    kingsFavorCutscene2A.Complete();
  }
}
