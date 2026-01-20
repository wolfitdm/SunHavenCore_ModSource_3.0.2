// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.MouseAndControllerInputModule_InputModeEqualityComparer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using Wish;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class MouseAndControllerInputModule_InputModeEqualityComparer : 
  IEqualityComparer<MouseAndControllerInputModule.InputMode>
{
  public bool Equals(
    MouseAndControllerInputModule.InputMode x,
    MouseAndControllerInputModule.InputMode y)
  {
    return x == y;
  }

  public int GetHashCode(MouseAndControllerInputModule.InputMode x) => (int) x;
}
