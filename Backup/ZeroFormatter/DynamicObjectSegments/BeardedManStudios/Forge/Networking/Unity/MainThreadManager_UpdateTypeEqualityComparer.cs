// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.BeardedManStudios.Forge.Networking.Unity.MainThreadManager_UpdateTypeEqualityComparer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using BeardedManStudios.Forge.Networking.Unity;
using System.Collections.Generic;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.BeardedManStudios.Forge.Networking.Unity;

public class MainThreadManager_UpdateTypeEqualityComparer : 
  IEqualityComparer<MainThreadManager.UpdateType>
{
  public bool Equals(MainThreadManager.UpdateType x, MainThreadManager.UpdateType y) => x == y;

  public int GetHashCode(MainThreadManager.UpdateType x) => (int) x;
}
