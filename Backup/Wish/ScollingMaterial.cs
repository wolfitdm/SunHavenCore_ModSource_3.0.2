// Decompiled with JetBrains decompiler
// Type: Wish.ScollingMaterial
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ScollingMaterial : MonoBehaviour
{
  public float scrollRate = 1f;
  [SerializeField]
  private MeshRenderer rend;

  private void Update()
  {
    this.rend.material.mainTextureOffset = new Vector2(Player.Instance.transform.position.x * this.scrollRate, Player.Instance.transform.position.y * this.scrollRate);
  }
}
