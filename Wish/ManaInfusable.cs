// Decompiled with JetBrains decompiler
// Type: Wish.ManaInfusable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ManaInfusable : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public GameObject nonInfusedObjects;
  public GameObject infusedObjects;
  protected bool infused;
  public UnityAction onInfuse;

  protected override void Awake()
  {
    base.Awake();
    this.infusedObjects.SetActive(false);
    this.nonInfusedObjects.SetActive(true);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.infused)
      return;
    if ((double) Player.Instance.Mana >= 5.0)
    {
      this.Infuse();
    }
    else
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("Requires 5 mana.");
    }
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
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>() { "Infuse" },
        canInteract = !this.infused
      };
    }
  }

  public void Infuse()
  {
    this.infused = true;
    Player.Instance.Infuse();
    Player.Instance.UseMana(5f);
    this.infusedObjects.SetActive(true);
    this.nonInfusedObjects.SetActive(false);
    Animator component = this.infusedObjects.GetComponent<Animator>();
    if ((bool) (Object) component)
      component.SetTrigger(nameof (Infuse));
    UnityAction onInfuse = this.onInfuse;
    if (onInfuse == null)
      return;
    onInfuse();
  }
}
