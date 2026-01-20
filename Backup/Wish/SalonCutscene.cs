// Decompiled with JetBrains decompiler
// Type: Wish.SalonCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SalonCutscene : Cutscene
{
  [SerializeField]
  private Sprite[] raceAbilities;
  private NPCAI billie;
  private bool saved;

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    UIHandler.Instance.ShowAllUI();
    Player.Instance?.PlayerInventory.ResetHatAndBackVisiblity();
    Player.Instance.SetPosition((Vector3) new Vector2(57.16667f, 57.86837f));
    Object.FindObjectOfType<AssignCorrectPlayerImage>().UnassignCC();
    this.billie.CloseUI();
    if ((bool) (Object) this.billie)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.billie);
    SingletonBehaviour<NPCManager>.Instance.GetNPC("Billie").EndInteract(0);
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.billie)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.billie);
  }

  protected override IEnumerator SceneRoutine()
  {
    SalonCutscene salonCutscene = this;
    salonCutscene.saved = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) salonCutscene).Continue));
    yield return (object) salonCutscene.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(57.16667f, 59.86837f));
    Player.Instance.facingDirection = Direction.South;
    salonCutscene.billie = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Billie", new Vector3(55f, 59.86837f, 0.0f));
    salonCutscene.billie.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1f);
    bool answer;
    do
    {
      Object.FindObjectOfType<AssignCorrectPlayerImage>().AssignCC();
      UIHandler.Instance.EnableCamera();
      if (!salonCutscene.saved)
      {
        NewCharacterCreator.SaveCharacter();
        salonCutscene.saved = true;
      }
      Player.Instance.PlayerInventory.SetHatAndBackHiddenTemporarily();
      Player.Instance.facingDirection = Direction.South;
      salonCutscene.billie.OpenUI();
      SingletonBehaviour<NewCharacterCreator>.Instance.OpenCustomization();
      SingletonBehaviour<NewCharacterCreator>.Instance.SetRace((Race) GameSave.CurrentCharacter.race);
      RacePreview objectOfType = Object.FindObjectOfType<RacePreview>();
      Image image = SingletonBehaviour<NewCharacterCreator>.Instance.raceItemIcon.GetImage();
      switch (GameSave.CurrentCharacter.race)
      {
        case 0:
          objectOfType.SetImage(0);
          image.sprite = salonCutscene.raceAbilities[0];
          break;
        case 1:
          objectOfType.SetImage(1);
          image.sprite = salonCutscene.raceAbilities[1];
          break;
        case 2:
          objectOfType.SetImage(4);
          image.sprite = salonCutscene.raceAbilities[4];
          break;
        case 3:
          objectOfType.SetImage(6);
          image.sprite = salonCutscene.raceAbilities[6];
          break;
        case 4:
          objectOfType.SetImage(5);
          image.sprite = salonCutscene.raceAbilities[5];
          break;
        case 5:
          objectOfType.SetImage(3);
          image.sprite = salonCutscene.raceAbilities[3];
          break;
        case 6:
          objectOfType.SetImage(2);
          image.sprite = salonCutscene.raceAbilities[2];
          break;
      }
      SingletonBehaviour<NewCharacterCreator>.Instance.onCompleteCharacter += new UnityAction(((Cutscene) salonCutscene).Continue);
      yield return (object) salonCutscene.WaitForContinue();
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Billie);
      answer = false;
      yield return (object) salonCutscene.DialogueSingle(ScriptLocalization.Salon_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Salon_O1A, (UnityAction) (() => answer = true)),
        (ScriptLocalization.Salon_O1B, (UnityAction) (() => answer = false)),
        (ScriptLocalization.Salon_O1C, (UnityAction) (() =>
        {
          answer = true;
          SingletonBehaviour<NewCharacterCreator>.Instance.ResetCharacter();
        }))
      }, true);
    }
    while (!answer);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) salonCutscene).Continue));
    yield return (object) salonCutscene.WaitForContinue();
    salonCutscene.Complete();
  }
}
