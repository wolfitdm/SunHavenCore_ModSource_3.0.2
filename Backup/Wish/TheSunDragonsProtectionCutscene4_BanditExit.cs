// Decompiled with JetBrains decompiler
// Type: Wish.TheSunDragonsProtectionCutscene4_BanditExit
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

public class TheSunDragonsProtectionCutscene4_BanditExit : Cutscene
{
  [SerializeField]
  private List<NPCAI> bandits;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Cutscene.WithinMultipartCutscene = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TheSunDragonsProtectionCutscene4_BanditExit cutscene4BanditExit = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.5f);
    foreach (NPCAI bandit in cutscene4BanditExit.bandits)
    {
      bandit.SetLayer(0, true);
      bandit.CanMove = true;
    }
    cutscene4BanditExit.bossHealthBar.FadeOutHealthBar();
    yield return (object) new WaitForSeconds(1f);
    cutscene4BanditExit.bossHealthBarGO.SetActive(false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection4_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.GetOutOfHere)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection4_O1B)
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) cutscene4BanditExit).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) cutscene4BanditExit.WaitForContinue();
    Pickup.SpawnInternal(cutscene4BanditExit.bandits[0].transform.position.x, cutscene4BanditExit.bandits[0].transform.position.y, cutscene4BanditExit.bandits[0].transform.position.z, 21006, localOnly: true, onPickupSpawned: (Action<Pickup>) (pickup => pickup.OnReachedPlayer += (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedGloriteCrystal", true))));
    foreach (NPCAI bandit in cutscene4BanditExit.bandits)
    {
      bandit.damageSourceCount = 0;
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
      foreach (Behaviour component in bandit.GetComponents<Collider2D>())
        component.enabled = false;
      foreach (Component damageSource in bandit.damageSources)
        damageSource.gameObject.SetActive(false);
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection4_D2
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) cutscene4BanditExit).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) cutscene4BanditExit.WaitForContinue();
    cutscene4BanditExit.Complete();
  }
}
