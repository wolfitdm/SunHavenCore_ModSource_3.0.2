// Decompiled with JetBrains decompiler
// Type: Wish.DecorationAnimations
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class DecorationAnimations : Decoration, IInteractable
{
  private bool interacting;
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private Animator decorationAnim;
  [SerializeField]
  private UnityEngine.AnimationClip animation;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.decorationAnim.Play(this.animation.name);
    DOVirtual.DelayedCall(this.animation.length, (TweenCallback) (() => this.EndInteract(0)));
  }

  public void EndInteract(int interactType) => this.interacting = false;

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public new InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(1f + (float) this.offset.x, (float) this.offset.y - 0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = true
      };
    }
  }
}
