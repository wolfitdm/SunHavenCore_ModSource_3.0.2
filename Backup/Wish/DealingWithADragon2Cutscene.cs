// Decompiled with JetBrains decompiler
// Type: Wish.DealingWithADragon2Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DealingWithADragon2Cutscene : Cutscene
{
  private NPCAI peter;
  [SerializeField]
  private GameObject fishBoss;
  [SerializeField]
  private GameObject cam;
  [SerializeField]
  private List<PathDescription> _playerPathToPeter;
  [SerializeField]
  private List<PathDescription> _peterPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("DealingWithADragon2Quest");
    Player.Instance.QuestList.StartQuest("DealingWithADragon3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DealingWithADragon2Cutscene adragon2Cutscene = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon2Cutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) adragon2Cutscene).Continue));
    yield return (object) adragon2Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(adragon2Cutscene._playerPathToPeter, 5f, new UnityAction(adragon2Cutscene.\u003CSceneRoutine\u003Eb__6_1));
    yield return (object) adragon2Cutscene.WaitForContinue();
    adragon2Cutscene.peter.FacingDirection = Direction.West;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(adragon2Cutscene.peter.Bust, adragon2Cutscene.peter.NPCName);
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O01, (UnityAction) null)
    }, false);
    yield return (object) adragon2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon2_D02, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) adragon2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon2_D03, false);
    DialogueController.Instance.SetDialogueBustVisuals(adragon2Cutscene.peter.Bust, adragon2Cutscene.peter.NPCName);
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O04A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon2_O04B, (UnityAction) null)
    }, false);
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O05, (UnityAction) (() => Player.Instance.Inventory.AddItem(3400)))
    }, false);
    yield return (object) adragon2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon2_D06, true);
    adragon2Cutscene.peter.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) adragon2Cutscene.DialogueSingle("...[]...", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O06A, (UnityAction) null),
      (ScriptLocalization.WhatsTheHoldUp, (UnityAction) null)
    }, false);
    adragon2Cutscene.peter.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(adragon2Cutscene.peter.Bust, adragon2Cutscene.peter.NPCName);
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O07A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon2_O07B, (UnityAction) null)
    }, false);
    adragon2Cutscene.peter.FacingDirection = Direction.South;
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O08A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon2_O08B, (UnityAction) null)
    }, true);
    Player.Instance.facingDirection = Direction.South;
    adragon2Cutscene.peter.SetLayer(1, true);
    yield return (object) new WaitForSeconds(2f);
    adragon2Cutscene.fishBoss.SetActive(true);
    adragon2Cutscene.fishBoss.transform.DOMoveZ(0.0f, 1f);
    yield return (object) new WaitForSeconds(3f);
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O09, (UnityAction) null)
    }, false);
    yield return (object) adragon2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon2_D10, true);
    adragon2Cutscene.fishBoss.transform.DOMoveZ(5.5f, 2f);
    yield return (object) new WaitForSeconds(2f);
    adragon2Cutscene.fishBoss.SetActive(false);
    yield return (object) adragon2Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon2_D11, true);
    yield return (object) new WaitForSeconds(2f);
    adragon2Cutscene.peter.SetLayer(0, true);
    Player.Instance.facingDirection = Direction.East;
    adragon2Cutscene.peter.FacingDirection = Direction.West;
    yield return (object) adragon2Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon2_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon2_O12, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(21051);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon2Cutscene.\u003CSceneRoutine\u003Eb__6_2), new UnityAction(((Cutscene) adragon2Cutscene).Continue));
    yield return (object) adragon2Cutscene.WaitForContinue();
    adragon2Cutscene.Complete();
  }
}
