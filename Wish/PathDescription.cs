// Decompiled with JetBrains decompiler
// Type: Wish.PathDescription
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[Serializable]
public class PathDescription : ICloneable
{
  public Vector2 location;
  public bool teleport;
  [SerializeField]
  [HideInInspector]
  public string sceneToLoadString;
  public UnityAction action;

  public object Clone()
  {
    return (object) new PathDescription()
    {
      location = this.location,
      action = this.action,
      sceneToLoadString = this.sceneToLoadString
    };
  }
}
