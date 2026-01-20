// Decompiled with JetBrains decompiler
// Type: IntroBirthdayCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class IntroBirthdayCutscene : Cutscene
{
  private NPCAI ronald;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    IntroBirthdayCutscene birthdayCutscene = this;
    UIHandler.Instance.HideAllUI();
    birthdayCutscene.ronald = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ronald");
    birthdayCutscene.ronald.transform.position = new Vector3(365.75f, 123.9205f, 0.0f);
    birthdayCutscene.ronald.FacingDirection = Direction.West;
    int response = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) birthdayCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatsGoingOn, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Birthday_Intro_O1B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) birthdayCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Birthday_Intro_O2, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) birthdayCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Birthday_Intro_O2, (UnityAction) null)
      }, false);
    yield return (object) birthdayCutscene.DialogueSingle(ScriptLocalization.Birthday_Intro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Intro_O4A, (UnityAction) null),
      (ScriptLocalization.Birthday_Intro_O4B, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) birthdayCutscene).Continue));
    yield return (object) birthdayCutscene.WaitForContinue();
    birthdayCutscene.Complete();
  }
}
