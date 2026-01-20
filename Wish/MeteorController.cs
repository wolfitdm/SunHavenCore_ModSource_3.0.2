// Decompiled with JetBrains decompiler
// Type: Wish.MeteorController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class MeteorController : MonoBehaviour
{
  private Rigidbody2D rb;
  public float speed;
  public float horizontalDir;
  public float verticalDir;
  private Vector2 velocity;

  private void Start()
  {
    this.velocity = new Vector2(this.horizontalDir * this.speed, this.verticalDir * this.speed);
    this.rb = this.GetComponent<Rigidbody2D>();
    this.rb.velocity = this.velocity;
    DOVirtual.DelayedCall(2f, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)), false);
  }

  private void Update()
  {
  }
}
