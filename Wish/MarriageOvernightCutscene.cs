// Decompiled with JetBrains decompiler
// Type: Wish.MarriageOvernightCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MarriageOvernightCutscene : Cutscene
{
  private NPCAI spouseRNPC;
  [SerializeField]
  private string spouseName;
  [SerializeField]
  private Bed spouseBed;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;
  [Header("RNPCOneLiners")]
  [SerializeField]
  private GoodnightMessages[] goodnightMessages;

  public override void Complete()
  {
    this.ExitCutscene();
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
    Player.Instance.RequestSleep(this.spouseBed, true, this, true);
  }

  private string PickOneLiner()
  {
    int index = Random.Range(0, this.goodnightMessages.Length);
    return LocalizeText.TranslateText(this.goodnightMessages[index].KeyGoodnightMsgs, this.goodnightMessages[index].GoodnightMsgs);
  }

  protected override IEnumerator SceneRoutine()
  {
    MarriageOvernightCutscene overnightCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 80f);
    yield return (object) new WaitForSeconds(0.25f);
    overnightCutscene.PickOneLiner();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(overnightCutscene.\u003CSceneRoutine\u003Eb__10_0), new UnityAction(((Cutscene) overnightCutscene).Continue));
    yield return (object) overnightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(overnightCutscene.spouseRNPC.Bust, overnightCutscene.spouseRNPC._bustOffset, overnightCutscene.spouseRNPC.NPCName);
    yield return (object) overnightCutscene.DialogueSingle(overnightCutscene.PickOneLiner(), new List<(string, UnityAction)>()
    {
      ("Goodnight, dear.", (UnityAction) null),
      ("Goodnight.", (UnityAction) null)
    }, false);
    overnightCutscene.spouseRNPC.SetAnimationStatePermanent(7, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.Emote((byte) 5);
    yield return (object) new WaitForSeconds(0.5f);
    overnightCutscene.spouseRNPC.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(overnightCutscene.\u003CSceneRoutine\u003Eb__10_1), new UnityAction(((Cutscene) overnightCutscene).Continue));
    yield return (object) overnightCutscene.WaitForContinue();
    overnightCutscene.Complete();
  }
}
