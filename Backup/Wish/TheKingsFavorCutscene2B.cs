// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene2B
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

public class TheKingsFavorCutscene2B : Cutscene
{
  [SerializeField]
  private List<NPCAI> bandits;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;
  [SerializeField]
  private GameObject bridgeBarrier;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Cutscene.WithinMultipartCutscene = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene2B kingsFavorCutscene2B = this;
    UIHandler.Instance.HideAllUI();
    kingsFavorCutscene2B.bossHealthBar.FadeOutHealthBar();
    kingsFavorCutscene2B.bridgeBarrier.SetActive(false);
    foreach (NPCAI bandit in kingsFavorCutscene2B.bandits)
    {
      bandit.SetLayer(0, true);
      bandit.CanMove = true;
    }
    yield return (object) new WaitForSeconds(1.5f);
    kingsFavorCutscene2B.bossHealthBarGO.SetActive(false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.TheKingsFavor2B_D1
    };
    UnityAction onComplete = new UnityAction(((Cutscene) kingsFavorCutscene2B).Continue);
    instance.PushDialogue(dialogue, onComplete, false);
    yield return (object) kingsFavorCutscene2B.WaitForContinue();
    for (int index = 0; index < 10; ++index)
      Pickup.SpawnInternal(kingsFavorCutscene2B.bandits[0].transform.position.x, kingsFavorCutscene2B.bandits[0].transform.position.y, kingsFavorCutscene2B.bandits[0].transform.position.z, 21006, localOnly: true, onPickupSpawned: (Action<Pickup>) (pickup => pickup.OnReachedPlayer += (UnityAction) (() =>
      {
        if (!Player.Instance.Inventory.HasEnough(21006, 10))
          return;
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewCollectedWithergateCrystals", true);
      })));
    foreach (NPCAI bandit in kingsFavorCutscene2B.bandits)
    {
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
    yield return (object) new WaitForSeconds(1.5f);
    kingsFavorCutscene2B.Complete();
  }
}
