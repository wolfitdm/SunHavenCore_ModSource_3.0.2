// Decompiled with JetBrains decompiler
// Type: Wish.DealingWithADragon5Cutscene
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

public class DealingWithADragon5Cutscene : Cutscene
{
  private NPCAI solon;
  [SerializeField]
  private List<PathDescription> _playerPathToSolon;
  [SerializeField]
  private List<PathDescription> _solonPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("DealingWithADragon5Quest");
    Player.Instance.QuestList.StartQuest("DealingWithADragon6Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DealingWithADragon5Cutscene adragon5Cutscene = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon5Cutscene.\u003CSceneRoutine\u003Eb__4_0));
    yield return (object) adragon5Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(adragon5Cutscene._playerPathToSolon, 5f, new UnityAction(adragon5Cutscene.\u003CSceneRoutine\u003Eb__4_1));
    yield return (object) adragon5Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(adragon5Cutscene.solon.Bust, adragon5Cutscene.solon.NPCName);
    yield return (object) adragon5Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon5_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon5_O1, (UnityAction) null)
    }, false);
    yield return (object) adragon5Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon5_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon5_O2A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon5_O2B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon5Cutscene.\u003CSceneRoutine\u003Eb__4_2));
    yield return (object) adragon5Cutscene.WaitForContinue();
    adragon5Cutscene.Complete();
  }
}
