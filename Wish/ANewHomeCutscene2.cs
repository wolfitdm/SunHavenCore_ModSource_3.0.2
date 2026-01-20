// Decompiled with JetBrains decompiler
// Type: Wish.ANewHomeCutscene2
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

public class ANewHomeCutscene2 : Cutscene
{
  private NPCAI gorwin;
  private NPCAI wesley;
  private NPCAI Lily;

  private void OnDisable()
  {
    if ((bool) (Object) this.gorwin)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    if (!(bool) (Object) this.Lily)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.Lily);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("ANewHome3Quest");
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.gorwin)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    if (!(bool) (Object) this.Lily)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.Lily);
  }

  protected override IEnumerator SceneRoutine()
  {
    ANewHomeCutscene2 anewHomeCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) anewHomeCutscene2).Continue));
    yield return (object) anewHomeCutscene2.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(144.25f, 100.2f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    anewHomeCutscene2.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", new Vector3(141.1f, 100f, 0.0f));
    anewHomeCutscene2.gorwin.FacingDirection = Direction.East;
    anewHomeCutscene2.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(142.2917f, 103.0608f, 0.0f));
    anewHomeCutscene2.wesley.FacingDirection = Direction.South;
    anewHomeCutscene2.Lily = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(144.25f, 103.0608f, 0.0f));
    anewHomeCutscene2.Lily.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.gorwin);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D1, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.Lily);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.wesley);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse("........", false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.gorwin);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.wesley);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.gorwin);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.wesley);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(".......[]...........", false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.gorwin);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.wesley);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene2.gorwin);
    yield return (object) anewHomeCutscene2.DialogueSingleNoResponse(ScriptLocalization.ANewHome2_D8, false);
    anewHomeCutscene2.gorwin.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(141.1f, 100f, 0.0f)
      },
      new PathDescription()
      {
        location = new Vector2(142.2917f, 99.46639f)
      },
      new PathDescription()
      {
        location = new Vector2(154.2917f, 99.46639f)
      }
    });
    NPCAI wesley1 = anewHomeCutscene2.wesley;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(142.2917f, 103.0608f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(142.2917f, 99.46639f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(147.9167f, 99.46639f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) anewHomeCutscene2).Continue);
    wesley1.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.facingDirection = Direction.East;
    yield return (object) anewHomeCutscene2.WaitForContinue();
    anewHomeCutscene2.wesley.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(2f);
    anewHomeCutscene2.wesley._moveSpeedMultiplier = 1.5f;
    NPCAI wesley2 = anewHomeCutscene2.wesley;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = new Vector2(147.9167f, 99.46639f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(151.9167f, 99.46639f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) anewHomeCutscene2).Continue);
    wesley2.SetFullPath(path2, onComplete2, 0.0f, true);
    yield return (object) anewHomeCutscene2.WaitForContinue();
    anewHomeCutscene2.wesley._moveSpeedMultiplier = 1f;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) anewHomeCutscene2).Continue));
    yield return (object) anewHomeCutscene2.WaitForContinue();
    anewHomeCutscene2.Complete();
  }
}
