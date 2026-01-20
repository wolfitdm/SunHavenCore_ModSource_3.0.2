// Decompiled with JetBrains decompiler
// Type: Wish.BarracksIntro2_Middle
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

public class BarracksIntro2_Middle : Cutscene
{
  [SerializeField]
  private List<PathDescription> nathanielPath;
  [SerializeField]
  private GameObject barrier;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BarracksIntro2_Middle barracksIntro2Middle = this;
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(3);
    barracksIntro2Middle.barrier.SetActive(true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) barracksIntro2Middle).Continue));
    yield return (object) barracksIntro2Middle.WaitForContinue();
    NPCAI npcai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", (Vector3) barracksIntro2Middle.nathanielPath[0].location);
    npcai.FacingDirection = Direction.South;
    npcai.canInteract = true;
    npcai.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.BarracksIntro2_D2
      }
    });
    Player.Instance.SetPosition((Vector3) (barracksIntro2Middle.nathanielPath[0].location + new Vector2(0.0f, -2f)));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.BarracksIntro2_D1
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(barracksIntro2Middle.\u003CSceneRoutine\u003Eb__3_0);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) barracksIntro2Middle.WaitForContinue();
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("HitDummyAirborne", 0);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HitDummy3Times", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HitDummy3TimesAirborne", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HitDummy5TimesCrossbow", false);
    SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.BarracksIntro2_D2, 4);
    barracksIntro2Middle.Complete();
  }
}
