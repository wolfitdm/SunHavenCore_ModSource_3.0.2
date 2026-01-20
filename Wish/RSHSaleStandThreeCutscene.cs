// Decompiled with JetBrains decompiler
// Type: Wish.RSHSaleStandThreeCutscene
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

public class RSHSaleStandThreeCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> emmettPath1;
  [SerializeField]
  private List<PathDescription> emmettPath2;
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private GameObject hunkGO;
  [SerializeField]
  private GameObject repairSignGO;
  [SerializeField]
  private GameObject repairingSignGO;

  private void Start()
  {
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringSaleStandThree") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSaleStandThree"))
      {
        this.hunkGO.SetActive(true);
        this.repairSignGO.SetActive(false);
        this.repairingSignGO.SetActive(true);
      }
      else
      {
        this.hunkGO.SetActive(false);
        this.repairingSignGO.SetActive(false);
      }
    }), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RSHExtraLargeTableQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RSHSaleStandThreeCutscene standThreeCutscene = this;
    Player.Instance.QuestList.StartQuest("RSHExtraLargeTableQuest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(standThreeCutscene.\u003CSceneRoutine\u003Eb__9_0), new UnityAction(((Cutscene) standThreeCutscene).Continue));
    yield return (object) standThreeCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) standThreeCutscene.DialogueSingle(ScriptLocalization.RSHSaleStandOneToFour_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Yup, (UnityAction) null)
    }, true);
    yield return (object) standThreeCutscene.DialogueSingle(ScriptLocalization.RSHSaleStandOneToFour_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHSaleStandOneToFour_O2, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSaleStandThree", true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(standThreeCutscene.\u003CSceneRoutine\u003Eb__9_1), new UnityAction(((Cutscene) standThreeCutscene).Continue));
    yield return (object) standThreeCutscene.WaitForContinue();
    standThreeCutscene.Complete();
  }
}
