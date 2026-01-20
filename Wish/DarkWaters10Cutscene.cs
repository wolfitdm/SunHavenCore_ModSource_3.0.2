// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters10Cutscene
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

public class DarkWaters10Cutscene : Cutscene
{
  [SerializeField]
  private GameObject jellyfish;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToJellyfish;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters10Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters10Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters10Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters11Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneJellyfishUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters10Cutscene waters10Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters10Cutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) waters10Cutscene).Continue));
    yield return (object) waters10Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters10Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters10_D01, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters10Cutscene.\u003CSceneRoutine\u003Eb__5_1), new UnityAction(((Cutscene) waters10Cutscene).Continue));
    yield return (object) waters10Cutscene.WaitForContinue();
    yield return (object) waters10Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters10_D02, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters10Cutscene.\u003CSceneRoutine\u003Eb__5_2), new UnityAction(((Cutscene) waters10Cutscene).Continue));
    yield return (object) waters10Cutscene.WaitForContinue();
    waters10Cutscene.Complete();
  }
}
