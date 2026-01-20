// Decompiled with JetBrains decompiler
// Type: Wish.WitherballMaskCutscene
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

public class WitherballMaskCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  private bool isMaskGiven;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballMaskCutscene witherballMaskCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Witherball_TNPC_Aeacus_Name);
    yield return (object) witherballMaskCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Attend_D3, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(witherballMaskCutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) witherballMaskCutscene).Continue));
    yield return (object) witherballMaskCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) witherballMaskCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Attend_D5, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(234.7f, 103.12f, 0.0f), "WithergateBall", onLoad: new UnityAction(witherballMaskCutscene.\u003CSceneRoutine\u003Eb__3_1));
    yield return (object) witherballMaskCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Witherball_TNPC_Aeacus_Name);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) witherballMaskCutscene.DialogueSingle(ScriptLocalization.Witherball_Attend_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Witherball_Attend_R6a, new UnityAction(witherballMaskCutscene.\u003CSceneRoutine\u003Eb__3_2)),
      (ScriptLocalization.Witherball_Attend_R6b, new UnityAction(witherballMaskCutscene.\u003CSceneRoutine\u003Eb__3_3)),
      (ScriptLocalization.Witherball_Attend_R6c, new UnityAction(witherballMaskCutscene.\u003CSceneRoutine\u003Eb__3_4)),
      (ScriptLocalization.Witherball_Attend_R6d, new UnityAction(witherballMaskCutscene.\u003CSceneRoutine\u003Eb__3_5))
    }, false);
    if (witherballMaskCutscene.isMaskGiven)
      witherballMaskCutscene.Complete();
  }

  private IEnumerator MoreMaskOptions()
  {
    WitherballMaskCutscene witherballMaskCutscene = this;
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) witherballMaskCutscene.DialogueSingle(ScriptLocalization.Witherball_Attend_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Witherball_Attend_R6e, new UnityAction(witherballMaskCutscene.\u003CMoreMaskOptions\u003Eb__4_0)),
      (ScriptLocalization.Witherball_Attend_R6f, new UnityAction(witherballMaskCutscene.\u003CMoreMaskOptions\u003Eb__4_1)),
      (ScriptLocalization.Witherball_Attend_R6g, new UnityAction(witherballMaskCutscene.\u003CMoreMaskOptions\u003Eb__4_2)),
      (ScriptLocalization.Witherball_Attend_R6h, new UnityAction(witherballMaskCutscene.\u003CMoreMaskOptions\u003Eb__4_3))
    }, false);
    if (witherballMaskCutscene.isMaskGiven)
      witherballMaskCutscene.Complete();
  }

  private IEnumerator PerviousMaskOptions()
  {
    WitherballMaskCutscene witherballMaskCutscene = this;
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) witherballMaskCutscene.DialogueSingle(ScriptLocalization.Witherball_Attend_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Witherball_Attend_R6a, new UnityAction(witherballMaskCutscene.\u003CPerviousMaskOptions\u003Eb__5_0)),
      (ScriptLocalization.Witherball_Attend_R6b, new UnityAction(witherballMaskCutscene.\u003CPerviousMaskOptions\u003Eb__5_1)),
      (ScriptLocalization.Witherball_Attend_R6c, new UnityAction(witherballMaskCutscene.\u003CPerviousMaskOptions\u003Eb__5_2)),
      (ScriptLocalization.Witherball_Attend_R6d, new UnityAction(witherballMaskCutscene.\u003CPerviousMaskOptions\u003Eb__5_3))
    }, false);
    if (witherballMaskCutscene.isMaskGiven)
      witherballMaskCutscene.Complete();
  }

  private void GiveMask(int maskSelected)
  {
    switch (maskSelected)
    {
      case 1:
        Player.Instance.Inventory.AddItem(62120);
        break;
      case 2:
        Player.Instance.Inventory.AddItem(62121);
        break;
      case 3:
        Player.Instance.Inventory.AddItem(62122);
        break;
      case 4:
        Player.Instance.Inventory.AddItem(62123);
        break;
      case 5:
        Player.Instance.Inventory.AddItem(62124);
        break;
      case 6:
        Player.Instance.Inventory.AddItem(62125);
        break;
    }
    this.isMaskGiven = true;
  }
}
