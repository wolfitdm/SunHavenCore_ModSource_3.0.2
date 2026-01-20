// Decompiled with JetBrains decompiler
// Type: Wish.RSHClothingStoreCutscene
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

public class RSHClothingStoreCutscene : Cutscene
{
  [SerializeField]
  private PathDescription _annePath;
  [SerializeField]
  private PathDescription _cynthiaPath;
  [SerializeField]
  private List<PathDescription> _playerPath;
  private NPCAI anneAI;
  private NPCAI cynthiaAI;
  [SerializeField]
  private GameObject hunkGO;

  private void Start()
  {
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringClothingStore") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredClothingStore"))
        this.hunkGO.SetActive(true);
      else
        this.hunkGO.SetActive(false);
    }), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RSHClothingStoreQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RSHClothingStoreCutscene clothingStoreCutscene = this;
    Player.Instance.QuestList.StartQuest("RSHClothingStoreQuest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(clothingStoreCutscene.\u003CSceneRoutine\u003Eb__8_0), new UnityAction(((Cutscene) clothingStoreCutscene).Continue));
    yield return (object) clothingStoreCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cynthia);
    yield return (object) clothingStoreCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHClothingStore_D1, false);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(clothingStoreCutscene._playerPath, 5f, new UnityAction(clothingStoreCutscene.\u003CSceneRoutine\u003Eb__8_1));
    yield return (object) clothingStoreCutscene.WaitForContinue();
    clothingStoreCutscene.anneAI.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(clothingStoreCutscene.anneAI.Bust, clothingStoreCutscene.anneAI.NPCName);
    yield return (object) clothingStoreCutscene.DialogueSingle(ScriptLocalization.RSHClothingStore_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHClothingStore_O2, (UnityAction) (() => { }))
    }, false);
    clothingStoreCutscene.anneAI.FacingDirection = Direction.South;
    clothingStoreCutscene.cynthiaAI.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cynthia);
    yield return (object) clothingStoreCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHClothingStore_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(clothingStoreCutscene.anneAI.Bust, clothingStoreCutscene.anneAI.NPCName);
    yield return (object) clothingStoreCutscene.DialogueSingle(ScriptLocalization.RSHClothingStore_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LetsDoIt, (UnityAction) (() => { }))
    }, false);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringClothingStore", true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(clothingStoreCutscene.\u003CSceneRoutine\u003Eb__8_2), new UnityAction(((Cutscene) clothingStoreCutscene).Continue));
    yield return (object) clothingStoreCutscene.WaitForContinue();
    clothingStoreCutscene.Complete();
  }
}
