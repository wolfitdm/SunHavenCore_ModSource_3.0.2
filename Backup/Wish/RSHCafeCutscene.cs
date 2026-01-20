// Decompiled with JetBrains decompiler
// Type: Wish.RSHCafeCutscene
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

public class RSHCafeCutscene : Cutscene
{
  [SerializeField]
  private PathDescription _rozaPath;
  [SerializeField]
  private PathDescription _pintoPath;
  private NPCAI rozaAI;
  private NPCAI pintoAI;

  private void Start()
  {
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHCafe") < 1)
        return;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Pinto");
    }), false);
  }

  public override void Initialize()
  {
    base.Initialize();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (RSHCafeCutscene)))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("RestoredCafe", false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RSHCafeQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RSHCafeCutscene rshCafeCutscene = this;
    Player.Instance.QuestList.StartQuest("RSHCafeQuest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(rshCafeCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) rshCafeCutscene).Continue));
    yield return (object) rshCafeCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) rshCafeCutscene.DialogueSingle(ScriptLocalization.RSHCafe_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHCafe_O1, (UnityAction) null)
    }, true);
    rshCafeCutscene.rozaAI.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) rshCafeCutscene.DialogueSingle(ScriptLocalization.RSHCafe_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHCafe_O2, (UnityAction) null)
    }, false);
    yield return (object) rshCafeCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHCafe_D3, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringCafe", true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(rshCafeCutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) rshCafeCutscene).Continue));
    yield return (object) rshCafeCutscene.WaitForContinue();
    rshCafeCutscene.Complete();
  }
}
