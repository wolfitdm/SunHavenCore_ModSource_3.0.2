// Decompiled with JetBrains decompiler
// Type: Wish.ProspectorCutscene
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

public class ProspectorCutscene : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ProspectorCutscene prospectorCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) prospectorCutscene).Continue));
    yield return (object) prospectorCutscene.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(141.9583f, 195.8686f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_LeadProspector);
    yield return (object) prospectorCutscene.DialogueSingle(ScriptLocalization.Prospector_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Prospector_O1A, (UnityAction) null),
      (ScriptLocalization.Prospector_O1B, (UnityAction) null)
    }, false);
    yield return (object) prospectorCutscene.DialogueSingle(ScriptLocalization.Prospector_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Prospector_O2, (UnityAction) null)
    }, false);
    yield return (object) prospectorCutscene.DialogueSingle(ScriptLocalization.Prospector_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Prospector_O3, (UnityAction) null)
    }, false);
    yield return (object) prospectorCutscene.DialogueSingle(ScriptLocalization.Prospector_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SeeYa, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) prospectorCutscene).Continue));
    yield return (object) prospectorCutscene.WaitForContinue();
    prospectorCutscene.Complete();
  }
}
