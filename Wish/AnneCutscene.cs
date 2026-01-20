// Decompiled with JetBrains decompiler
// Type: Wish.AnneCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class AnneCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _anneEnterPath;
  [SerializeField]
  private List<PathDescription> _anneLeavePath;
  private NPCAI anneAi;

  public override void Complete()
  {
    base.Complete();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToAnne", true);
    DOVirtual.DelayedCall(3f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Inventory"))
        return;
      string text;
      if (!JoystickGlyphs.GetControllerGlyph("Inventory").Equals(""))
        text = $"{ScriptLocalization.Tooltips_Inventory_01}\n\n{ScriptLocalization.Tooltips_Inventory_03} <style=\"KeyPress\">'{{keybind}}'</style> {ScriptLocalization.Tooltips_Inventory_04}";
      else
        text = $"{ScriptLocalization.Tooltips_Inventory_01}\n\n{ScriptLocalization.Tooltips_Inventory_02}";
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Inventory, text, new List<(Transform, Vector3, Direction)>(), 18, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Inventory", true)));
    }));
  }

  protected override IEnumerator SceneRoutine()
  {
    AnneCutscene anneCutscene = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    Player.Instance.CameraController.ShakeCamera();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", false);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(anneCutscene._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    yield return (object) new WaitForSeconds(1.25f);
    anneCutscene.anneAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne");
    anneCutscene.anneAi.transform.position = (Vector3) anneCutscene._anneEnterPath[0].location;
    anneCutscene.anneAi.FacingDirection = Direction.North;
    // ISSUE: reference to a compiler-generated method
    anneCutscene.anneAi.SetFullPath(anneCutscene._anneEnterPath, new UnityAction(anneCutscene.\u003CSceneRoutine\u003Eb__5_1), 0.0f, true);
    yield return (object) anneCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(anneCutscene.anneAi.Bust, anneCutscene.anneAi.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "Knock knock! Look at you, up and at 'em already. You're really committed to this farming gig, huh? That's great, really great.[]Say, I can't help but notice that you don't have any tools. You can't have a farm without tools, right?[]Don't worry my friend, I happen to be Sun Haven's most distinguished merchant. I can get you all set up! What do you say?"
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "Okay!")
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "I guess so?")
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(anneCutscene.\u003CSceneRoutine\u003Eb__5_2);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) anneCutscene.WaitForContinue();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", true);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "That's the spirit! Here you go, one beginner's tool set."
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) anneCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, ignoreDialogueOnGoing: true);
    yield return (object) anneCutscene.WaitForContinue();
    if (GameManager.Owner)
      Player.Instance.AddMoneyAndRegisterSource(-200, 60101, 1, MoneySource.Exploration, showNotification: true);
    anneCutscene.anneAi.transform.position = (Vector3) anneCutscene._anneLeavePath[0].location;
    // ISSUE: reference to a compiler-generated method
    anneCutscene.anneAi.SetFullPath(anneCutscene._anneLeavePath, new UnityAction(anneCutscene.\u003CSceneRoutine\u003Eb__5_3), 0.0f, true);
    yield return (object) anneCutscene.WaitForContinue();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Anne");
    yield return (object) new WaitForSeconds(1.5f);
    anneCutscene.Complete();
  }
}
