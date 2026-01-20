// Decompiled with JetBrains decompiler
// Type: Wish.TheSunDragonsProtectionCutscene3_BanditIntro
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

public class TheSunDragonsProtectionCutscene3_BanditIntro : Cutscene
{
  [SerializeField]
  private List<NPCAI> bandits;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;

  private void OnDisable()
  {
    Cutscene.WithinMultipartCutscene = false;
    Cutscene.InInstancedCustcene = false;
  }

  public override void Initialize()
  {
    base.Initialize();
    this.bossHealthBarGO.SetActive(false);
    foreach (NPCAI bandit in this.bandits)
    {
      bandit.Scene = ScenePortalManager.ActiveSceneName;
      bandit.damageSourceCount = 0;
    }
    if (Player.Instance.QuestList.QuestComplete("TheSunDragonsProtection6Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedGloriteCrystal", true);
    if (!Player.Instance.Inventory.HasEnough(21006, 1) && Player.Instance.QuestList.HasQuest("TheSunDragonsProtection6Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedGloriteCrystal", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedGloriteCrystal"))
    {
      foreach (Component bandit in this.bandits)
        bandit.gameObject.SetActive(false);
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene3", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene4", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene5", false);
    }
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheSunDragonsProtectionCutscene3_BanditIntro cutscene3BanditIntro = this;
    yield return (object) new WaitForSeconds(1.2f);
    Cutscene.WithinMultipartCutscene = true;
    Cutscene.InInstancedCustcene = true;
    if (Player.Instance.QuestList.HasQuest("TheSunDragonsProtection6Quest"))
      Player.Instance.QuestList.GetQuest("TheSunDragonsProtection6Quest").SetProgress("investigate", 1f);
    yield return (object) new WaitForSeconds(0.2f);
    Player.Instance.SetFullPath(cutscene3BanditIntro._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    cutscene3BanditIntro.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    cutscene3BanditIntro.cinCamera.gameObject.SetActive(true);
    cutscene3BanditIntro.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(1.4f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection3_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_O1A)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_O1B)
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_O1C)
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) cutscene3BanditIntro.WaitForContinue();
    int response = 0;
    bool reason = false;
    bool fight = false;
    while (true)
    {
      if (reason)
      {
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
        DialogueController instance2 = DialogueController.Instance;
        DialogueNode dialogue2 = new DialogueNode();
        dialogue2.dialogueText = new List<string>()
        {
          ScriptLocalization.TheSunDragonsProtection3_D2
        };
        dialogue2.responses = new Dictionary<int, Response>()
        {
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_2A),
              action = (UnityAction) (() =>
              {
                response = 2;
                Player.Instance.AddMoneyAndRegisterSource(-500, 60101, 1, MoneySource.Exploration, showNotification: true);
                Utilities.UnlockAcheivement(39);
              }),
              enabled = GameSave.Coins >= 500
            }
          },
          {
            3,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_2B),
              action = (UnityAction) (() =>
              {
                response = 3;
                Utilities.UnlockAcheivement(40);
              })
            }
          }
        };
        UnityAction onComplete2 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
        instance2.PushDialogue(dialogue2, onComplete2, false);
      }
      else
      {
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Frankie);
        DialogueController instance3 = DialogueController.Instance;
        DialogueNode dialogue3 = new DialogueNode();
        dialogue3.dialogueText = new List<string>()
        {
          ScriptLocalization.TheSunDragonsProtection3_D3
        };
        dialogue3.responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_O3A),
              action = (UnityAction) (() => response = 1)
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_O3B),
              action = (UnityAction) (() =>
              {
                response = 2;
                Utilities.UnlockAcheivement(39);
                Player.Instance.AddMoneyAndRegisterSource(-1000, 60101, 1, MoneySource.Exploration, showNotification: true);
              }),
              enabled = GameSave.Coins >= 1000
            }
          },
          {
            3,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection3_2B),
              action = (UnityAction) (() =>
              {
                response = 3;
                Utilities.UnlockAcheivement(40);
              })
            }
          }
        };
        UnityAction onComplete3 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
        instance3.PushDialogue(dialogue3, onComplete3, false);
      }
      yield return (object) cutscene3BanditIntro.WaitForContinue();
      switch (response)
      {
        case 1:
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Stephen);
          DialogueController instance4 = DialogueController.Instance;
          DialogueNode dialogue4 = new DialogueNode();
          dialogue4.dialogueText = new List<string>()
          {
            ScriptLocalization.TheSunDragonsProtection3_D4
          };
          UnityAction onComplete4 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
          instance4.PushDialogue(dialogue4, onComplete4);
          reason = true;
          yield return (object) new WaitForSeconds(1.5f);
          cutscene3BanditIntro.bandits[2].CanMove = true;
          NPCAI bandit = cutscene3BanditIntro.bandits[2];
          List<PathDescription> path = new List<PathDescription>();
          path.Add(new PathDescription()
          {
            location = (Vector2) cutscene3BanditIntro.bandits[2].transform.position
          });
          path.Add(new PathDescription()
          {
            location = new Vector2(157.5f, 108f)
          });
          path.Add(new PathDescription()
          {
            location = new Vector2(170.25f, 108f)
          });
          UnityAction onComplete5 = (UnityAction) (() => this.bandits[2].Active = false);
          bandit.SetFullPath(path, onComplete5, 0.0f, true);
          cutscene3BanditIntro.bandits[2].transform.Find("Damage").gameObject.SetActive(false);
          yield return (object) new WaitForSeconds(1.5f);
          yield return (object) cutscene3BanditIntro.WaitForContinue();
          continue;
        case 2:
          goto label_8;
        case 3:
          goto label_9;
        default:
          goto label_10;
      }
    }
label_8:
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection3_D5
    };
    UnityAction onComplete6 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
    instance5.PushDialogue(dialogue5, onComplete6);
    yield return (object) cutscene3BanditIntro.WaitForContinue();
    goto label_10;
label_9:
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance6 = DialogueController.Instance;
    DialogueNode dialogue6 = new DialogueNode();
    dialogue6.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection3_D6
    };
    UnityAction onComplete7 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
    instance6.PushDialogue(dialogue6, onComplete7);
    fight = true;
    yield return (object) cutscene3BanditIntro.WaitForContinue();
label_10:
    cutscene3BanditIntro.cinCamera.gameObject.SetActive(false);
    if (fight)
    {
      foreach (NPCAI bandit in cutscene3BanditIntro.bandits)
      {
        bandit.CanMove = true;
        bandit.SetChaseTarget(Player.Instance.transform);
        bandit.SetAIState(AIState.Chase);
        foreach (Component damageSource in bandit.damageSources)
          damageSource.gameObject.SetActive(true);
        cutscene3BanditIntro.bossHealthBarGO.SetActive(true);
        cutscene3BanditIntro.bossHealthBar.FadeInHealthBar();
      }
      if (reason)
        cutscene3BanditIntro.bandits[2].ReceiveDamage(new DamageInfo()
        {
          damage = 1000f,
          damageType = DamageType.Player,
          trueDamage = true
        });
    }
    else
    {
      Pickup.SpawnInternal(cutscene3BanditIntro.bandits[0].transform.position.x, cutscene3BanditIntro.bandits[0].transform.position.y, cutscene3BanditIntro.bandits[0].transform.position.z, 21006, localOnly: true, onPickupSpawned: (Action<Pickup>) (pickup => pickup.OnReachedPlayer += (UnityAction) (() =>
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedGloriteCrystal", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene4", true);
      })));
      foreach (NPCAI bandit in cutscene3BanditIntro.bandits)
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
            location = new Vector2(157.5f, 108f)
          },
          new PathDescription()
          {
            location = new Vector2(174.5f, 108f)
          }
        });
        bandit.transform.Find("Damage").gameObject.SetActive(false);
        foreach (Behaviour component in bandit.GetComponents<Collider2D>())
          component.enabled = false;
      }
    }
    cutscene3BanditIntro.Complete();
  }
}
