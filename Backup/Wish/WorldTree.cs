// Decompiled with JetBrains decompiler
// Type: Wish.WorldTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(100000)]
public class WorldTree : Entity
{
  [SerializeField]
  private Transform restartSpot;
  [SerializeField]
  private LayerMask worldTreeLayerMask;

  private void Update()
  {
    Vector2 position = (Vector2) Player.Instance.transform.position;
    RaycastHit hitInfo;
    if (Physics.BoxCast(new Vector3(position.x, position.y, -100f), Vector3.one / 100f, Vector3.forward, out hitInfo, Quaternion.identity, 200f, (int) this.worldTreeLayerMask))
    {
      float z = hitInfo.point.z;
      if ((double) Player.Instance.Graphics.position.z >= (double) z - 0.40000000596046448)
      {
        Player.Instance.transform.position -= new Vector3(0.0f, 4f * Time.deltaTime, 0.0f);
        PlayerInput.AddDisableButton(this.name, Button.Jump);
      }
      else
        PlayerInput.RemoveDisableButton(this.name, Button.Jump);
    }
    else
      PlayerInput.RemoveDisableButton(this.name, Button.Jump);
  }
}
