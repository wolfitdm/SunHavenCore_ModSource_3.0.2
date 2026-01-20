// Decompiled with JetBrains decompiler
// Type: Wish.DealingWithADragon6Cutscene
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

public class DealingWithADragon6Cutscene : Cutscene
{
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private List<PathDescription> _playerPathToEmmett;
  [SerializeField]
  private List<PathDescription> _emmettPathToCrate;
  [SerializeField]
  private List<PathDescription> _emmettPathToPlayer;
  [SerializeField]
  private List<PathDescription> _emmettPathToCounter;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("DealingWithADragon6Quest");
    Player.Instance.QuestList.StartQuest("DealingWithADragon7Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DealingWithADragon6Cutscene adragon6Cutscene = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon6Cutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) adragon6Cutscene).Continue));
    yield return (object) adragon6Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(adragon6Cutscene._playerPathToEmmett, 5f, new UnityAction(adragon6Cutscene.\u003CSceneRoutine\u003Eb__6_1));
    yield return (object) adragon6Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(adragon6Cutscene.emmett.Bust, adragon6Cutscene.emmett.NPCName);
    yield return (object) adragon6Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon6_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Yup, (UnityAction) null)
    }, false);
    yield return (object) adragon6Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon6_D2, true);
    // ISSUE: reference to a compiler-generated method
    adragon6Cutscene.emmett.SetFullPath(adragon6Cutscene._emmettPathToCrate, new UnityAction(adragon6Cutscene.\u003CSceneRoutine\u003Eb__6_2), 0.0f, true);
    yield return (object) adragon6Cutscene.WaitForContinue();
    adragon6Cutscene.emmett.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) adragon6Cutscene.DialogueSingleNoResponse("...[]...[]...", true);
    // ISSUE: reference to a compiler-generated method
    adragon6Cutscene.emmett.SetFullPath(adragon6Cutscene._emmettPathToPlayer, new UnityAction(adragon6Cutscene.\u003CSceneRoutine\u003Eb__6_3), 0.0f, true);
    yield return (object) adragon6Cutscene.WaitForContinue();
    adragon6Cutscene.emmett.FacingDirection = Direction.South;
    yield return (object) adragon6Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon6_D3, false);
    Player.Instance.Inventory.AddItem(21049);
    yield return (object) adragon6Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon6_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon6_O4, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon6Cutscene.\u003CSceneRoutine\u003Eb__6_4), new UnityAction(((Cutscene) adragon6Cutscene).Continue));
    yield return (object) adragon6Cutscene.WaitForContinue();
    adragon6Cutscene.Complete();
  }
}
