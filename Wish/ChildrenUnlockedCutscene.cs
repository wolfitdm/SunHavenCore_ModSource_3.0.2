// Decompiled with JetBrains decompiler
// Type: Wish.ChildrenUnlockedCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ChildrenUnlockedCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private HouseChildrenRooms houseChildrenRooms;
  [SerializeField]
  private AnimalNamingCanvas babyNamingCanvas;
  [SerializeField]
  private AnimalNamingCanvas parentNamingCanvas;
  [SerializeField]
  private TextMeshProUGUI babyTextMeshProUGUI;
  [SerializeField]
  private TextMeshProUGUI parentTextMeshProUGUI;

  public new void Update()
  {
    if (this.babyNamingCanvas.inputName.text.IsNullOrWhitespace())
    {
      this.babyNamingCanvas.RenameButton.interactable = false;
      this.babyTextMeshProUGUI.color = Color.gray;
    }
    else
    {
      this.babyNamingCanvas.RenameButton.interactable = true;
      this.babyTextMeshProUGUI.color = Color.white;
    }
    if (this.parentNamingCanvas.inputName.text.IsNullOrWhitespace())
    {
      this.parentNamingCanvas.RenameButton.interactable = false;
      this.parentTextMeshProUGUI.color = Color.gray;
    }
    else
    {
      this.parentNamingCanvas.RenameButton.interactable = true;
      this.parentTextMeshProUGUI.color = Color.white;
    }
  }

  public override void Initialize()
  {
    base.Initialize();
    this.babyNamingCanvas.RenameButton.onClick.AddListener(new UnityAction(this.CloseBabyNamingCanvas));
    this.parentNamingCanvas.RenameButton.onClick.AddListener(new UnityAction(this.CloseParentNamingCanvas));
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReadyKidsCutscene") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (ChildrenUnlockedCutscene)))
      return;
    this.Begin();
  }

  public override void Complete()
  {
    this.ExitCutscene();
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ChildrenUnlockedCutscene unlockedCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(unlockedCutscene.\u003CSceneRoutine\u003Eb__9_0), new UnityAction(((Cutscene) unlockedCutscene).Continue));
    yield return (object) unlockedCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) unlockedCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenUnlocked_D, false);
    yield return (object) unlockedCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenUnlocked_D1, true);
    PlayerInput.DisableInput("kidnaming");
    UIHandler.Instance.OpenUI(unlockedCutscene.babyNamingCanvas.nameCanvas, unlockedCutscene.babyNamingCanvas.nameCanvas.transform.parent);
    unlockedCutscene.babyNamingCanvas.nameCanvas.transform.GetChild(0).DOUIOpen();
    PlayerInput.AddDisableButton("kidnamingbutton", Button.Use2);
    yield return (object) unlockedCutscene.WaitForContinue();
    yield return (object) unlockedCutscene.DialogueSingle(ScriptLocalization.ChildrenUnlocked_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Hmm, (UnityAction) null)
    }, false);
    PlayerInput.DisableInput("parentnaming");
    UIHandler.Instance.OpenUI(unlockedCutscene.parentNamingCanvas.nameCanvas, unlockedCutscene.parentNamingCanvas.nameCanvas.transform.parent);
    unlockedCutscene.parentNamingCanvas.nameCanvas.transform.GetChild(0).DOUIOpen();
    PlayerInput.AddDisableButton("parentnamingbutton", Button.Use2);
    yield return (object) unlockedCutscene.WaitForContinue();
    yield return (object) unlockedCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenUnlocked_D3, false);
    yield return (object) unlockedCutscene.DialogueSingle(ScriptLocalization.ChildrenUnlocked_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ChildrenUnlocked_O4A, (UnityAction) null),
      (ScriptLocalization.ChildrenUnlocked_O4B, (UnityAction) null)
    }, false);
    yield return (object) unlockedCutscene.DialogueSingleNoResponse(ScriptLocalization.ChildrenUnlocked_D5, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(unlockedCutscene.\u003CSceneRoutine\u003Eb__9_1), new UnityAction(((Cutscene) unlockedCutscene).Continue));
    yield return (object) unlockedCutscene.WaitForContinue();
    unlockedCutscene.Complete();
  }

  public void CloseBabyNamingCanvas()
  {
    UIHandler.Instance.CloseExternalUI(this.babyNamingCanvas.nameCanvas);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("PlayerKidName", this.babyNamingCanvas.inputName.text);
    PlayerInput.EnableInput("kidnaming");
    PlayerInput.RemoveDisableButton("kidnamingbutton", Button.Use2);
    this.Continue();
  }

  public void CloseParentNamingCanvas()
  {
    UIHandler.Instance.CloseExternalUI(this.parentNamingCanvas.nameCanvas);
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("ParentName", this.parentNamingCanvas.inputName.text);
    PlayerInput.EnableInput("parentnaming");
    PlayerInput.RemoveDisableButton("parentnamingbutton", Button.Use2);
    this.Continue();
  }
}
