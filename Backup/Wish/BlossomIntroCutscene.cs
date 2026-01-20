// Decompiled with JetBrains decompiler
// Type: Wish.BlossomIntroCutscene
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

public class BlossomIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private NPCAI _blossom_winter_AI;
  [SerializeField]
  private NPCAI _blossom_spring_AI;
  [SerializeField]
  private NPCAI _blossom_summer_AI;
  [SerializeField]
  private NPCAI _blossom_fall_AI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BlossomIntroCutscene blossomIntroCutscene = this;
    Player.Instance.SetFullPath(blossomIntroCutscene._playerPath, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) blossomIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Blossom);
    yield return (object) blossomIntroCutscene.DialogueSingle(ScriptLocalization.BlossomIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BlossomIntro_O1, (UnityAction) (() => { }))
    }, false);
    yield return (object) blossomIntroCutscene.DialogueSingle(ScriptLocalization.BlossomIntro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BlossomIntro_O2, (UnityAction) (() => { }))
    }, false);
    yield return (object) blossomIntroCutscene.DialogueSingle(ScriptLocalization.BlossomIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BlossomIntro_O3, (UnityAction) (() => { }))
    }, false);
    yield return (object) blossomIntroCutscene.DialogueSingle(ScriptLocalization.BlossomIntro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NPC_Blossom_Cycle00_O2, (UnityAction) (() => { }))
    }, false);
    bool openShop = false;
    yield return (object) blossomIntroCutscene.DialogueSingle(ScriptLocalization.BlossomIntro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BlossomIntro_O5A, (UnityAction) (() => { })),
      (ScriptLocalization.BlossomIntro_O5B, (UnityAction) (() => openShop = true))
    }, true);
    if (openShop)
    {
      if (blossomIntroCutscene._blossom_winter_AI.isActiveAndEnabled)
        blossomIntroCutscene._blossom_winter_AI.OpenShopUI();
      if (blossomIntroCutscene._blossom_spring_AI.isActiveAndEnabled)
        blossomIntroCutscene._blossom_winter_AI.OpenShopUI();
      if (blossomIntroCutscene._blossom_summer_AI.isActiveAndEnabled)
        blossomIntroCutscene._blossom_winter_AI.OpenShopUI();
      if (blossomIntroCutscene._blossom_fall_AI.isActiveAndEnabled)
        blossomIntroCutscene._blossom_winter_AI.OpenShopUI();
    }
    blossomIntroCutscene.Complete();
  }
}
