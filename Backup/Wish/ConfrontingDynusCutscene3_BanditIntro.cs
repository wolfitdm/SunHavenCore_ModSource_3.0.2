// Decompiled with JetBrains decompiler
// Type: Wish.ConfrontingDynusCutscene3_BanditIntro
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

public class ConfrontingDynusCutscene3_BanditIntro : Cutscene
{
  [SerializeField]
  private List<Poacher> bandits;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;

  private void OnDisable()
  {
    Cutscene.WithinMultipartCutscene = false;
    Cutscene.InInstancedCustcene = false;
  }

  private void Start()
  {
    this.bossHealthBarGO.SetActive(false);
    if (Player.Instance.QuestList.QuestComplete("ConfrontingDynus3Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedWithergateCrystals", true);
    if (!Player.Instance.Inventory.HasEnough(21006, 10) && Player.Instance.QuestList.HasQuest("ConfrontingDynus3Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedWithergateCrystals", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedWithergateCrystals"))
    {
      foreach (Component bandit in this.bandits)
        bandit.gameObject.SetActive(false);
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene3", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene4", false);
    }
    foreach (AI bandit in this.bandits)
      bandit.Scene = ScenePortalManager.ActiveSceneName;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ConfrontingDynusCutscene3_BanditIntro cutscene3BanditIntro = this;
    Cutscene.WithinMultipartCutscene = true;
    Cutscene.InInstancedCustcene = true;
    if (Player.Instance.QuestList.HasQuest("ConfrontingDynus3Quest"))
      Player.Instance.QuestList.GetQuest("ConfrontingDynus3Quest").SetProgress("investigate", 1f);
    yield return (object) new WaitForSeconds(0.2f);
    Player.Instance.SetFullPath(cutscene3BanditIntro._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(0.8f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "You've got to be kidding me... You again??[]Look kid, there's nothing you can do to stop me from taking the crystals this time. You got yours last time, now it's my turn.[]And don't start with all of that \"livelihood of the forest\" stuff. Look around you - this forest is all out of livelihood!\t"
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "I need those crystals so I can stop the Moon Dragon.")
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "I'm here on a job for the Demon King.")
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) cutscene3BanditIntro.WaitForContinue();
    int response = 0;
    bool fight = false;
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "Yeah right, and I'm king of the Elves over here. Try another excuse kid, maybe the next one will work!"
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "(Pay 5000 gold) You're sure I can't... persuade you again?"),
          action = (UnityAction) (() =>
          {
            response = 2;
            Player.Instance.AddMoneyAndRegisterSource(-5000, 60101, 1, MoneySource.Exploration, showNotification: true);
            Utilities.UnlockAcheivement(39);
          }),
          enabled = GameSave.Coins >= 5000
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => "(Fight) I don't plan on convincing you to leave. I plan on making you!"),
          action = (UnityAction) (() =>
          {
            Utilities.UnlockAcheivement(40);
            response = 3;
          })
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) cutscene3BanditIntro.WaitForContinue();
    switch (response)
    {
      case 2:
        DialogueController instance3 = DialogueController.Instance;
        DialogueNode dialogue3 = new DialogueNode();
        dialogue3.dialogueText = new List<string>()
        {
          "I... well that's a lot of gold there... but...[]*sigh* All right, you got me. I can't say no to a fat wallet. Take the crystals and leave me alone.[]I'm washed up. Forget the Western Region, I'm headed east. You'll never hear from me again, I can promise you that."
        };
        UnityAction onComplete3 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
        instance3.PushDialogue(dialogue3, onComplete3);
        yield return (object) cutscene3BanditIntro.WaitForContinue();
        break;
      case 3:
        DialogueController instance4 = DialogueController.Instance;
        DialogueNode dialogue4 = new DialogueNode();
        dialogue4.dialogueText = new List<string>()
        {
          "You asked for it - this time, I came prepared to defend myself. I was expecting monsters, but I'll take you on instead, kid!"
        };
        UnityAction onComplete4 = new UnityAction(((Cutscene) cutscene3BanditIntro).Continue);
        instance4.PushDialogue(dialogue4, onComplete4);
        fight = true;
        yield return (object) cutscene3BanditIntro.WaitForContinue();
        break;
    }
    if (fight)
    {
      foreach (Poacher bandit in cutscene3BanditIntro.bandits)
      {
        if (!bandit.IsArcher)
          bandit.CanMove = true;
        else
          bandit.SetLayer(2, true);
        cutscene3BanditIntro.bossHealthBarGO.SetActive(true);
        cutscene3BanditIntro.bossHealthBar.FadeInHealthBar();
        bandit.SetChaseTarget(Player.Instance.transform);
        bandit.SetAIState(AIState.Chase);
      }
    }
    else
    {
      for (int index = 0; index < 10; ++index)
        Pickup.SpawnInternal(cutscene3BanditIntro.bandits[0].transform.position.x, cutscene3BanditIntro.bandits[0].transform.position.y, cutscene3BanditIntro.bandits[0].transform.position.z, 21006, localOnly: true, onPickupSpawned: (Action<Pickup>) (pickup => pickup.OnReachedPlayer += (UnityAction) (() =>
        {
          if (!Player.Instance.Inventory.HasEnough(21006, 10))
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedWithergateCrystals", true);
        })));
      foreach (Poacher bandit in cutscene3BanditIntro.bandits)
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
    cutscene3BanditIntro.Complete();
  }
}
