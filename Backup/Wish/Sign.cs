// Decompiled with JetBrains decompiler
// Type: Wish.Sign
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Sign : Entity, IInteractable
{
  [SerializeField]
  private GameObject chatBubble;
  private Tween enableTween;
  private Tween disableTween;
  private Tween enlargeTween;

  protected override void Awake()
  {
    base.Awake();
    this.chatBubble.SetActive(false);
  }

  public void Interact(int interactType)
  {
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
    if (this.enableTween != null)
      return;
    this.chatBubble.gameObject.SetActive(false);
    this.enableTween = DOVirtual.DelayedCall(0.25f, new TweenCallback(this.EnableChatBubble));
    Tween disableTween = this.disableTween;
    if (disableTween != null)
      disableTween.Kill();
    this.disableTween = (Tween) null;
  }

  public void UnTarget()
  {
    Tween enableTween = this.enableTween;
    if (enableTween != null)
      enableTween.Kill();
    this.enableTween = (Tween) null;
    if (this.enlargeTween != null && this.enlargeTween.IsActive())
      this.enlargeTween.onComplete += (TweenCallback) (() => this.DisableChatBubble());
    else
      this.DisableChatBubble();
  }

  public virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position,
        interactionText = new List<string>() { "" }
      };
    }
  }

  private void EnableChatBubble()
  {
    this.chatBubble.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
    this.enlargeTween = (Tween) this.chatBubble.transform.DOScale(Vector3.one, 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
    this.chatBubble.gameObject.SetActive(true);
  }

  private void DisableChatBubble()
  {
    if (this.disableTween != null)
      return;
    this.disableTween = (Tween) this.chatBubble.transform.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.25f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.chatBubble.gameObject.SetActive(false)));
  }
}
