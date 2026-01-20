// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdayCakeCutscene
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

public class PlayerBirthdayCakeCutscene : Cutscene
{
  private NPCAI lucia;
  [SerializeField]
  private GameObject birthdayCake;
  [SerializeField]
  private CinematicCamera cinCam1;
  private string[] wishResponse = new string[4]
  {
    "",
    "",
    "",
    ""
  };

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.Inventory.AddItem(3944, 1, true);
  }

  protected override IEnumerator SceneRoutine()
  {
    PlayerBirthdayCakeCutscene birthdayCakeCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    birthdayCakeCutscene.PickWishes();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, new UnityAction(birthdayCakeCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(birthdayCakeCutscene.\u003CSceneRoutine\u003Eb__5_1));
    yield return (object) birthdayCakeCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) birthdayCakeCutscene.DialogueSingle(ScriptLocalization.Birthday_Cake_D1, new List<(string, UnityAction)>()
    {
      (birthdayCakeCutscene.wishResponse[0], (UnityAction) null),
      (birthdayCakeCutscene.wishResponse[1], (UnityAction) null),
      (birthdayCakeCutscene.wishResponse[2], (UnityAction) null),
      (birthdayCakeCutscene.wishResponse[3], (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(0.5f);
    PlayerBirthdayController.Instance.BlowOutCandles();
    PlayerBirthdayController.Instance.StartNPCClapping();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Everyone);
    yield return (object) birthdayCakeCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Cake_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(birthdayCakeCutscene.lucia.Bust, birthdayCakeCutscene.lucia._bustOffset, birthdayCakeCutscene.lucia.NPCName);
    yield return (object) birthdayCakeCutscene.DialogueSingleNoResponse(ScriptLocalization.Birthday_Cake_D3, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(birthdayCakeCutscene.\u003CSceneRoutine\u003Eb__5_2), new UnityAction(((Cutscene) birthdayCakeCutscene).Continue));
    yield return (object) birthdayCakeCutscene.WaitForContinue();
    birthdayCakeCutscene.Complete();
  }

  private void PickWishes()
  {
    string[][] strArray = new string[4][]
    {
      new string[4]
      {
        ScriptLocalization.Birthday_Cake_Wish_01,
        ScriptLocalization.Birthday_Cake_Wish_02,
        ScriptLocalization.Birthday_Cake_Wish_03,
        ScriptLocalization.Birthday_Cake_Wish_04
      },
      new string[4]
      {
        ScriptLocalization.Birthday_Cake_Wish_05,
        ScriptLocalization.Birthday_Cake_Wish_06,
        ScriptLocalization.Birthday_Cake_Wish_07,
        ScriptLocalization.Birthday_Cake_Wish_08
      },
      new string[4]
      {
        ScriptLocalization.Birthday_Cake_Wish_09,
        ScriptLocalization.Birthday_Cake_Wish_10,
        ScriptLocalization.Birthday_Cake_Wish_11,
        ScriptLocalization.Birthday_Cake_Wish_12
      },
      new string[4]
      {
        ScriptLocalization.Birthday_Cake_Wish_13,
        ScriptLocalization.Birthday_Cake_Wish_14,
        ScriptLocalization.Birthday_Cake_Wish_15,
        ScriptLocalization.Birthday_Cake_Wish_16
      }
    };
    int index = Random.Range(0, strArray.Length);
    this.wishResponse = strArray[index];
  }
}
