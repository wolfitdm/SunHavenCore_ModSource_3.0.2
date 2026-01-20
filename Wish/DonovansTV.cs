// Decompiled with JetBrains decompiler
// Type: Wish.DonovansTV
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class DonovansTV : Entity, IInteractable
{
  [SerializeField]
  private Animator anim;
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  public string interactionTextKey;
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  private int channel;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.InteractionAction();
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
          LocalizeText.TranslateText(this.interactionTextKey, this.interactionText)
        }
      };
    }
  }

  public void InteractionAction()
  {
    ++this.channel;
    if (this.channel == 1)
      this.anim.Play("Donovans_TV_02");
    if (this.channel == 2)
      this.anim.Play("Donovans_TV_03");
    if (this.channel == 3)
      this.anim.Play("Donovans_TV_Static");
    if (this.channel == 4)
      this.anim.Play("Donovans_TV_Off");
    if (this.channel == 5)
    {
      this.anim.Play("Donovans_TV_On");
      this.channel = 0;
    }
    this.interacting = false;
  }
}
