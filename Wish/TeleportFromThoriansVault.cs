// Decompiled with JetBrains decompiler
// Type: Wish.TeleportFromThoriansVault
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

public class TeleportFromThoriansVault : Cutscene
{
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TeleportFromThoriansVault fromThoriansVault = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(fromThoriansVault.\u003CSceneRoutine\u003Eb__2_0), new UnityAction(((Cutscene) fromThoriansVault).Continue));
    yield return (object) fromThoriansVault.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MageCristus);
    bool conversationActive = true;
    while (conversationActive)
    {
      int response = 0;
      yield return (object) fromThoriansVault.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_R3R4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ThoriansVault_O10a, (UnityAction) (() => response = 1)),
        (ScriptLocalization.ThoriansVault_O01b, (UnityAction) (() => response = 2)),
        (ScriptLocalization.ThoriansVault_O10b, (UnityAction) (() => response = 3))
      }, false);
      if (response == 1)
      {
        yield return (object) fromThoriansVault.LeaveMyriad();
        conversationActive = false;
      }
      else if (response == 2)
        yield return (object) fromThoriansVault.ExplainMyriad();
      else if (response == 3)
      {
        yield return (object) fromThoriansVault.EndConversation();
        conversationActive = false;
      }
    }
  }

  private IEnumerator LeaveMyriad()
  {
    TeleportFromThoriansVault fromThoriansVault = this;
    yield return (object) fromThoriansVault.DialogueSingleNoResponse(ScriptLocalization.ThoriansVault_D11, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(770.15f, 213.04f, 0.0f), "GCDockDistrict", onFade: new UnityAction(fromThoriansVault.\u003CLeaveMyriad\u003Eb__3_0), fadeType: SceneFadeType.Fade);
    yield return (object) fromThoriansVault.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    fromThoriansVault.Complete();
  }

  private IEnumerator ExplainMyriad()
  {
    TeleportFromThoriansVault fromThoriansVault = this;
    int response = 0;
    yield return (object) fromThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThoriansVault_O04, (UnityAction) null)
    }, false);
    yield return (object) fromThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThoriansVault_O01a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) fromThoriansVault.LeaveMyriad();
    else
      yield return (object) fromThoriansVault.EndConversation();
  }

  private IEnumerator EndConversation()
  {
    TeleportFromThoriansVault fromThoriansVault = this;
    yield return (object) fromThoriansVault.DialogueSingleNoResponse(ScriptLocalization.ThoriansVault_D12, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(fromThoriansVault.\u003CEndConversation\u003Eb__5_0));
    yield return (object) fromThoriansVault.WaitForContinue();
    fromThoriansVault.Complete();
  }
}
