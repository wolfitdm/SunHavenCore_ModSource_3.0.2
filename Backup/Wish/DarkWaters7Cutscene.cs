// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters7Cutscene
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

public class DarkWaters7Cutscene : Cutscene
{
  private NPCAI karish;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters7Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters7Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters7Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters8Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", false);
    this.SummonRealKarish();
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters7Cutscene darkWaters7Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(darkWaters7Cutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) darkWaters7Cutscene).Continue));
    yield return (object) darkWaters7Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    darkWaters7Cutscene.karish.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    darkWaters7Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters7Cutscene.karish.Bust, darkWaters7Cutscene.karish._bustOffset, darkWaters7Cutscene.karish.NPCName);
    yield return (object) darkWaters7Cutscene.DialogueSingle(ScriptLocalization.DarkWaters07_D00, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WellTrailOff, (UnityAction) null)
    }, false);
    darkWaters7Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(darkWaters7Cutscene.\u003CSceneRoutine\u003Eb__6_1), new UnityAction(((Cutscene) darkWaters7Cutscene).Continue));
    yield return (object) darkWaters7Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters7Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters07_D01, false);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters7Cutscene.karish.Bust, darkWaters7Cutscene.karish._bustOffset, darkWaters7Cutscene.karish.NPCName);
    yield return (object) darkWaters7Cutscene.DialogueSingle(ScriptLocalization.DarkWaters07_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters07_O02, (UnityAction) null)
    }, false);
    yield return (object) darkWaters7Cutscene.DialogueSingle(ScriptLocalization.DarkWaters07_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters07_O03, (UnityAction) null)
    }, false);
    yield return (object) darkWaters7Cutscene.DialogueSingle(ScriptLocalization.DarkWaters07_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters07_O04A, (UnityAction) null),
      (ScriptLocalization.DarkWaters07_O04B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(darkWaters7Cutscene.\u003CSceneRoutine\u003Eb__6_2), new UnityAction(((Cutscene) darkWaters7Cutscene).Continue));
    yield return (object) darkWaters7Cutscene.WaitForContinue();
    darkWaters7Cutscene.Complete();
  }

  private void SummonRealKarish()
  {
    this.karish = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Karish");
    this.karish.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.DarkWaters07_D05
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.karish.EndInteract(0))
          }
        }
      }
    });
  }
}
