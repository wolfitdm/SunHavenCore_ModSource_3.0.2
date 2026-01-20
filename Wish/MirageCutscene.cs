// Decompiled with JetBrains decompiler
// Type: Wish.MirageCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MirageCutscene : Cutscene
{
  [SerializeField]
  private Animator mirageAnim;
  [SerializeField]
  private Animator monsterAnim;

  public override void Complete()
  {
    this.ExitCutscene();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MirageCutscene mirageCutscene = this;
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Mirage);
    yield return (object) mirageCutscene.DialogueSingle(ScriptLocalization.Mirage_D1, new List<(string, UnityAction)>()
    {
      (" <sprite=\"max_health_icon\" index=0> " + ScriptLocalization.Mirage_Option1A, (UnityAction) (() => response = 1)),
      (" <sprite=\"max_mana_icon\" index=0> " + ScriptLocalization.Mirage_Option1B, (UnityAction) (() => response = 2)),
      (ScriptLocalization.Mirage_Option1C, (UnityAction) (() => response = 3))
    }, false);
    switch (response)
    {
      case 1:
        yield return (object) mirageCutscene.DialogueSingle(ScriptLocalization.Mirage_D2, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Mirage_O3A, (UnityAction) (() => response = 1)),
          (ScriptLocalization.Wait, (UnityAction) (() => response = 3))
        }, false);
        break;
      case 2:
        yield return (object) mirageCutscene.DialogueSingle(ScriptLocalization.Mirage_D3, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Mirage_O3A, (UnityAction) (() => response = 2)),
          (ScriptLocalization.Wait, (UnityAction) (() => response = 3))
        }, false);
        break;
      case 3:
        mirageCutscene.mirageAnim.Play("Mirage_Sass");
        response = 0;
        yield return (object) mirageCutscene.DialogueSingleNoResponse(ScriptLocalization.Mirage_D4, true);
        break;
    }
    switch (response)
    {
      case 1:
        if ((double) Player.Instance.Health > 60.0 && (double) Player.Instance.MaxHealth > 60.0)
        {
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, 10f);
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Health, -20f);
          mirageCutscene.monsterAnim.Play("Mirage_Monster_Spell");
          mirageCutscene.mirageAnim.Play("Mirage_Spell_Success");
          yield return (object) mirageCutscene.DialogueSingleNoResponse(ScriptLocalization.Mirage_D5, true);
          break;
        }
        mirageCutscene.mirageAnim.Play("Mirage_Spell_Fail");
        yield return (object) mirageCutscene.DialogueSingleNoResponse(ScriptLocalization.Mirage_D6, true);
        break;
      case 2:
        if ((double) Player.Instance.Mana > 60.0 && (double) Player.Instance.MaxMana > 60.0)
        {
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Health, 10f);
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, -25f);
          mirageCutscene.monsterAnim.Play("Mirage_Monster_Spell");
          mirageCutscene.mirageAnim.Play("Mirage_Spell_Success");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MirageDeal", true);
          yield return (object) mirageCutscene.DialogueSingleNoResponse(ScriptLocalization.Mirage_D5, true);
          break;
        }
        mirageCutscene.mirageAnim.Play("Mirage_Spell_Fail");
        yield return (object) mirageCutscene.DialogueSingleNoResponse(ScriptLocalization.Mirage_D7, true);
        break;
      case 3:
        mirageCutscene.mirageAnim.Play("Mirage_Sass");
        yield return (object) mirageCutscene.DialogueSingleNoResponse(ScriptLocalization.Mirage_D4, true);
        break;
    }
    mirageCutscene.Complete();
  }
}
