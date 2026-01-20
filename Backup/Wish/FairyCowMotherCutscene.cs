// Decompiled with JetBrains decompiler
// Type: Wish.FairyCowMotherCutscene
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

public class FairyCowMotherCutscene : Cutscene
{
  private NPCAI fairyCowMother;
  [SerializeField]
  private PathDescription fairyCowMotherPath;
  [SerializeField]
  private PathDescription playerPath;
  [SerializeField]
  private PathDescription sparklePath;
  [SerializeField]
  private NPCAI fairyCowMotherPrefab;
  public GameObject fairySparkles;
  private string currentScene;
  private Vector2 currentPosition;
  [SerializeField]
  private AudioClip _SFX_Sparkle;

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    Player.Instance.Invincible = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    FairyCowMotherCutscene cowMotherCutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    UIHandler.Instance.CloseInventory();
    cowMotherCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    cowMotherCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(cowMotherCutscene.playerPath.location, "WishingWell", new UnityAction(cowMotherCutscene.\u003CSceneRoutine\u003Eb__10_0), onLoad: new UnityAction(cowMotherCutscene.\u003CSceneRoutine\u003Eb__10_1), fadeType: SceneFadeType.Fade);
    yield return (object) cowMotherCutscene.WaitForContinue();
    Player instance = Player.Instance;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = new Vector2(55.84f, 56.69f)
    });
    UnityAction onComplete = new UnityAction(((Cutscene) cowMotherCutscene).Continue);
    instance.SetFullPath(path, 2.1f, onComplete);
    yield return (object) cowMotherCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.FairyCowMother);
    yield return (object) new WaitForSeconds(1.25f);
    yield return (object) cowMotherCutscene.DialogueTreeNormal(ScriptLocalization.FairyCowMother_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FairyCowMother_O1A, (UnityAction) null),
      (ScriptLocalization.FairyCowMother_O1B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.FairyCowMother_D2,
      ScriptLocalization.FairyCowMother_D3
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
    yield return (object) cowMotherCutscene.DialogueSingleWithResponse(ScriptLocalization.FairyCowMother_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FairyCowMother_O4, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.FairyCowMother_D5
    }, true);
    cowMotherCutscene.fairyCowMother.animator.Play("FairyCowMother_CastSpell");
    yield return (object) new WaitForSeconds(2.5f);
    GameObject temp = Object.Instantiate<GameObject>(cowMotherCutscene.fairySparkles, (Vector3) cowMotherCutscene.sparklePath.location, Quaternion.identity);
    AudioManager.Instance.PlayAudio(cowMotherCutscene._SFX_Sparkle, 1f);
    yield return (object) new WaitForSeconds(3f);
    DestroyUtilities.DestroyDebug((Object) temp);
    yield return (object) cowMotherCutscene.DialogueTreeNormal(ScriptLocalization.FairyCowMother_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FairyCowMother_O6A, (UnityAction) null),
      (ScriptLocalization.FairyCowMother_O6B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.FairyCowMother_D7,
      ScriptLocalization.FairyCowMother_D8
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ThankYouForBlessing, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ThankYouForBlessing, (UnityAction) null)
      }
    }, false);
    yield return (object) cowMotherCutscene.DialogueSingleNoResponse(ScriptLocalization.FairyCowMother_D9, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(cowMotherCutscene.currentPosition, cowMotherCutscene.currentScene, new UnityAction(cowMotherCutscene.\u003CSceneRoutine\u003Eb__10_2), onLoad: (UnityAction) (() => { }), fadeType: SceneFadeType.Fade);
    yield return (object) cowMotherCutscene.WaitForContinue();
    cowMotherCutscene.Complete();
  }
}
