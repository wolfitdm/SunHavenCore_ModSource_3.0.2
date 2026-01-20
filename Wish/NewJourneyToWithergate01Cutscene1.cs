// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate01Cutscene1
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

public class NewJourneyToWithergate01Cutscene1 : Cutscene
{
  [SerializeField]
  private NPCAI _guard;
  [SerializeField]
  private List<PathDescription> _guardPath;
  [SerializeField]
  private GameObject _stopPlayer;

  public override void Initialize()
  {
    base.Initialize();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NorthPassOpened"))
      return;
    this._guard.transform.position = (Vector3) this._guardPath[1].location;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NorthPassOpened", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate01Cutscene1 withergate01Cutscene1 = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NorthForestGuard);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate1_D1
    };
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate1_O1A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate1_O1B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete = new UnityAction(((Cutscene) withergate01Cutscene1).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) withergate01Cutscene1.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    withergate01Cutscene1._guard.SetFullPath(withergate01Cutscene1._guardPath, new UnityAction(withergate01Cutscene1.\u003CSceneRoutine\u003Eb__5_0), 0.0f, true);
    yield return (object) withergate01Cutscene1.WaitForContinue();
    withergate01Cutscene1._stopPlayer.SetActive(false);
    withergate01Cutscene1.Complete();
  }
}
