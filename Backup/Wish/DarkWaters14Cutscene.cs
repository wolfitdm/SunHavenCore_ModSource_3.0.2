// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters14Cutscene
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

public class DarkWaters14Cutscene : Cutscene
{
  private NPCAI pod;
  private NPCAI topi;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToEmmett;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [Header("Kids Walk Paths")]
  [SerializeField]
  private List<PathDescription> podPathToCounter;
  [SerializeField]
  private List<PathDescription> topiPathToCounter;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("DarkWaters14Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters14Cutscene), false);
    if (!Player.Instance.QuestList.HasQuestAndCompletedQuest("DarkWaters14Quest"))
      return;
    this.Begin();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters14Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters15Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters14Cutscene waters14Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.pod = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Pod", new Vector3(0.0f, 0.0f, 0.0f));
      this.topi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Topi", new Vector3(0.0f, 0.0f, 0.0f));
      this.cinCamera01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) waters14Cutscene).Continue));
    yield return (object) waters14Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(waters14Cutscene.playerPathToEmmett, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) waters14Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) waters14Cutscene).Continue));
    yield return (object) waters14Cutscene.WaitForContinue();
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D02, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera02.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) waters14Cutscene).Continue));
    yield return (object) waters14Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters14Cutscene.DialogueSingle(ScriptLocalization.DarkWaters14_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters14_O03A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters14_O03B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D04, true);
        break;
      case 1:
        yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D05, true);
        break;
    }
    Player.Instance.SetFullPath(waters14Cutscene.playerPathToExit, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.HideGraphics();
      this.Continue();
    }));
    yield return (object) waters14Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    waters14Cutscene.topi.SetFullPath(waters14Cutscene.topiPathToCounter, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    waters14Cutscene.pod.SetFullPath(waters14Cutscene.podPathToCounter, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) waters14Cutscene.WaitForContinue();
    yield return (object) waters14Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D09, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D10, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(252.22f, 247.74f, 0.0f), "Town10", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.pod);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.topi);
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.ShowGraphics();
      this.cinCamera01.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) waters14Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters14Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters14_D11, true);
    waters14Cutscene.Complete();
  }
}
