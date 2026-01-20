// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters11Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DarkWaters11Cutscene : Cutscene
{
  private NPCAI zaria;
  private NPCAI willie;
  [SerializeField]
  private GameObject bitterbrine;
  [SerializeField]
  private GameObject brinedJellyfish;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToZaria;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters11Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters11Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters11Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters12Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneJellyfishUnlocked", false);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters11Cutscene waters11Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters11Cutscene.\u003CSceneRoutine\u003Eb__9_0), new UnityAction(((Cutscene) waters11Cutscene).Continue));
    yield return (object) waters11Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(waters11Cutscene.playerPathToZaria, 3f, new UnityAction(waters11Cutscene.\u003CSceneRoutine\u003Eb__9_1));
    yield return (object) waters11Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(waters11Cutscene.zaria.Bust, waters11Cutscene.zaria._bustOffset, waters11Cutscene.zaria.NPCName);
    yield return (object) waters11Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters11_D01, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters11Cutscene.\u003CSceneRoutine\u003Eb__9_2), new UnityAction(((Cutscene) waters11Cutscene).Continue));
    yield return (object) waters11Cutscene.WaitForContinue();
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O41, (UnityAction) null),
      (ScriptLocalization.DarkWaters11_O02B, (UnityAction) null)
    }, true);
    waters11Cutscene.zaria.SetAnimationStatePermanent(8, Direction.East);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters11Cutscene.\u003CSceneRoutine\u003Eb__9_3), new UnityAction(((Cutscene) waters11Cutscene).Continue));
    yield return (object) waters11Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O03, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters11Cutscene.\u003CSceneRoutine\u003Eb__9_4), new UnityAction(((Cutscene) waters11Cutscene).Continue));
    yield return (object) waters11Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    waters11Cutscene.zaria.SetAnimationStatePermanent(9, Direction.East);
    DialogueController.Instance.SetDialogueBustVisuals(waters11Cutscene.zaria.Bust, waters11Cutscene.zaria._bustOffset, waters11Cutscene.zaria.NPCName);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O04A, (UnityAction) null),
      (ScriptLocalization.DarkWaters11_O04B, (UnityAction) null)
    }, false);
    Player.Instance.EmoteSurprised();
    waters11Cutscene.zaria.EmoteSurprised();
    yield return (object) new WaitForSeconds(0.25f);
    waters11Cutscene.zaria.SetAnimationStatePermanent(0, Direction.East);
    waters11Cutscene.brinedJellyfish.SetActive(true);
    waters11Cutscene.brinedJellyfish.gameObject.transform.DOLocalMoveX(-7f, 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) waters11Cutscene).Continue));
    waters11Cutscene.zaria.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.West;
    yield return (object) waters11Cutscene.WaitForContinue();
    waters11Cutscene.brinedJellyfish.gameObject.transform.DOLocalMoveY(-15f, 3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) waters11Cutscene).Continue));
    yield return (object) waters11Cutscene.WaitForContinue();
    waters11Cutscene.zaria.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.25f);
    yield return (object) waters11Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O05, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O06A, (UnityAction) null),
      (ScriptLocalization.Yes_, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Mad);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O07A, (UnityAction) null),
      (ScriptLocalization.DarkWaters11_O07B, (UnityAction) null),
      (ScriptLocalization.DarkWaters11_O07C, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.Emote(EmoteType.Happy, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O03B, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O09A, (UnityAction) null),
      (ScriptLocalization.DarkWaters11_O09B, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O10A, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters11_D11, false);
    DialogueController.Instance.Emote(EmoteType.None, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O12, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters11_O13A, (UnityAction) null),
      (ScriptLocalization.LetsDoIt, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming1_O04B, (UnityAction) null)
    }, false);
    yield return (object) waters11Cutscene.DialogueSingle(ScriptLocalization.DarkWaters11_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonPerspective1_O05B, (UnityAction) null),
      (ScriptLocalization.DarkWaters11_O15B, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters11Cutscene.\u003CSceneRoutine\u003Eb__9_5), new UnityAction(((Cutscene) waters11Cutscene).Continue));
    yield return (object) waters11Cutscene.WaitForContinue();
    waters11Cutscene.Complete();
  }
}
