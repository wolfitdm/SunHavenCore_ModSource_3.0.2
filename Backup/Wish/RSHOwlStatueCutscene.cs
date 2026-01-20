// Decompiled with JetBrains decompiler
// Type: Wish.RSHOwlStatueCutscene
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

public class RSHOwlStatueCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _giuseppePath;
  [SerializeField]
  private PathDescription _giuseppePathToLadder;
  private NPCAI giuseppeAi;
  [SerializeField]
  private GameObject _giuseppeLadder;

  public override void Initialize()
  {
    base.Initialize();
    this._giuseppeLadder.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringOwlStatue"));
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHOwlStatue") < 1)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Giuseppe");
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RSHOwlStatueQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RSHOwlStatueCutscene owlStatueCutscene = this;
    Player.Instance.QuestList.StartQuest("RSHOwlStatueQuest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(owlStatueCutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) owlStatueCutscene).Continue));
    yield return (object) owlStatueCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    owlStatueCutscene.giuseppeAi.SetFullPath(owlStatueCutscene._giuseppePath, new UnityAction(owlStatueCutscene.\u003CSceneRoutine\u003Eb__6_1), 0.0f, true);
    yield return (object) owlStatueCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) owlStatueCutscene.DialogueSingle(ScriptLocalization.RSHOwlStatue_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHOwlStatue_O1, (UnityAction) (() => { }))
    }, false);
    yield return (object) owlStatueCutscene.DialogueSingle(ScriptLocalization.RSHOwlStatue_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHOwlStatue_O2A, (UnityAction) (() => { })),
      (ScriptLocalization.RSHOwlStatue_O2B, (UnityAction) (() => { }))
    }, true);
    yield return (object) new WaitForSeconds(0.5f);
    owlStatueCutscene.giuseppeAi.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) owlStatueCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHOwlStatue_D3, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringOwlStatue", true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(owlStatueCutscene.\u003CSceneRoutine\u003Eb__6_2), new UnityAction(((Cutscene) owlStatueCutscene).Continue));
    yield return (object) owlStatueCutscene.WaitForContinue();
    owlStatueCutscene.Complete();
  }
}
