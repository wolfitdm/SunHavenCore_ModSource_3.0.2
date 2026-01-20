// Decompiled with JetBrains decompiler
// Type: Wish.ConfrontingDynusCutscene4_BanditExit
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

public class ConfrontingDynusCutscene4_BanditExit : Cutscene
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
    ConfrontingDynusCutscene4_BanditExit cutscene4BanditExit = this;
    UIHandler.Instance.HideAllUI();
    cutscene4BanditExit.bossHealthBar.FadeOutHealthBar();
    foreach (NPCAI bandit in cutscene4BanditExit.bandits)
    {
      bandit.SetLayer(0, true);
      bandit.CanMove = true;
    }
    yield return (object) new WaitForSeconds(1.5f);
    cutscene4BanditExit.bossHealthBarGO.SetActive(false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Arturo);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "Sheesh, have you been working out or what? All right, all right, you got me. Take the crystals.[]I'm washed up. Forget the Western Region, I'm headed east. You'll never hear from me again, I can promise you that."
    };
    UnityAction onComplete = new UnityAction(((Cutscene) cutscene4BanditExit).Continue);
    instance.PushDialogue(dialogue, onComplete, false);
    yield return (object) cutscene4BanditExit.WaitForContinue();
    for (int index = 0; index < 10; ++index)
      Pickup.SpawnInternal(cutscene4BanditExit.bandits[0].transform.position.x, cutscene4BanditExit.bandits[0].transform.position.y, cutscene4BanditExit.bandits[0].transform.position.z, 21006, localOnly: true, onPickupSpawned: (Action<Pickup>) (pickup => pickup.OnReachedPlayer += (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedGloriteCrystal", true))));
    foreach (NPCAI bandit in cutscene4BanditExit.bandits)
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
    cutscene4BanditExit.Complete();
  }
}
