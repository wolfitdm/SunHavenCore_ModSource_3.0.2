// Decompiled with JetBrains decompiler
// Type: Wish.Stove
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class Stove : Decoration
{
  private Animator _animator;

  protected override void Awake()
  {
    base.Awake();
    this._animator = this.GetComponent<Animator>();
  }

  protected virtual void Update()
  {
    if (Input.GetKeyDown(KeyCode.Q))
      this._animator.SetInteger("Animation", 0);
    if (Input.GetKeyDown(KeyCode.E))
      this._animator.SetInteger("Animation", 1);
    if (!Input.GetKeyDown(KeyCode.R))
      return;
    this._animator.SetInteger("Animation", 2);
    this._animator.SetTrigger("Finished");
  }
}
