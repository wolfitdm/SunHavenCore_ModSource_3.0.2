// Decompiled with JetBrains decompiler
// Type: SunHaven.Rendering.LightMinimumDataItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace SunHaven.Rendering;

[Serializable]
public class LightMinimumDataItem
{
  [SerializeField]
  public Vector3 position = Vector3.zero;
  [SerializeField]
  public float range = 5f;
  [SerializeField]
  public Color color = Color.white;
  [SerializeField]
  public float intensity = 0.5f;
}
