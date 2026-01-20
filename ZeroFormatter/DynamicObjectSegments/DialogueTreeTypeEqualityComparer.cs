// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.DialogueTreeTypeEqualityComparer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments;

public class DialogueTreeTypeEqualityComparer : IEqualityComparer<DialogueTreeType>
{
  public bool Equals(DialogueTreeType x, DialogueTreeType y) => x == y;

  public int GetHashCode(DialogueTreeType x) => (int) x;
}
