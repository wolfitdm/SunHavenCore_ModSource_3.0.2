// Decompiled with JetBrains decompiler
// Type: Wish.DragonRiddleStatue
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DragonRiddleStatue : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private bool isElios;
  [Header("Graphics")]
  [SerializeField]
  private MeshGenerator mGen;
  [SerializeField]
  private Sprite[] dragonSprites;
  [Header("Direction")]
  [SerializeField]
  private Direction directionNeeded;
  private Direction directionSet;
  private int action;
  private bool hasTurned;

  public int Order => 100;

  public void Initialize()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      return;
    switch (this.directionNeeded)
    {
      case Direction.North:
        this.mGen.sprite = this.dragonSprites[0];
        break;
      case Direction.South:
        this.mGen.sprite = this.dragonSprites[3];
        break;
      case Direction.East:
        this.mGen.sprite = this.dragonSprites[1];
        break;
      case Direction.West:
        this.mGen.sprite = this.dragonSprites[2];
        break;
    }
    this.mGen.GenerateMesh();
    this.hasTurned = true;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueSH") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueNV") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueWG"))
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.Riddle_DragonStatue_D5
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      string lastMsg = "";
      lastMsg = this.hasTurned ? ScriptLocalization.Riddle_DragonStatue_D4 : ScriptLocalization.Riddle_DragonStatue_D3;
      string str = !this.isElios ? ScriptLocalization.Riddle_DragonStatue_D6 : ScriptLocalization.Riddle_DragonStatue_D5;
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>() { str };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_R1),
            action = (UnityAction) (() =>
            {
              this.action = 1;
              this.InteractionAction();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_R2),
            action = (UnityAction) (() =>
            {
              this.action = 2;
              this.InteractionAction();
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Riddle_DragonStatue_R3),
            action = (UnityAction) (() =>
            {
              this.action = 3;
              this.InteractionAction();
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => lastMsg),
            action = (UnityAction) (() =>
            {
              this.action = 4;
              if (!this.hasTurned)
                return;
              this.InteractionAction();
            })
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public virtual void InteractionAction()
  {
    switch (this.action)
    {
      case 1:
        this.directionSet = Direction.North;
        this.mGen.sprite = this.dragonSprites[0];
        break;
      case 2:
        this.directionSet = Direction.East;
        this.mGen.sprite = this.dragonSprites[1];
        break;
      case 3:
        this.directionSet = Direction.West;
        this.mGen.sprite = this.dragonSprites[2];
        break;
      case 4:
        this.directionSet = Direction.South;
        this.mGen.sprite = this.dragonSprites[3];
        break;
    }
    this.hasTurned = true;
    this.mGen.GenerateMesh();
    if (this.directionNeeded == this.directionSet)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueSH") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueNV") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueWG"))
      return;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Riddle_DragonStatue_D7
      }
    });
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.graphics.position + new Vector3(1.25f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = true
      };
    }
  }
}
