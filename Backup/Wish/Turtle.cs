// Decompiled with JetBrains decompiler
// Type: Wish.Turtle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Turtle : Entity, IInitializeOnSceneLoad, IInteractable
{
  [SerializeField]
  private ProgressCheck progress;
  [SerializeField]
  private Animator animator;

  public void Initialize()
  {
    this.GetComponent<Collider2D>().enabled = true;
    this.gameObject.SetActive(this.progress.IsComplete());
  }

  public int Order => 1001;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.animator.Play(Animator.StringToHash("Base Layer.Flip"), 0);
    this.progress.SetIncomplete();
    this.GetComponent<Collider2D>().enabled = false;
    this.WalkAway();
  }

  private void WalkAway()
  {
    this.transform.DOBlendableLocalMoveBy(new Vector3(3f, 0.0f, 0.0f), 3f).SetEase<Tweener>(Ease.Linear).SetDelay<Tweener>(6.75f).OnStart<Tweener>((TweenCallback) (() => Pickup.Spawn(this.transform.position, 1003, pickupTime: 0.75f)));
    DOVirtual.DelayedCall(7.08333349f, (TweenCallback) (() => this.FadeOut(this.graphics.GetComponent<Renderer>(), 2.66666675f)));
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
        interactionPoint = this.transform.position + new Vector3(0.5f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          nameof (Turtle)
        }
      };
    }
  }

  public void SetActive()
  {
    this.progress.SetComplete();
    this.Initialize();
  }
}
