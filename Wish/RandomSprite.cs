// Decompiled with JetBrains decompiler
// Type: Wish.RandomSprite
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class RandomSprite : MonoBehaviour
{
  [SerializeField]
  private List<Sprite> sprites;

  private void Awake()
  {
    MeshGenerator componentInChildren = this.GetComponentInChildren<MeshGenerator>();
    if (!(bool) (Object) componentInChildren)
      return;
    componentInChildren.sprite = this.sprites[Random.Range(0, this.sprites.Count)];
    componentInChildren.SetDefault();
  }
}
