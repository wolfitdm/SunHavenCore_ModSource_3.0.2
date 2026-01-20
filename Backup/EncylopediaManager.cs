// Decompiled with JetBrains decompiler
// Type: EncylopediaManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
public class EncylopediaManager : SerializedMonoBehaviour
{
  public Dictionary<string, EnemyAI> Enemies = new Dictionary<string, EnemyAI>();
  public HashSet<ItemData> UndiscoverableItems = new HashSet<ItemData>();

  public static EncylopediaManager Instance { get; private set; }

  private void Awake()
  {
    if ((Object) EncylopediaManager.Instance != (Object) null)
    {
      DestroyUtilities.DestroyDebug((Object) this);
    }
    else
    {
      Object.DontDestroyOnLoad((Object) this.gameObject);
      EncylopediaManager.Instance = this;
    }
  }
}
