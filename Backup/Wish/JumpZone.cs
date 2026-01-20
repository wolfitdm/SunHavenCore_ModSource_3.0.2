// Decompiled with JetBrains decompiler
// Type: Wish.JumpZone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class JumpZone : MonoBehaviour
{
  [SerializeField]
  private bool fullMap;

  private void LateUpdate()
  {
    if (!this.fullMap)
      return;
    Player.Instance.InJumpZone = true;
    Player.Instance.SetJumpZone(this.transform.position.z);
  }

  protected void OnTriggerEnter2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    component.InJumpZone = true;
    component.SetJumpZone(this.transform.position.z);
  }

  protected void OnTriggerExit2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    component.InJumpZone = false;
  }
}
