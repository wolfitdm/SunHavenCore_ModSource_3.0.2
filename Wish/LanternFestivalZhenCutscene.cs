// Decompiled with JetBrains decompiler
// Type: Wish.LanternFestivalZhenCutscene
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

public class LanternFestivalZhenCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private NPCAI _zhenAI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    LanternFestivalZhenCutscene festivalZhenCutscene = this;
    Player.Instance.SetFullPath(festivalZhenCutscene._playerPath, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) festivalZhenCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Zhen);
    yield return (object) festivalZhenCutscene.DialogueSingle(ScriptLocalization.LanternFest_Zhen_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LanternFest_Zhen_O1A, (UnityAction) (() => { })),
      (ScriptLocalization.LanternFest_Zhen_O1B, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Zhen);
    yield return (object) festivalZhenCutscene.DialogueSingle(ScriptLocalization.LanternFest_Zhen_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LanternFest_Zhen_O2A, (UnityAction) (() => { }))
    }, false);
    bool openShop = false;
    yield return (object) festivalZhenCutscene.DialogueSingle(ScriptLocalization.LanternFest_Zhen_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LanternFest_Zhen_O3A, (UnityAction) (() => openShop = true)),
      (ScriptLocalization.LanternFest_Zhen_O3B, (UnityAction) (() => { }))
    }, false);
    if (openShop)
      festivalZhenCutscene._zhenAI.OpenShopUI();
    else
      yield return (object) festivalZhenCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFest_Zhen_D4, false);
    festivalZhenCutscene.Complete();
  }
}
