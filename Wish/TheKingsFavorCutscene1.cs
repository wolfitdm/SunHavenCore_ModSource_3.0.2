// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene1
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

public class TheKingsFavorCutscene1 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> cordeliaPath;
  private NPCAI cordelia;

  private void OnDisable()
  {
    if (!(bool) (Object) this.cordelia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.cordelia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene1 kingsFavorCutscene1 = this;
    kingsFavorCutscene1.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) kingsFavorCutscene1.cordeliaPath[0].location);
    kingsFavorCutscene1.cordelia.FacingDirection = Direction.South;
    Player.Instance.SetPosition((Vector3) kingsFavorCutscene1.playerPath[0].location);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.7f);
    if (Player.Instance.QuestList.HasQuest("TheKingsFavor1Quest"))
      Player.Instance.QuestList.GetQuest("TheKingsFavor1Quest").SetProgress("enterCastle", 1f);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene1.cordelia.Bust, kingsFavorCutscene1.cordelia.NPCName);
    yield return (object) kingsFavorCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavor1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor1_O01, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor1_D02, false);
    kingsFavorCutscene1.cordelia.SetFullPath(kingsFavorCutscene1.cordeliaPath, (UnityAction) (() => this.Continue()), 0.0f, true);
    Player.Instance.SetFullPath(kingsFavorCutscene1.playerPath, 2.1f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.North;
      this.cordelia.FacingDirection = Direction.South;
    }));
    bool saidSomething = false;
    yield return (object) kingsFavorCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavor1_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor1_O03, (UnityAction) (() => saidSomething = true)),
      (ScriptLocalization.TheKingsFavor1_O04B, (UnityAction) null)
    }, false);
    if (saidSomething)
    {
      saidSomething = false;
      yield return (object) kingsFavorCutscene1.DialogueSingle(ScriptLocalization.UghTrailOff, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavor1_O04A, (UnityAction) (() => saidSomething = true)),
        (ScriptLocalization.TheKingsFavor1_O04B, (UnityAction) null)
      }, false);
    }
    if (saidSomething)
    {
      saidSomething = false;
      yield return (object) kingsFavorCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor1_D05, true);
    }
    yield return (object) kingsFavorCutscene1.WaitForContinue();
    yield return (object) kingsFavorCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(kingsFavorCutscene1.cordeliaPath[kingsFavorCutscene1.cordeliaPath.Count - 1].location + new Vector2(-2f, 0.0f), kingsFavorCutscene1.cordeliaPath[kingsFavorCutscene1.cordeliaPath.Count - 1].sceneToLoadString, new UnityAction(((Cutscene) kingsFavorCutscene1).Continue), (UnityAction) (() =>
    {
      this.cordelia.transform.position = (Vector3) this.cordeliaPath[this.cordeliaPath.Count - 1].location;
      this.cordelia.Scene = this.cordeliaPath[this.cordeliaPath.Count - 1].sceneToLoadString;
      this.cordelia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
    }), (UnityAction) (() => { }));
    yield return (object) kingsFavorCutscene1.WaitForContinue();
    yield return (object) kingsFavorCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor1_D06, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) kingsFavorCutscene1).Continue));
    yield return (object) kingsFavorCutscene1.WaitForContinue();
    kingsFavorCutscene1.Complete();
  }
}
