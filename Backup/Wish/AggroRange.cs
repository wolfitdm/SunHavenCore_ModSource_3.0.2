// Decompiled with JetBrains decompiler
// Type: Wish.AggroRange
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class AggroRange : MonoBehaviour
{
  public UnityAction<IAggroGenerator> OnAggroStart;
  public UnityAction<IAggroGenerator> OnAggroEnd;

  public IAggroGenerator Target { get; private set; }

  private void OnEnable()
  {
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    if (this.Target != null)
      return;
    IAggroGenerator component = collider.GetComponent<IAggroGenerator>();
    if (component == null)
      return;
    this.Target = component;
    UnityAction<IAggroGenerator> onAggroStart = this.OnAggroStart;
    if (onAggroStart == null)
      return;
    onAggroStart(this.Target);
  }

  private void OnTriggerExit2D(Collider2D collider)
  {
    if (collider.GetComponent<IAggroGenerator>() != this.Target)
      return;
    UnityAction<IAggroGenerator> onAggroEnd = this.OnAggroEnd;
    if (onAggroEnd != null)
      onAggroEnd(this.Target);
    this.Target = (IAggroGenerator) null;
  }
}
