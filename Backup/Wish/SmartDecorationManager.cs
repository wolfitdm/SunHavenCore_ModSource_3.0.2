// Decompiled with JetBrains decompiler
// Type: Wish.SmartDecorationManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public static class SmartDecorationManager
{
  private static HashSet<int> _pooledDecorationIds = new HashSet<int>()
  {
    16300,
    10112,
    16000,
    16001,
    16002,
    16003,
    16004,
    16005,
    16006,
    16007,
    10523,
    10524,
    10525,
    10526,
    10527,
    10528,
    10529,
    10530,
    10589,
    10590,
    10591,
    10592,
    10593,
    10594,
    10595,
    10596
  };

  public static Decoration GetDecoration(
    Decoration decorationPrefab,
    Vector3 position,
    Quaternion rotation,
    Transform parent,
    int itemId)
  {
    if (!SmartDecorationManager._pooledDecorationIds.Contains(itemId))
      return Object.Instantiate<Decoration>(decorationPrefab, position, rotation, parent);
    GameObject gameObject = SimplePool.Spawn(decorationPrefab.gameObject, position, rotation);
    gameObject.transform.SetParent(parent);
    return gameObject.GetComponent<Decoration>();
  }

  public static void DespawnDecoration(Decoration decoration, int itemId)
  {
    if ((Object) decoration == (Object) null)
      return;
    if (SmartDecorationManager._pooledDecorationIds.Contains(itemId))
      SimplePool.Despawn(decoration.gameObject);
    else
      DestroyUtilities.DestroyDebug((Object) decoration.gameObject);
  }

  public static void PreloadDecoration(Decoration decorationPrefab, int itemId, int count = 10)
  {
    if (!SmartDecorationManager._pooledDecorationIds.Contains(itemId))
      return;
    SimplePool.Preload(decorationPrefab.gameObject, count);
  }
}
