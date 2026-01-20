// Decompiled with JetBrains decompiler
// Type: Wish.GeraldMinesCutscene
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

public class GeraldMinesCutscene : Cutscene
{
  [SerializeField]
  private GeraldMinesInteract geraldInteract;
  private bool[] hasKeyType = new bool[3];
  private string[] mineThemes = new string[3]
  {
    "PumpkinMines",
    "WitchMines",
    "CandyMines"
  };
  private string currentMineTheme;

  protected override IEnumerator SceneRoutine()
  {
    GeraldMinesCutscene geraldMinesCutscene = this;
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TalkedToMinesGerald"))
    {
      yield return (object) geraldMinesCutscene.FirstTimeTalkingToIntro();
    }
    else
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gerald);
      yield return (object) geraldMinesCutscene.DialogueSingleNoResponse(ScriptLocalization.GeraldMines_D01, false);
      yield return (object) geraldMinesCutscene.TalkingToGerald();
    }
    geraldMinesCutscene.ExitCutscene();
  }

  private IEnumerator FirstTimeTalkingToIntro()
  {
    GeraldMinesCutscene geraldMinesCutscene = this;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gerald);
    yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GeraldMines_O02, (UnityAction) (() => { }))
    }, false);
    yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GeraldMines_O03, (UnityAction) (() => { }))
    }, false);
    yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GeraldMines_O04, (UnityAction) (() => { }))
    }, false);
    yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GeraldMines_O05, (UnityAction) (() => { }))
    }, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToMinesGerald", true);
    yield return (object) geraldMinesCutscene.TalkingToGerald();
  }

  private IEnumerator TalkingToGerald()
  {
    GeraldMinesCutscene geraldMinesCutscene = this;
    int response = -1;
    yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GeraldMines_O06, (UnityAction) (() => response = 0)),
      (ScriptLocalization.GeraldMines_O03, (UnityAction) (() => response = 1)),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() => this.geraldInteract.EndInteract(0)))
    }, false);
    if (response == 0)
      yield return (object) geraldMinesCutscene.GiveKey();
    if (response == 1)
    {
      yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GeraldMines_O04, (UnityAction) (() => { }))
      }, false);
      yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GeraldMines_O09, (UnityAction) (() => this.StartCoroutine(this.SceneRoutine())))
      }, false);
    }
  }

  private IEnumerator GiveKey()
  {
    GeraldMinesCutscene geraldMinesCutscene = this;
    int giveKey = -1;
    string str1 = geraldMinesCutscene.CheckHasKey(1, ScriptLocalization.GeraldMines_O07A, 18019, 0);
    string str2 = geraldMinesCutscene.CheckHasKey(1, ScriptLocalization.GeraldMines_O07B, 18018, 1);
    string str3 = geraldMinesCutscene.CheckHasKey(1, ScriptLocalization.GeraldMines_O07C, 18017, 2);
    yield return (object) geraldMinesCutscene.DialogueSingle(ScriptLocalization.GeraldMines_D07, new List<(string, UnityAction)>()
    {
      (str1, (UnityAction) (() => giveKey = 0)),
      (str2, (UnityAction) (() => giveKey = 1)),
      (str3, (UnityAction) (() => giveKey = 2)),
      (ScriptLocalization.GeraldMines_O07D, (UnityAction) (() => giveKey = 3))
    }, false);
    if (giveKey < 3)
    {
      if (geraldMinesCutscene.hasKeyType[giveKey])
      {
        yield return (object) geraldMinesCutscene.DialogueSingleNoResponse(ScriptLocalization.GeraldMines_D08, true);
        geraldMinesCutscene.geraldInteract.EndInteract(0);
        geraldMinesCutscene.EnterMines(giveKey);
      }
      else
      {
        yield return (object) geraldMinesCutscene.DialogueSingleNoResponse(ScriptLocalization.GeraldMines_D09, false);
        yield return (object) geraldMinesCutscene.GiveKey();
      }
    }
    else
    {
      geraldMinesCutscene.StopAllCoroutines();
      geraldMinesCutscene.StartCoroutine(geraldMinesCutscene.SceneRoutine());
    }
  }

  private void EnterMines(int keyType)
  {
    this.currentMineTheme = this.mineThemes[SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("WGDailyMineTheme")];
    string floorSize = this.DetermineMineSize(keyType);
    Debug.Log((object) floorSize);
    Vector2 location = new Vector2(0.0f, 0.0f);
    switch (this.currentMineTheme)
    {
      case "PumpkinMines":
        if (floorSize == "Small")
          location = new Vector2(189.0417f, 278.1279f);
        else if (floorSize == "Medium")
          location = new Vector2(189.5f, 278.1287f);
        else if (floorSize == "Large")
          location = new Vector2(189.3333f, 278.7179f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(189.3333f, 278.7179f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "PumpkinMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PumpkinUnlock" + floorSize, true);
        }));
        break;
      case "WitchMines":
        if (floorSize == "Small")
          location = new Vector2(189.3333f, 135.5877f);
        else if (floorSize == "Medium")
          location = new Vector2(189.125f, 134.6449f);
        else if (floorSize == "Large")
          location = new Vector2(188.4167f, 134.586f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(188.4167f, 134.586f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "WitchMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WitchUnlock" + floorSize, true);
        }));
        break;
      case "CandyMines":
        if (floorSize == "Small")
          location = new Vector2(142.2917f, 231.4007f);
        else if (floorSize == "Medium")
          location = new Vector2(185.9167f, 145.3694f);
        else if (floorSize == "Large")
          location = new Vector2(185.7917f, 145.5461f);
        else if (floorSize == "Error")
        {
          floorSize = "Large";
          location = new Vector2(185.7917f, 145.5461f);
        }
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(location, "CandyMines" + floorSize, (UnityAction) (() =>
        {
          this.Complete();
          Player.Instance.facingDirection = Direction.South;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CandyUnlock" + floorSize, true);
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
        Player.Instance.Inventory.RemoveItem(18019, 1);
        mineSize = (double) m <= 49.0 ? "Small" : (this.IsValueBetween(50f, 74f, m) ? "Medium" : (this.IsValueBetween(75f, 99f, m) ? "Large" : "Error"));
        break;
      case 1:
        Player.Instance.Inventory.RemoveItem(18018, 1);
        mineSize = (double) m <= 14.0 ? "Small" : (this.IsValueBetween(15f, 64f, m) ? "Medium" : (this.IsValueBetween(65f, 99f, m) ? "Large" : "Error"));
        break;
      case 2:
        Player.Instance.Inventory.RemoveItem(18017, 1);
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
