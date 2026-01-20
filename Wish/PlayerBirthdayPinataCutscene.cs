// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdayPinataCutscene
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

public class PlayerBirthdayPinataCutscene : Cutscene
{
  [SerializeField]
  private GameObject birthdayPinata;

  public override void Complete() => PlayerBirthdayController.Instance.StartGame();

  protected override IEnumerator SceneRoutine()
  {
    PlayerBirthdayPinataCutscene birthdayPinataCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, (UnityAction) (() =>
    {
      this.birthdayPinata.SetActive(true);
      PlayerBirthdayController.Instance.npcsPreCakeGO.SetActive(false);
      PlayerBirthdayController.Instance.npcsDuringPinataGO.SetActive(true);
      Player.Instance.transform.position = new Vector3(271.38f, 327.2938f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
    }), (UnityAction) (() => this.Continue()));
    yield return (object) birthdayPinataCutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) birthdayPinataCutscene.DialogueSingle(ScriptLocalization.Birthday_Pinata_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Birthday_Pinata_O1A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Birthday_Pinata_O1B, (UnityAction) (() => response = 2))
    }, false);
    string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Interact");
    if (response == 1)
      yield return (object) birthdayPinataCutscene.DialogueSingle($"{ScriptLocalization.Birthday_Pinata_D3A} <Style=\"KeyPress\">{controllerGlyph}</style> {ScriptLocalization.Birthday_Pinata_D3B}", new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Birthday_Pinata_O2, (UnityAction) null)
      }, true);
    else if (response == 2)
      yield return (object) birthdayPinataCutscene.DialogueSingle($"{ScriptLocalization.Birthday_Pinata_D2A} <Style=\"KeyPress\">{controllerGlyph}</style> {ScriptLocalization.Birthday_Pinata_D2B}", new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Birthday_Pinata_O2, (UnityAction) null)
      }, true);
    birthdayPinataCutscene.Complete();
  }
}
