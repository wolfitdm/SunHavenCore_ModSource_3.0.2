// Decompiled with JetBrains decompiler
// Type: OpenDoor
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
public class OpenDoor : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  [Header("Interaction")]
  public string interactionText = "Examine";
  public string keyInteractionText;
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  [SerializeField]
  private Animator anim;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.interactionText = LocalizeText.TranslateText(this.keyInteractionText, this.interactionText);
    this.anim.Play(nameof (OpenDoor));
    this.EndInteract(0);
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
          this.interacting ? "" : this.interactionText
        }
      };
    }
  }
}
