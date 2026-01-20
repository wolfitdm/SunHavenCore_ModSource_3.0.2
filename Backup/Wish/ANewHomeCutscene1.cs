// Decompiled with JetBrains decompiler
// Type: Wish.ANewHomeCutscene1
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

public class ANewHomeCutscene1 : Cutscene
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
    Player.Instance.QuestList.CompleteQuest("ANewHome2Quest");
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
    ANewHomeCutscene1 anewHomeCutscene1 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) anewHomeCutscene1).Continue));
    yield return (object) anewHomeCutscene1.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(306.0833f, 134.9985f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    anewHomeCutscene1.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", new Vector3(306.0833f, 139.0643f, 0.0f));
    anewHomeCutscene1.gorwin.FacingDirection = Direction.South;
    string str1 = "";
    string str2 = " <sprite=\"race_dialogue_human_icon\" index=0>";
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        str2 = " <sprite=\"race_dialogue_human_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Human;
        break;
      case 1:
        str2 = " <sprite=\"race_dialogue_elf_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Elven;
        break;
      case 2:
        str2 = " <sprite=\"race_dialogue_amari_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Amari;
        break;
      case 3:
        str2 = " <sprite=\"race_dialogue_naga_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Naga;
        break;
      case 4:
        str2 = " <sprite=\"race_dialogue_elemental_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Elemental;
        break;
      case 5:
        str2 = " <sprite=\"race_dialogue_angel_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Angel;
        break;
      case 6:
        str2 = " <sprite=\"race_dialogue_demon_icon\" index=0>";
        str1 = ScriptLocalization.ANewHome1_Race_Demon;
        break;
    }
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingle($"{str2}   {str1}", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O01, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene1.DialogueTreeNormal(ScriptLocalization.ANewHome1_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O02A, (UnityAction) null),
      (ScriptLocalization.ANewHome1_O02B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.ANewHome1_D03,
      ScriptLocalization.ANewHome1_D04
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BeenExpectingMe, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BeenExpectingMe, (UnityAction) null)
      }
    }, false);
    yield return (object) anewHomeCutscene1.DialogueSingle(ScriptLocalization.ANewHome1_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O05, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene1.DialogueSingle(ScriptLocalization.ANewHome1_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O06, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene1.DialogueSingle(ScriptLocalization.ANewHome1_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene1.DialogueSingle(ScriptLocalization.ANewHome1_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O08, (UnityAction) null)
    }, true);
    NPCAI gorwin1 = anewHomeCutscene1.gorwin;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(306.0833f, 139.0643f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(304.875f, 139.0643f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(304.875f, 132.8182f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(299.6667f, 132.8182f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) anewHomeCutscene1).Continue);
    gorwin1.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) new WaitForSeconds(2.95f);
    Player instance1 = Player.Instance;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(306.0833f, 134.9985f, 0.0f)
    });
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(304.875f, 134.9985f, 0.0f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(304.875f, 132.8182f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(301.6667f, 132.8182f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) anewHomeCutscene1).Continue);
    instance1.SetFullPath(path2, 2.1f, onComplete2);
    yield return (object) anewHomeCutscene1.WaitForContinue();
    yield return (object) anewHomeCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(148.25f, 100.8806f), "NelvariFarm", onFade: (UnityAction) (() =>
    {
      this.Continue();
      Object.FindObjectOfType<CameraBounds>()?.SetActiveBounds(Player.Instance);
      this.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(142.2917f, 103.0608f, 0.0f));
      this.wesley.FacingDirection = Direction.South;
      this.Lily = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(144.25f, 103.0608f, 0.0f));
      this.Lily.FacingDirection = Direction.South;
      this.gorwin.transform.position = (Vector3) new Vector2(146.2917f, 100.8806f);
      this.gorwin.Scene = "NelvariFarm";
      this.wesley.Scene = "NelvariFarm";
      this.Lily.Scene = "NelvariFarm";
      this.gorwin.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.West;
      Player instance2 = Player.Instance;
      List<PathDescription> path3 = new List<PathDescription>();
      path3.Add(new PathDescription()
      {
        location = new Vector2(148.25f, 100.8806f)
      });
      path3.Add(new PathDescription()
      {
        location = new Vector2(144.25f, 100.8806f)
      });
      UnityAction onComplete3 = new UnityAction(((Cutscene) this).Continue);
      instance2.SetFullPath(path3, 2.1f, onComplete3);
      NPCAI gorwin2 = this.gorwin;
      List<PathDescription> path4 = new List<PathDescription>();
      path4.Add(new PathDescription()
      {
        location = new Vector2(146.2917f, 100.8806f)
      });
      path4.Add(new PathDescription()
      {
        location = new Vector2(142.2917f, 100.8806f)
      });
      UnityAction onComplete4 = new UnityAction(((Cutscene) this).Continue);
      gorwin2.SetFullPath(path4, onComplete4, 0.0f, true);
    }));
    yield return (object) anewHomeCutscene1.WaitForContinue();
    yield return (object) anewHomeCutscene1.WaitForContinue();
    yield return (object) anewHomeCutscene1.WaitForContinue();
    anewHomeCutscene1.gorwin.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.7f);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.wesley);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.wesley);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.Lily);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.Lily);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D15, false);
    anewHomeCutscene1.gorwin.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.7f);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D16, false);
    int response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.wesley);
    yield return (object) anewHomeCutscene1.DialogueSingle(ScriptLocalization.ANewHome1_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O17A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.WelcomeWesley, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
      yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D18, false);
    }
    else
    {
      DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.wesley);
      yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.Hmph, false);
    }
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D20, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.Lily);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.wesley);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.Lily);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D24, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.wesley);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D25, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D26, false);
    Player.Instance.Inventory.AddItem(12031, 10, true);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.gorwin);
    yield return (object) anewHomeCutscene1.DialogueSingleNoResponse(ScriptLocalization.ANewHome1_D27, false);
    DialogueController.Instance.SetDialogueBustVisuals(anewHomeCutscene1.Lily);
    yield return (object) anewHomeCutscene1.DialogueSingle(ScriptLocalization.ANewHome1_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome1_O28, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) anewHomeCutscene1).Continue));
    yield return (object) anewHomeCutscene1.WaitForContinue();
    anewHomeCutscene1.gorwin.FacingDirection = Direction.West;
    anewHomeCutscene1.Complete();
  }
}
