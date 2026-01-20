// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters17Cutscene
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

public class DarkWaters17Cutscene : Cutscene
{
  private NPCAI zaria;
  private NPCAI willie;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToZaria;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToTable;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters17Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters17Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters17Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters18Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters17Cutscene waters17Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters17Cutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) waters17Cutscene).Continue));
    yield return (object) waters17Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters17Cutscene.zaria.Bust, waters17Cutscene.zaria._bustOffset, waters17Cutscene.zaria.NPCName);
    yield return (object) waters17Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters17_D01, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters17Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatsGoingOn, (UnityAction) null),
      (ScriptLocalization.DarkWaters17_O01B, (UnityAction) null)
    }, false);
    waters17Cutscene.zaria.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(waters17Cutscene.zaria.Bust, waters17Cutscene.zaria._bustOffset, waters17Cutscene.zaria.NPCName);
    yield return (object) waters17Cutscene.DialogueSingle(ScriptLocalization.DarkWaters17_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters17_O02, (UnityAction) null)
    }, false);
    yield return (object) waters17Cutscene.DialogueSingle(ScriptLocalization.DarkWaters17_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters17_O03, (UnityAction) null)
    }, false);
    yield return (object) waters17Cutscene.DialogueSingle(ScriptLocalization.DarkWaters17_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters17_O04, (UnityAction) null)
    }, false);
    yield return (object) waters17Cutscene.DialogueSingle(ScriptLocalization.DarkWaters17_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters17_O05, (UnityAction) null)
    }, false);
    yield return (object) waters17Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters17_D06, false);
    // ISSUE: reference to a compiler-generated method
    waters17Cutscene.zaria.SetFullPath(waters17Cutscene.zariaPathToTable, new UnityAction(waters17Cutscene.\u003CSceneRoutine\u003Eb__7_1), 0.0f, true);
    yield return (object) waters17Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters17Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters17_D07, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters17Cutscene.\u003CSceneRoutine\u003Eb__7_2), new UnityAction(((Cutscene) waters17Cutscene).Continue));
    yield return (object) waters17Cutscene.WaitForContinue();
    waters17Cutscene.Complete();
  }
}
