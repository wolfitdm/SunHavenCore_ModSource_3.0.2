// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BossWeedController : MonoBehaviour
{
  public static BossWeedController Instance;
  public Animator anim;
  [SerializeField]
  private ParticleSystem dandelionCannon;
  public BossWeedMorningCutscene MorningCutscene;

  private void Awake() => BossWeedController.Instance = this;

  private void Start()
  {
  }

  private void SprayDandelions() => this.dandelionCannon.Play();

  public void AskToPlayAlone()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHasHelp", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilSoloJumpCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHelpJumpCutscene", false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.BossWeedIntro_D08
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LeadTheWay),
            action = (UnityAction) (() => this.TeleportToWeedBoss())
          }
        }
      }
    }, (UnityAction) (() => { }), ignoreDialogueOnGoing: true);
  }

  public void TeleportToWeedBoss()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(102.9583f, 99.054f, 0.0f), "WeedBoss", onFade: (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      Player.Instance.playerGraphics.SetActive(true);
    }));
  }

  public void AskToRecruitHelp()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilSoloJumpCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHelpJumpCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelpCutscene", false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Weedil_D2
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_Weedil_O2),
            action = (UnityAction) (() =>
            {
              SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", true);
              Player.Instance.QuestList.StartQuest("ANeighborsAid1Quest");
            })
          }
        }
      }
    }, (UnityAction) (() => { }), ignoreDialogueOnGoing: true);
  }

  public void TeleportToWeedBakery()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(202.5f, 266.9328f, 0.0f), "WheatField", onFade: (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
  }
}
