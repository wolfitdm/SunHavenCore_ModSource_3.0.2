// Decompiled with JetBrains decompiler
// Type: Wish.ApartmentElevator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ApartmentElevator : Entity, IInteractable, IInitializeOnSceneLoad
{
  [Header("Floor One")]
  public string floorOneLabel;
  public string keyFloorOneLabel;
  public ScenePortalSpot floorOnePortal;
  [Header("Floor Two")]
  public string floorTwoLabel;
  public string keyFloorTwoLabel;
  public ScenePortalSpot floorTwoPortal;
  [Header("Floor Three")]
  public string floorThreeLabel;
  public string keyFloorThreeLabel;
  public ScenePortalSpot floorThreePortal;
  [Header("Progress")]
  public bool progressComplete;
  public Progress progressCheck;
  public GameObject checkProgress;
  [SerializeField]
  private Animator elevatorMonster;
  public static bool elevatorUsed;

  public int Order => 100;

  public void Initialize()
  {
    if (!ApartmentElevator.elevatorUsed)
      return;
    this.elevatorMonster.Play("elevator_close");
    ApartmentElevator.elevatorUsed = false;
  }

  private void Update()
  {
    if ((Object) this.progressCheck != (Object) null)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progressCheck.progressID) || !((Object) this.checkProgress != (Object) null))
        return;
      this.checkProgress.SetActive(false);
      this.progressComplete = true;
    }
    else
      this.progressComplete = true;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if ((Object) this.elevatorMonster != (Object) null)
      this.elevatorMonster.Play("elevator_talking");
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "Which floor are you going to?"
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => LocalizeText.TranslateText(this.keyFloorOneLabel, this.floorOneLabel)),
            action = (UnityAction) (() =>
            {
              ApartmentElevator.elevatorUsed = true;
              this.elevatorMonster.Play("elevator_open");
              DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.floorOnePortal.InteractWithPortal((UnityAction) (() => Player.Instance.facingDirection = Direction.South))));
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => LocalizeText.TranslateText(this.keyFloorTwoLabel, this.floorTwoLabel)),
            action = (UnityAction) (() =>
            {
              ApartmentElevator.elevatorUsed = true;
              this.elevatorMonster.Play("elevator_open");
              DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.floorTwoPortal.InteractWithPortal((UnityAction) (() => Player.Instance.facingDirection = Direction.South))));
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => LocalizeText.TranslateText(this.keyFloorThreeLabel, this.floorThreeLabel)),
            action = (UnityAction) (() =>
            {
              ApartmentElevator.elevatorUsed = true;
              this.elevatorMonster.Play("elevator_open");
              DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.floorThreePortal.InteractWithPortal((UnityAction) (() => Player.Instance.facingDirection = Direction.South))));
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => "Nevermind"),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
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
        canInteract = this.progressComplete,
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(0.75f, -1f, -1f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Elevator" }
      };
    }
  }
}
