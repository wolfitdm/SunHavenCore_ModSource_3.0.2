// Decompiled with JetBrains decompiler
// Type: Wish.HitTheCityCutscene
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

public class HitTheCityCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private List<PathDescription> _elyssiaPathToPlayer;
  private NPCAI joseph;
  private NPCAI cristus;
  private NPCAI varris;
  private NPCAI wynn;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("HitTheCityQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    HitTheCityCutscene hitTheCityCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(156.1667f, 147.9621f, 0.0f));
      this.elyssia.FacingDirection = Direction.South;
      this.joseph = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Joseph", new Vector3(158.5417f, 145.5461f, 0.0f));
      this.joseph.FacingDirection = Direction.North;
      this.cristus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Mage Cristus", new Vector3(157.0417f, 145.1337f, 0.0f));
      this.cristus.FacingDirection = Direction.North;
      this.varris = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Varris", new Vector3(155.5417f, 145.1337f, 0.0f));
      this.varris.FacingDirection = Direction.North;
      this.wynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wynn", new Vector3(153.875f, 145.5461f, 0.0f));
      this.wynn.FacingDirection = Direction.North;
      Player.Instance.Transform.position = new Vector3(147.0833f, 150.8494f, 0.0f);
      Player.Instance.facingDirection = Direction.East;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) hitTheCityCutscene).Continue));
    yield return (object) hitTheCityCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hitTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.HitTheCity_D01, false);
    yield return (object) new WaitForSeconds(1f);
    hitTheCityCutscene.elyssia._pathMoveSpeed = 3f;
    hitTheCityCutscene.elyssia.FacingDirection = Direction.West;
    hitTheCityCutscene.elyssia.EmoteSurprised();
    yield return (object) hitTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.HitTheCity_D02, false);
    hitTheCityCutscene.elyssia.SetFullPath(hitTheCityCutscene._elyssiaPathToPlayer, new UnityAction(((Cutscene) hitTheCityCutscene).Continue), 0.0f, true);
    yield return (object) hitTheCityCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hitTheCityCutscene.elyssia.Bust, hitTheCityCutscene.elyssia.NPCName);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O03A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HitTheCity_O03B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HitTheCity_O0405, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HitTheCity_O0405, (UnityAction) null)
      }, false);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O06, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) hitTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.HitTheCity_D07, false);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O08, (UnityAction) null)
    }, false);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O09A, (UnityAction) null),
      (ScriptLocalization.HitTheCity_O09B, (UnityAction) null)
    }, false);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O10, (UnityAction) null)
    }, false);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O11, (UnityAction) null)
    }, false);
    yield return (object) hitTheCityCutscene.DialogueSingle(ScriptLocalization.HitTheCity_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HitTheCity_O12A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HitTheCity_O12B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hitTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.HitTheCity_D13, true);
    else if (response == 2)
      yield return (object) hitTheCityCutscene.DialogueSingleNoResponse(ScriptLocalization.HitTheCity_D14, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.joseph);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cristus);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.varris);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wynn);
      this.cinCam.SetActive(false);
    }), new UnityAction(((Cutscene) hitTheCityCutscene).Continue));
    yield return (object) hitTheCityCutscene.WaitForContinue();
    hitTheCityCutscene.Complete();
  }
}
