// Decompiled with JetBrains decompiler
// Type: Wish.InspectToyFlashlight
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class InspectToyFlashlight : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  [SerializeField]
  private GameObject lightOn;
  [SerializeField]
  private GameObject lightOff;
  private bool lightToggle;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.lightToggle = !this.lightToggle;
    this.InteractionAction();
    this.EndInteract(0);
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    this.interacting = false;
    this.EndInteractionAction();
  }

  public virtual void InteractionAction()
  {
  }

  public virtual void EndInteractionAction()
  {
    if (this.lightToggle)
    {
      this.lightOff.SetActive(false);
      this.lightOn.SetActive(true);
      this.interactionText = "Turn Off";
    }
    else
    {
      this.lightOff.SetActive(true);
      this.lightOn.SetActive(false);
      this.interactionText = "Turn On";
    }
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = (bool) (Object) this.inspectionPoint ? this.inspectionPoint.transform : this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          this.interactionText
        }
      };
    }
  }
}
