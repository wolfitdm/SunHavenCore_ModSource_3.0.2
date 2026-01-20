// Decompiled with JetBrains decompiler
// Type: Wish.JumpSpot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class JumpSpot : MonoBehaviour
{
  public static GameObject currentPlatform;
  public bool setToPlatform;
  private Player player;
  public bool isPlatform;

  public void Update()
  {
    if (!this.setToPlatform || !((Object) this.player != (Object) null))
      return;
    this.player.SetJumpZoneSpot(this.transform);
  }

  protected void OnTriggerEnter2D(Collider2D col)
  {
    this.CancelInvoke("ResetToPlatform");
    this.player = col.GetComponent<Player>();
    if (!(bool) (Object) this.player || !this.player.IsOwner)
      return;
    if (this.isPlatform)
    {
      JumpSpot.currentPlatform = this.gameObject;
      this.player.SetJumpZoneSpot(this.transform);
      this.setToPlatform = true;
    }
    else
    {
      this.player.SetJumpZoneSpot(this.transform);
      this.setToPlatform = false;
    }
  }

  protected void OnTriggerExit2D(Collider2D col) => this.Invoke("ResetToPlatform", 2f);

  private void ResetToPlatform() => this.setToPlatform = false;
}
