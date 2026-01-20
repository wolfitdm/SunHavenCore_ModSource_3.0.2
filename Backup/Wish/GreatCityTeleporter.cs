// Decompiled with JetBrains decompiler
// Type: Wish.GreatCityTeleporter
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GreatCityTeleporter : Entity, IInteractable
{
  [SerializeField]
  private Vector2 interactionOffset = new Vector2(1f, 0.0f);
  [Header("Location One")]
  public string locationOneLabel;
  public string keyLocationOneLabel;
  public ScenePortalSpot locationOnePortal;
  [Header("Location Two")]
  public string locationTwoLabel;
  public string keyLocationTwoLabel;
  public ScenePortalSpot locationTwoPortal;
  [Header("Progress")]
  public bool progressComplete;
  public Progress progressCheck;
  public GameObject checkProgress;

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
    string str = ScriptLocalization.Teleporter_GC_Destination;
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMageDistrict") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedDockDistrict"))
      str = ScriptLocalization.Teleporter_GC_Locked;
    Dictionary<int, Response> dictionary1 = new Dictionary<int, Response>();
    int num1 = 0;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMageDistrict"))
      dictionary1.Add(num1++, new Response()
      {
        responseText = (StringFunction) (() => LocalizeText.TranslateText(this.keyLocationOneLabel, this.locationOneLabel)),
        action = (UnityAction) (() => this.locationOnePortal.InteractWithPortal((UnityAction) (() =>
        {
          DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
          Player.Instance.facingDirection = Direction.South;
          this.EndInteract(0);
        })))
      });
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedDockDistrict"))
      dictionary1.Add(num1++, new Response()
      {
        responseText = (StringFunction) (() => LocalizeText.TranslateText(this.keyLocationTwoLabel, this.locationTwoLabel)),
        action = (UnityAction) (() => this.locationTwoPortal.InteractWithPortal((UnityAction) (() =>
        {
          DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
          Player.Instance.facingDirection = Direction.South;
          this.EndInteract(0);
        })))
      });
    Dictionary<int, Response> dictionary2 = dictionary1;
    int key = num1;
    int num2 = key + 1;
    dictionary2.Add(key, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.Quest_ConfrontingDynus_Option_04),
      action = (UnityAction) (() => this.EndInteract(0))
    });
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = dictionary1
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
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Teleporter_GC_Name
        }
      };
    }
  }
}
