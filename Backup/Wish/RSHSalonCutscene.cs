// Decompiled with JetBrains decompiler
// Type: Wish.RSHSalonCutscene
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

public class RSHSalonCutscene : Cutscene
{
  [SerializeField]
  private PathDescription _tonyaPath;
  [SerializeField]
  private PathDescription _tonyaPathToSalon;
  private NPCAI tonyaAI;

  private void Start()
  {
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHSalon") < 1)
        return;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Tonya");
    }), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RSHSalonQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RSHSalonCutscene rshSalonCutscene = this;
    Player.Instance.QuestList.StartQuest("RSHSalonQuest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(rshSalonCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) rshSalonCutscene).Continue));
    yield return (object) rshSalonCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Tonya);
    yield return (object) rshSalonCutscene.DialogueSingle(ScriptLocalization.RSHSalon_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHSalon_O1, (UnityAction) null)
    }, true);
    rshSalonCutscene.tonyaAI.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) rshSalonCutscene.DialogueSingle(ScriptLocalization.RSHSalon_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHSalon_O2, (UnityAction) null)
    }, false);
    yield return (object) rshSalonCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHSalon_D3, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSalon", true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(rshSalonCutscene.\u003CSceneRoutine\u003Eb__5_1), new UnityAction(((Cutscene) rshSalonCutscene).Continue));
    yield return (object) rshSalonCutscene.WaitForContinue();
    rshSalonCutscene.Complete();
  }
}
