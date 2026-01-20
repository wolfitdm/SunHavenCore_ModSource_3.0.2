// Decompiled with JetBrains decompiler
// Type: Wish.WelcomeToSunHaven2ACutscene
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

public class WelcomeToSunHaven2ACutscene : Cutscene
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
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToAnne", true);
    DOVirtual.DelayedCall(2.25f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Inventory"))
        return;
      string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Inventory");
      string text;
      if (!controllerGlyph.Equals(""))
        text = $"{ScriptLocalization.Tooltips_Inventory_01}\n\n{ScriptLocalization.Tooltips_Inventory_03} <style=\"KeyPress\">'{controllerGlyph}'</style> {ScriptLocalization.Tooltips_Inventory_04}";
      else
        text = $"{ScriptLocalization.Tooltips_Inventory_01}\n\n{ScriptLocalization.Tooltips_Inventory_02}";
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Inventory, text, new List<(Transform, Vector3, Direction)>(), 18, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Inventory", true)));
    }));
    Player.Instance.QuestList.CompleteQuest("WelcomeToSunHaven1Quest");
    Player.Instance.QuestList.StartQuest("WelcomeToSunHaven3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    WelcomeToSunHaven2ACutscene sunHaven2Acutscene = this;
    UIHandler.Instance.HideAllUI(true);
    Player.Instance.CameraController.ShakeCamera();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", false);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(sunHaven2Acutscene._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    yield return (object) new WaitForSeconds(1.25f);
    sunHaven2Acutscene.anneAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne");
    sunHaven2Acutscene.anneAi.transform.position = (Vector3) sunHaven2Acutscene._anneEnterPath[0].location;
    sunHaven2Acutscene.anneAi.FacingDirection = Direction.North;
    sunHaven2Acutscene.anneAi.SetFullPath(sunHaven2Acutscene._anneEnterPath, (UnityAction) (() =>
    {
      this.anneAi.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) sunHaven2Acutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(sunHaven2Acutscene.anneAi.Bust, sunHaven2Acutscene.anneAi.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven2A_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O1A)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O1B)
        }
      }
    };
    UnityAction onComplete1 = (UnityAction) (() => this.Continue());
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) sunHaven2Acutscene.WaitForContinue();
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven2A_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O2A)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O2B)
        }
      }
    };
    UnityAction onComplete2 = (UnityAction) (() => this.Continue());
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) sunHaven2Acutscene.WaitForContinue();
    int response = 0;
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven2A_D3
    };
    dialogue3.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O3A),
          action = (UnityAction) (() => response = 0)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O3B),
          action = (UnityAction) (() => response = 1)
        }
      }
    };
    UnityAction onComplete3 = (UnityAction) (() => this.Continue());
    instance3.PushDialogue(dialogue3, onComplete3, false);
    yield return (object) sunHaven2Acutscene.WaitForContinue();
    int cost = 0;
    string str;
    if (response == 0)
    {
      str = ScriptLocalization.WelcomeToSunHaven2A_D4;
      cost = 250;
    }
    else
    {
      str = ScriptLocalization.WelcomeToSunHaven2A_D5;
      cost = 150;
    }
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>() { str };
    dialogue4.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O5A)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven2A_O5B)
        }
      }
    };
    UnityAction onComplete4 = (UnityAction) (() =>
    {
      Player.Instance.Inventory.AddItem(3000, 1, 0, true);
      Player.Instance.Inventory.AddItem(3200, 1, 0, true);
      Player.Instance.Inventory.AddItem(3500, 1, 0, true);
      Player.Instance.Inventory.AddItem(3300, 1, 0, true);
      Player.Instance.Inventory.AddItem(3100, 1, 0, true);
      Player.Instance.Inventory.AddItem(12000, 15, 0, true);
      this.Continue();
    });
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) sunHaven2Acutscene.WaitForContinue();
    Player.Instance.AddMoneyAndRegisterSource(-cost, 60101, 1, MoneySource.Exploration, showNotification: true);
    sunHaven2Acutscene.anneAi.transform.position = (Vector3) sunHaven2Acutscene._anneLeavePath[0].location;
    sunHaven2Acutscene.anneAi.SetFullPath(sunHaven2Acutscene._anneLeavePath, (UnityAction) (() =>
    {
      this.anneAi.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) sunHaven2Acutscene.WaitForContinue();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Anne");
    yield return (object) new WaitForSeconds(1.5f);
    sunHaven2Acutscene.Complete();
  }
}
