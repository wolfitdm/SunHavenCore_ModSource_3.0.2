// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters9Cutscene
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

public class DarkWaters9Cutscene : Cutscene
{
  private NPCAI zaria;
  private NPCAI willie;
  [SerializeField]
  private GameObject bitterbrine;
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
    if (!Player.Instance.QuestList.HasQuest("DarkWaters9Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters9Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters9Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters10Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters9Cutscene darkWaters9Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(244.814f, 197.12f, 0.0f));
      this.zaria.FacingDirection = Direction.East;
      this.willie = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Willie", new Vector3(238.8333f, 202.8218f, 0.0f));
      this.willie.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToZaria[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) darkWaters9Cutscene).Continue));
    yield return (object) darkWaters9Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.SetFullPath(darkWaters9Cutscene.playerPathToZaria, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) darkWaters9Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters9Cutscene.zaria.Bust, darkWaters9Cutscene.zaria._bustOffset, darkWaters9Cutscene.zaria.NPCName);
    yield return (object) darkWaters9Cutscene.DialogueSingle(ScriptLocalization.DarkWaters09_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters09_O01B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.DarkWaters09_O01C, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D02, false);
        break;
      case 1:
        yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D03, false);
        break;
      case 2:
        yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D04, false);
        break;
    }
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters9Cutscene.zaria.Bust, darkWaters9Cutscene.zaria._bustOffset, darkWaters9Cutscene.zaria.NPCName);
    yield return (object) darkWaters9Cutscene.DialogueSingle(ScriptLocalization.DarkWaters09_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O06A, (UnityAction) null),
      (ScriptLocalization.DarkWaters09_O06B, (UnityAction) null)
    }, false);
    yield return (object) darkWaters9Cutscene.DialogueSingle(ScriptLocalization.No_, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O07A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters09_O07B, (UnityAction) (() => response = 1))
    }, false);
    string msg = "";
    switch (response)
    {
      case 0:
        msg = ScriptLocalization.DarkWaters09_D08A;
        break;
      case 1:
        msg = ScriptLocalization.DarkWaters09_D08B;
        break;
    }
    yield return (object) darkWaters9Cutscene.DialogueSingle(msg, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O08A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters09_O08B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.DarkWaters09_O08C, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        msg = ScriptLocalization.DarkWaters09_D09A;
        break;
      case 1:
        msg = ScriptLocalization.DarkWaters09_D09B;
        break;
      case 2:
        msg = ScriptLocalization.DarkWaters09_D09C;
        break;
    }
    yield return (object) darkWaters9Cutscene.DialogueSingle(msg, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O09, (UnityAction) null)
    }, false);
    yield return (object) darkWaters9Cutscene.DialogueSingle(ScriptLocalization.DarkWaters09_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O10A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters09_O10B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D11, true);
        break;
      case 1:
        yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D12, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) darkWaters9Cutscene).Continue));
    yield return (object) darkWaters9Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D13, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.zaria.SetAnimationStatePermanent(9, Direction.East);
      this.bitterbrine.SetActive(true);
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera02.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) darkWaters9Cutscene).Continue));
    yield return (object) darkWaters9Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters9Cutscene.zaria.Bust, darkWaters9Cutscene.zaria._bustOffset, darkWaters9Cutscene.zaria.NPCName);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D14, false);
    darkWaters9Cutscene.zaria.SetAnimationStatePermanent(8, Direction.East);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters9Cutscene.DialogueSingle(ScriptLocalization.DarkWaters09_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O15A, (UnityAction) null),
      (ScriptLocalization.DarkWaters09_O15B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D16, false);
    darkWaters9Cutscene.zaria.SetAnimationStatePermanent(9, Direction.East);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters9Cutscene.zaria.Bust, darkWaters9Cutscene.zaria._bustOffset, darkWaters9Cutscene.zaria.NPCName);
    yield return (object) darkWaters9Cutscene.DialogueSingle(ScriptLocalization.DarkWaters09_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters09_O18A, (UnityAction) null),
      (ScriptLocalization.DarkWaters09_O18B, (UnityAction) null)
    }, false);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D19, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters9Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters09_D20, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.bitterbrine.SetActive(false);
      this.cinCamera01.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
    }), new UnityAction(((Cutscene) darkWaters9Cutscene).Continue));
    yield return (object) darkWaters9Cutscene.WaitForContinue();
    darkWaters9Cutscene.Complete();
  }
}
