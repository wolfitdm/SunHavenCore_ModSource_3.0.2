// Decompiled with JetBrains decompiler
// Type: Wish.ShangIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ShangIntroCutscene : Cutscene
{
  private NPCAI peter;
  private NPCAI rupert;
  private NPCAI shang;
  private NPCAI duizhang;
  [SerializeField]
  private GameObject cam1;
  [SerializeField]
  private GameObject shangBoatGraphics;
  [SerializeField]
  private Transform shangBoatTransform;
  [SerializeField]
  private GameObject shangBoatGangPlank;
  [SerializeField]
  private GameObject shangBoatNet;
  [SerializeField]
  private Vector3[] shipBob;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToPeter;
  [Header("Peter Walk Paths")]
  [SerializeField]
  private List<PathDescription> _peterPath;
  [Header("Rupert Walk Paths")]
  [SerializeField]
  private List<PathDescription> _rupertPath;
  [Header("Shang Walk Paths")]
  [SerializeField]
  private List<PathDescription> _shangPath;
  [SerializeField]
  private List<PathDescription> _shangPathToDock;
  [Header("Duizhang Walk Paths")]
  [SerializeField]
  private List<PathDescription> _duizhangPath;
  [SerializeField]
  private List<PathDescription> _duizhangPathToShip;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ShangsArrivalQuest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedShang", true);
    NPCAI realNpc1 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Shang");
    realNpc1.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc1);
    NPCAI realNpc2 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Duizhang");
    realNpc2.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc2);
    NPCAI realNpc3 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Lei");
    realNpc3.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc3);
    NPCAI realNpc4 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Shirong");
    realNpc4.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc4);
    NPCAI realNpc5 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Wen");
    realNpc5.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc5);
  }

  protected override IEnumerator SceneRoutine()
  {
    ShangIntroCutscene shangIntroCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_0), new UnityAction(((Cutscene) shangIntroCutscene).Continue));
    yield return (object) shangIntroCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(shangIntroCutscene._playerPathToPeter, 5f, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_1));
    yield return (object) shangIntroCutscene.WaitForContinue();
    shangIntroCutscene.peter.FacingDirection = Direction.West;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.peter.Bust, shangIntroCutscene.peter.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D01, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rupert);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.peter.Bust, shangIntroCutscene.peter.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingle(ScriptLocalization.ShangIntro_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_O03A, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O03B, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_2), new UnityAction(((Cutscene) shangIntroCutscene).Continue));
    yield return (object) shangIntroCutscene.WaitForContinue();
    shangIntroCutscene.shangBoatTransform.DOLocalMoveX(-41.5f, 5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutQuad).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) shangIntroCutscene).Continue));
    yield return (object) shangIntroCutscene.WaitForContinue();
    shangIntroCutscene.shangBoatTransform.DOLocalPath(shangIntroCutscene.shipBob, 5f, resolution: 5, gizmoColor: (Color?) new Color?()).SetLoops<TweenerCore<Vector3, Path, PathOptions>>(-1, LoopType.Yoyo);
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_3), new UnityAction(((Cutscene) shangIntroCutscene).Continue));
    yield return (object) shangIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.shang.Bust, shangIntroCutscene.shang._bustOffset, shangIntroCutscene.shang.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D04, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Duizhang);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D05, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) shangIntroCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_O05A, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O05B, (UnityAction) null)
    }, false);
    shangIntroCutscene.shang.FacingDirection = Direction.North;
    shangIntroCutscene.duizhang.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.shang.Bust, shangIntroCutscene.shang._bustOffset, shangIntroCutscene.shang.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingle(ScriptLocalization.ShangIntro_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_O06, (UnityAction) null)
    }, false);
    yield return (object) shangIntroCutscene.DialogueSingle(ScriptLocalization.ShangIntro_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_O07A, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O07B, (UnityAction) null)
    }, false);
    shangIntroCutscene.shang.FacingDirection = Direction.East;
    shangIntroCutscene.duizhang.FacingDirection = Direction.West;
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Duizhang);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D09, false);
    // ISSUE: reference to a compiler-generated method
    shangIntroCutscene.duizhang.SetFullPath(shangIntroCutscene._duizhangPathToShip, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_4), 0.0f, true);
    yield return (object) new WaitForSeconds(0.75f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) shangIntroCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_O09A, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O09B, (UnityAction) null)
    }, false);
    shangIntroCutscene.shang.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.shang.Bust, shangIntroCutscene.shang._bustOffset, shangIntroCutscene.shang.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D10, false);
    // ISSUE: reference to a compiler-generated method
    shangIntroCutscene.shang.SetFullPath(shangIntroCutscene._shangPathToDock, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_5), 0.0f, true);
    yield return (object) new WaitForSeconds(0.75f);
    Player.Instance.facingDirection = Direction.West;
    shangIntroCutscene.peter.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.peter.Bust, shangIntroCutscene.peter.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rupert);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D12, false);
    Player.Instance.facingDirection = Direction.South;
    shangIntroCutscene.peter.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(shangIntroCutscene.peter.Bust, shangIntroCutscene.peter.NPCName);
    yield return (object) shangIntroCutscene.DialogueSingle(ScriptLocalization.ShangIntro_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_O13A, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O13B, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O13C, (UnityAction) null),
      (ScriptLocalization.ShangIntro_O13D, (UnityAction) null)
    }, false);
    yield return (object) shangIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangIntro_D14, false);
    yield return (object) new WaitForSeconds(0.5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(shangIntroCutscene.\u003CSceneRoutine\u003Eb__18_6), new UnityAction(((Cutscene) shangIntroCutscene).Continue));
    yield return (object) shangIntroCutscene.WaitForContinue();
    shangIntroCutscene.Complete();
  }
}
