// Decompiled with JetBrains decompiler
// Type: Wish.DecorativeTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DecorativeTree : Entity
{
  protected override void Awake()
  {
    base.Awake();
    this.Graphics.GetComponent<MeshGenerator>().OnMeshGenerated += (UnityAction) (() =>
    {
      this.graphics.GetComponent<Renderer>().material.SetFloat("_xOffset", this.transform.position.x);
      this.graphics.GetComponent<Renderer>().material.SetFloat("_ZVal", this.transform.position.z);
    });
  }
}
