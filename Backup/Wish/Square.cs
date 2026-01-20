// Decompiled with JetBrains decompiler
// Type: Wish.Square
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class Square
{
  [Space]
  public Vector3 BotLeft;
  [Space]
  public Vector3 BotRight;
  [Space]
  public Vector3 TopLeft;
  [Space]
  public Vector3 TopRight;
  [HideInInspector]
  public bool editing;
  [HideInInspector]
  public Color color;

  public Square()
  {
    this.editing = true;
    this.Edit();
  }

  private void Edit() => this.editing = !this.editing;

  public void GenerateRandomColor()
  {
    this.color = UnityEngine.Random.ColorHSV(0.0f, 1f, 0.65f, 1f, 0.65f, 1f, 1f, 1f);
  }

  private Color GetColor() => !this.editing ? Color.white : this.color;
}
