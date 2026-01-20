// Decompiled with JetBrains decompiler
// Type: Wish.ChildrenWishingCutscene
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

public class ChildrenWishingCutscene : Cutscene
{
  private NPCAI spouse;
  private string spouseName;
  private string intro;
  private string noResponse;
  private string yesResponse;
  private bool haveKid;
  [SerializeField]
  private GameObject cinCam;
  public GameObject wishingMusic;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKids;
  [Header("Spouse Walk Paths")]
  [SerializeField]
  private List<PathDescription> spousePathToKids;

  public override void Complete()
  {
    this.ExitCutscene();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WantsKids", this.haveKid);
  }

  protected override IEnumerator SceneRoutine()
  {
    ChildrenWishingCutscene childrenWishingCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WantsKids"))
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox((string) null);
      // ISSUE: reference to a compiler-generated method
      // ISSUE: reference to a compiler-generated method
      yield return (object) childrenWishingCutscene.DialogueSingle(ScriptLocalization.ChildrenWishing_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ChildrenWishing_O1A, new UnityAction(childrenWishingCutscene.\u003CSceneRoutine\u003Eb__11_3)),
        (ScriptLocalization.ChildrenWishing_O1B, new UnityAction(childrenWishingCutscene.\u003CSceneRoutine\u003Eb__11_4))
      }, false);
    }
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Married") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Tier3House"))
    {
      childrenWishingCutscene.spouseName = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
      if (childrenWishingCutscene.SpouseRequirementMet())
      {
        childrenWishingCutscene.GetNPCOneLines();
        // ISSUE: reference to a compiler-generated method
        SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(childrenWishingCutscene.\u003CSceneRoutine\u003Eb__11_0), new UnityAction(((Cutscene) childrenWishingCutscene).Continue));
        yield return (object) childrenWishingCutscene.WaitForContinue();
        DialogueController.Instance.ResetDialogue();
        DialogueController.Instance.SetDialogueBustVisuals(childrenWishingCutscene.spouse.Bust, childrenWishingCutscene.spouse._bustOffset, childrenWishingCutscene.spouse.NPCName);
        // ISSUE: reference to a compiler-generated method
        yield return (object) childrenWishingCutscene.DialogueSingle(childrenWishingCutscene.intro, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.ChildrenWishing_O4B, new UnityAction(childrenWishingCutscene.\u003CSceneRoutine\u003Eb__11_5)),
          (ScriptLocalization.ChildrenWishing_O4A, (UnityAction) null)
        }, false);
        if (childrenWishingCutscene.haveKid)
        {
          yield return (object) childrenWishingCutscene.DialogueSingleNoResponse(childrenWishingCutscene.yesResponse, true);
          // ISSUE: reference to a compiler-generated method
          SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(childrenWishingCutscene.\u003CSceneRoutine\u003Eb__11_1), new UnityAction(((Cutscene) childrenWishingCutscene).Continue));
          yield return (object) childrenWishingCutscene.WaitForContinue();
          DialogueController.Instance.SetDefaultBox((string) null);
          yield return (object) childrenWishingCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenWishing_D3, true);
        }
        else
          yield return (object) childrenWishingCutscene.DialogueSingleNoResponse(childrenWishingCutscene.noResponse, true);
        // ISSUE: reference to a compiler-generated method
        SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(childrenWishingCutscene.\u003CSceneRoutine\u003Eb__11_2), new UnityAction(((Cutscene) childrenWishingCutscene).Continue));
        yield return (object) childrenWishingCutscene.WaitForContinue();
      }
      else
        yield return (object) childrenWishingCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenWishing_D2, true);
    }
    else
      yield return (object) childrenWishingCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenWishing_D2, true);
    childrenWishingCutscene.Complete();
  }

  private bool SpouseRequirementMet()
  {
    string progressID;
    switch (this.spouseName)
    {
      case "Catherine":
        progressID = "Catherine Cycle 19";
        break;
      case "Claude":
        progressID = "Claude Cycle 19";
        break;
      case "Darius":
        progressID = "Darius Cycle 19";
        break;
      case "Donovan":
        progressID = "Donovan Cycle 19";
        break;
      case "Elyssia":
        progressID = "Elyssia Cycle 16";
        break;
      case "Iris":
        progressID = "Iris Cycle 19";
        break;
      case "Jun":
        progressID = "Jun Cycle 19";
        break;
      case "Kai":
        progressID = "Kai Cycle 21";
        break;
      case "Karish":
        progressID = "Karish Cycle 20";
        break;
      case "Kitty":
        progressID = "Kitty Cycle 19";
        break;
      case "Liam":
        progressID = "Liam Cycle 19";
        break;
      case "Lucia":
        progressID = "Lucia Cycle 19";
        break;
      case "Lucius":
        progressID = "Lucius Cycle 19";
        break;
      case "Lynn":
        progressID = "Lynn Cycle 19";
        break;
      case "Miyeon":
        progressID = "Miyeon Cycle 19";
        break;
      case "Nathaniel":
        progressID = "Nathaniel Cycle 19";
        break;
      case "Shang":
        progressID = "Shang Cycle 19";
        break;
      case "Thorian":
        progressID = "Thorian Cycle 15";
        break;
      case "Vaan":
        progressID = "Vaan Cycle 19";
        break;
      case "Vivi":
        progressID = "Vivi Cycle 20";
        break;
      case "Wesley":
        progressID = "Wesley Cycle 20";
        break;
      case "Wornhardt":
        progressID = "Wornhardt Cycle 19";
        break;
      case "Xyla":
        progressID = "Xyla Cycle 19";
        break;
      case "Zaria":
        progressID = "Zaria Cycle 21";
        break;
      default:
        progressID = "Anne Cycle 19";
        break;
    }
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(progressID);
  }

  private void GetNPCOneLines()
  {
    string spouseName = this.spouseName;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(spouseName))
    {
      case 82695728:
        if (!(spouseName == "Zaria"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Zaria_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Zaria_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Zaria_N;
        break;
      case 212006823:
        if (!(spouseName == "Elyssia"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Elyssia_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Elyssia_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Elyssia_N;
        break;
      case 240145946:
        if (!(spouseName == "Wornhardt"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Wornhardt_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Wornhardt_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Wornhardt_N;
        break;
      case 672137015:
        if (!(spouseName == "Claude"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Claude_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Claude_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Claude_N;
        break;
      case 722107267:
        if (!(spouseName == "Karish"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Karish_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Karish_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Karish_N;
        break;
      case 901107324:
        if (!(spouseName == "Donovan"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Donovan_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Donovan_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Donovan_N;
        break;
      case 1095679858:
        if (!(spouseName == "Lynn"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Lynn_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Lynn_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Lynn_N;
        break;
      case 1148609073:
        if (!(spouseName == "Vivi"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Vivi_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Vivi_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Vivi_N;
        break;
      case 1187066338:
        if (!(spouseName == "Jun"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Jun_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Jun_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Jun_N;
        break;
      case 1193249308:
        if (!(spouseName == "Miyeon"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Miyeon_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Miyeon_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Miyeon_N;
        break;
      case 1304169048:
        if (!(spouseName == "Thorian"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Thorian_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Thorian_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Thorian_N;
        break;
      case 1349754343:
        if (!(spouseName == "Anne"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Anne_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Anne_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Anne_N;
        break;
      case 1879472056:
        if (!(spouseName == "Liam"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Liam_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Liam_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Liam_N;
        break;
      case 1900052186:
        if (!(spouseName == "Shang"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Shang_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Shang_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Shang_N;
        break;
      case 2047713598:
        if (!(spouseName == "Lucius"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Lucius_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Lucius_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Lucius_N;
        break;
      case 2187006880:
        if (!(spouseName == "Kitty"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Kitty_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Kitty_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Kitty_N;
        break;
      case 2420441721:
        if (!(spouseName == "Xyla"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Xyla_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Xyla_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Xyla_N;
        break;
      case 2566288759:
        if (!(spouseName == "Darius"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Darius_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Darius_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Darius_N;
        break;
      case 2770332896:
        if (!(spouseName == "Wesley"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Wesley_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Wesley_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Wesley_N;
        break;
      case 2933351366:
        if (!(spouseName == "Iris"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Iris_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Iris_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Iris_N;
        break;
      case 2967287925:
        if (!(spouseName == "Lucia"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Lucia_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Lucia_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Lucia_N;
        break;
      case 2997951036:
        if (!(spouseName == "Catherine"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Catherine_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Catherine_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Catherine_N;
        break;
      case 3156368639:
        if (!(spouseName == "Nathaniel"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Nathaniel_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Nathaniel_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Nathaniel_N;
        break;
      case 3463935375:
        if (!(spouseName == "Vaan"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Vaan_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Vaan_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Vaan_N;
        break;
      case 3574614088:
        if (!(spouseName == "Kai"))
          break;
        this.intro = ScriptLocalization.ChildrenWishing_Kai_Intro;
        this.yesResponse = ScriptLocalization.ChildrenWishing_Kai_Y;
        this.noResponse = ScriptLocalization.ChildrenWishing_Kai_N;
        break;
    }
  }
}
