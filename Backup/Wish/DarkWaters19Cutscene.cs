// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters19Cutscene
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

public class DarkWaters19Cutscene : Cutscene
{
  private NPCAI zaria;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters19Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters19Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters19Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters20Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestonePalaceUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters19Cutscene waters19Cutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters19Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters19_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters19Cutscene.playerPathToKarish[0].location, "KarishHideout", onLoad: (UnityAction) (() =>
    {
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToPlayer[0].location);
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) waters19Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters19Cutscene.zaria.Bust, waters19Cutscene.zaria._bustOffset, waters19Cutscene.zaria.NPCName);
    yield return (object) waters19Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters19_D02, true);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters19Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters19_O03, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters19Cutscene.zaria.Bust, waters19Cutscene.zaria._bustOffset, waters19Cutscene.zaria.NPCName);
    yield return (object) waters19Cutscene.DialogueSingle(ScriptLocalization.DarkWaters19_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters19_O04, (UnityAction) null)
    }, false);
    yield return (object) waters19Cutscene.DialogueSingle(ScriptLocalization.No_, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters19_O05, (UnityAction) null)
    }, false);
    waters19Cutscene.zaria.FacingDirection = Direction.North;
    GameObject.Find("karish_cave_shell_cannon").SetActive(false);
    yield return (object) new WaitForSeconds(0.5f);
    waters19Cutscene.zaria.SetAnimationStatePermanent(10, Direction.South);
    waters19Cutscene.zaria.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) waters19Cutscene.DialogueSingle(ScriptLocalization.DarkWaters19_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters19_O06, (UnityAction) null)
    }, false);
    yield return (object) waters19Cutscene.DialogueSingle(ScriptLocalization.DarkWaters19_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters19_O07A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters19_O07B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) waters19Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters19_D08, true);
        break;
      case 1:
        yield return (object) waters19Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters19_D09, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters19Cutscene.playerPathToExit[0].location, "KarishHideoutExterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.cinCamera01.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) waters19Cutscene.WaitForContinue();
    waters19Cutscene.Complete();
  }
}
