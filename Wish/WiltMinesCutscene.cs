// Decompiled with JetBrains decompiler
// Type: Wish.WiltMinesCutscene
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

public class WiltMinesCutscene : Cutscene
{
  [SerializeField]
  private WiltMinesInteract wiltInteract;
  private bool[] hasKeyType = new bool[3];
  private string[] mineThemes = new string[4]
  {
    "BeeMines",
    "FlowerMines",
    "TempleMines",
    "MushroomMines"
  };
  private string currentMineTheme;

  protected override IEnumerator SceneRoutine()
  {
    WiltMinesCutscene wiltMinesCutscene = this;
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TalkedToMinesWilt"))
    {
      yield return (object) wiltMinesCutscene.FirstTimeTalkingToIntro();
    }
    else
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Wilt);
      yield return (object) wiltMinesCutscene.DialogueSingleNoResponse(ScriptLocalization.WiltMines_D01, false);
      yield return (object) wiltMinesCutscene.TalkingToWilt();
    }
    wiltMinesCutscene.ExitCutscene();
  }

  private IEnumerator FirstTimeTalkingToIntro()
  {
    WiltMinesCutscene wiltMinesCutscene = this;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Wilt);
    yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsThisPlace, (UnityAction) (() => { }))
    }, false);
    yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WiltMines_O03, (UnityAction) (() => { }))
    }, false);
    yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WiltMines_O04, (UnityAction) (() => { }))
    }, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToMinesWilt", true);
    yield return (object) wiltMinesCutscene.TalkingToWilt();
  }

  private IEnumerator TalkingToWilt()
  {
    WiltMinesCutscene wiltMinesCutscene = this;
    int response = -1;
    yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WiltMines_O05A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.WiltMines_O05B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() => this.wiltInteract.EndInteract(0)))
    }, false);
    if (response == 0)
      yield return (object) wiltMinesCutscene.GiveKey();
    if (response == 1)
    {
      yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WiltMines_O06, (UnityAction) (() => { }))
      }, false);
      yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WiltMines_O07, (UnityAction) (() => this.StartCoroutine(this.SceneRoutine())))
      }, false);
    }
  }

  private IEnumerator GiveKey()
  {
    WiltMinesCutscene wiltMinesCutscene = this;
    int giveKey = -1;
    string str1 = wiltMinesCutscene.CheckHasKey(1, ScriptLocalization.WiltMines_O08A, 1253, 0);
    string str2 = wiltMinesCutscene.CheckHasKey(1, ScriptLocalization.WiltMines_O08B, 1254, 1);
    string str3 = wiltMinesCutscene.CheckHasKey(1, ScriptLocalization.WiltMines_O08C, 1255, 2);
    yield return (object) wiltMinesCutscene.DialogueSingle(ScriptLocalization.WiltMines_D08, new List<(string, UnityAction)>()
    {
      (str1, (UnityAction) (() => giveKey = 0)),
      (str2, (UnityAction) (() => giveKey = 1)),
      (str3, (UnityAction) (() => giveKey = 2)),
      (ScriptLocalization.WiltMines_O08D, (UnityAction) (() => giveKey = 3))
    }, false);
    if (giveKey < 3)
    {
      if (wiltMinesCutscene.hasKeyType[giveKey])
      {
        yield return (object) wiltMinesCutscene.DialogueSingleNoResponse(ScriptLocalization.WiltMines_D09, true);
        wiltMinesCutscene.wiltInteract.EndInteract(0);
        wiltMinesCutscene.EnterMines(giveKey);
      }
      else
      {
        yield return (object) wiltMinesCutscene.DialogueSingleNoResponse(ScriptLocalization.WiltMines_D10, false);
        yield return (object) wiltMinesCutscene.GiveKey();
      }
    }
    else
    {
      wiltMinesCutscene.StopAllCoroutines();
      wiltMinesCutscene.StartCoroutine(wiltMinesCutscene.SceneRoutine());
    }
  }

  private void EnterMines(int keyType)
  {
    this.currentMineTheme = this.mineThemes[SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("NVDailyMineTheme")];
    string floorSize = this.DetermineMineSize(keyType);
    Debug.Log((object) floorSize);
    Vector2 location = new Vector2(0.0f, 0.0f);
    switch (this.currentMineTheme)
    {
      case "BeeMines":
        if (floorSize == "Small")
          location = new Vector2(155.75f, 177.8963f);
        else if (floorSize == "Medium")
          location = new Vector2(231.7917f, 146.7247f);
        else if (floorSize == "Large")
          location = new Vector2(179.3333f, 155.976f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(179.3333f, 155.976f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "BeeMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BeeUnlock" + floorSize, true);
        }));
        break;
      case "FlowerMines":
        if (floorSize == "Small")
          location = new Vector2(205.9583f, 175.8928f);
        else if (floorSize == "Medium")
          location = new Vector2(238.3167f, 133.3486f);
        else if (floorSize == "Large")
          location = new Vector2(194.4583f, 109.7783f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(194.4583f, 109.7783f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "FlowerMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FlowerUnlock" + floorSize, true);
        }));
        break;
      case "TempleMines":
        if (floorSize == "Small")
          location = new Vector2(201.625f, 129.5184f);
        else if (floorSize == "Medium")
          location = new Vector2(164.5833f, 125.04f);
        else if (floorSize == "Large")
          location = new Vector2(176f, 157.2723f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(176f, 157.2723f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "TempleMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TempleUnlock" + floorSize, true);
        }));
        break;
      case "MushroomMines":
        if (floorSize == "Small")
          location = new Vector2(54.125f, 127.5739f);
        else if (floorSize == "Medium")
          location = new Vector2(98.95834f, 118.6172f);
        else if (floorSize == "Large")
          location = new Vector2(98.95834f, 118.4404f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(98.95834f, 118.4404f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "MushroomMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MushroomUnlock" + floorSize, true);
        }));
        break;
    }
  }

  private string DetermineMineSize(int keyType)
  {
    string mineSize = "";
    float m = Random.Range(0.0f, 99f);
    switch (keyType)
    {
      case 0:
        Player.Instance.Inventory.RemoveItem(1253, 1);
        mineSize = (double) m <= 49.0 ? "Small" : (this.IsValueBetween(50f, 74f, m) ? "Medium" : (this.IsValueBetween(75f, 99f, m) ? "Large" : "Error"));
        break;
      case 1:
        Player.Instance.Inventory.RemoveItem(1254, 1);
        mineSize = (double) m <= 14.0 ? "Small" : (this.IsValueBetween(15f, 64f, m) ? "Medium" : (this.IsValueBetween(65f, 99f, m) ? "Large" : "Error"));
        break;
      case 2:
        Player.Instance.Inventory.RemoveItem(1255, 1);
        mineSize = (double) m <= 19.0 ? "Medium" : (this.IsValueBetween(20f, 99f, m) ? "Large" : "Error");
        break;
    }
    return mineSize;
  }

  private bool IsValueBetween(float p1, float p2, float m)
  {
    if ((double) p1 < (double) m && (double) m < (double) p2)
      return true;
    return (double) p2 < (double) m && (double) m < (double) p1;
  }

  private string CheckHasKey(int cost, string optionText, int item, int keyType)
  {
    if (!Player.Instance.Inventory.HasEnough(item, cost))
    {
      optionText = "<color=\"red\">" + optionText;
      this.hasKeyType[keyType] = false;
    }
    else
      this.hasKeyType[keyType] = true;
    return optionText;
  }
}
