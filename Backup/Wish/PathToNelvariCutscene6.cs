// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene6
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

public class PathToNelvariCutscene6 : Cutscene
{
  [SerializeField]
  protected GameObject barrier;
  [SerializeField]
  protected GameObject plant;
  private NPCAI lucia;

  private void OnEnable()
  {
    this.barrier.SetActive(false);
    this.plant.SetActive(false);
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.lucia)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
  }

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene6 nelvariCutscene6 = this;
    Cutscene.WithinMultipartCutscene = true;
    nelvariCutscene6.barrier.SetActive(true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene6).Continue));
    yield return (object) nelvariCutscene6.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(59.33334f, 82.08331f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    nelvariCutscene6.plant.SetActive(true);
    nelvariCutscene6.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(55.75f, 82.08331f, 0.0f));
    nelvariCutscene6.lucia.FacingDirection = Direction.East;
    nelvariCutscene6.lucia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.PathToNelvari6_D01
      }
    });
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene6.lucia);
    yield return (object) nelvariCutscene6.DialogueSingleWithResponse(ScriptLocalization.PathToNelvari6_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari6_O02A, (UnityAction) null),
      (ScriptLocalization.LetsDoIt, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.PathToNelvari6_D03,
      ScriptLocalization.PathToNelvari6_D04
    }, false);
    yield return (object) nelvariCutscene6.DialogueSingle(ScriptLocalization.PathToNelvari6_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.IUnderstand, (UnityAction) null),
      (ScriptLocalization.PathToNelvari6_O05B, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) nelvariCutscene6.DialogueTreeNormal(ScriptLocalization.PathToNelvari6_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari6_O06A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari6_O06B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.PathToNelvari6_D07,
      ScriptLocalization.PathToNelvari6_D08
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PathToNelvari6_O08A, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PathToNelvari6_O08B, (UnityAction) null)
      }
    }, false);
    yield return (object) nelvariCutscene6.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari6_D09, false);
    yield return (object) nelvariCutscene6.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari6_D10, true);
    nelvariCutscene6.Complete();
  }
}
