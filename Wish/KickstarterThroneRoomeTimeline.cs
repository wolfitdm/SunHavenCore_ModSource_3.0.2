// Decompiled with JetBrains decompiler
// Type: Wish.KickstarterThroneRoomeTimeline
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class KickstarterThroneRoomeTimeline : MonoBehaviour
{
  public AIAnimationTester kingAnimations;

  private void Update()
  {
    if (PlayerInput.AllowInput && Input.GetKeyDown(KeyCode.Comma))
      this.kingAnimations.animations[2].Test();
    if (!PlayerInput.AllowInput || !Input.GetKeyDown(KeyCode.Period))
      return;
    this.kingAnimations.animations[3].Test();
  }
}
